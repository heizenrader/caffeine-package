#if UNITY_EDITOR && !EDXR_VIEWER
namespace Caffeine.Editor.Management.Processes
{
    using System;
    using System.IO;
    using System.Threading;
    using System.Threading.Tasks;
    using Caffeine.Auth.Tools;
    using Caffeine.Editor.Ext;
    using Caffeine.Editor.Nodes;
    using Caffeine.Runtime.Core.Config;
    using Caffeine.Runtime.Core.Models;
    using Caffeine.Runtime.Transfers;
    using Caffeine.Runtime.Transfers.Models;
    using Caffeine.Runtime.Transfers.Tokens;
    using Caffeine.Utilities;
    using Newtonsoft.Json;
    using UnityEditor;
    using UnityEngine;
    using System.Linq;
    using System.Collections.Generic;
    using Build.Protocol;
    using Build.Session;
    using Caffeine.Services;
    using Caffeine.Services.Content;
    using Caffeine.Services.Content.Requests;


    public static class BuildUpload
    {
        public static async Task<bool> UploadBundleAssetForNode(string assetPath, string assetType, Node node)
        {
            Log($"Starting Asset Upload");

            var jwtPath = SessionManager.JWTPath;
            if (string.IsNullOrEmpty(jwtPath))
            {
                Log($"Failed Asset Upload - Session Inactive");
                return false;
            }

            Session.InitForBuilderWithJWTPath(jwtPath);
            await Config.InitEditorAsync(Application.dataPath, Application.temporaryCachePath, RapidSyncSetup.EditorEnvironment);
            
            var fileInfo = new FileInfo(assetPath);
            if (!fileInfo.Exists)
            {
                Log($"Failed Asset Upload - Asset Not Found");
                return false;
            }

            var remoteAsset = await GetAsset(assetType, node, assetPath).ConfigureAwait(true);
            if (remoteAsset == null)
            {
                Log($"Failed To Create Asset On Remote");
                return false; 
            }
            
            remoteAsset.Length = fileInfo.Length;
            remoteAsset.Name = assetType;

            Action<ITransfer, double> progressAction = (upload, progress) =>
            {
                // progress is a fraction in [0, 1] per the ITransfer.Progress
                // contract; the parent project's PublishPlatformCell parses the
                // -progress token straight into a 0–100 ProgressBar, so emit a
                // percentage on the wire.
                var percent = progress * 100.0;
                var summary = upload.Statistics.FormattedSummary("{rate} [ {progress} ] {eta}");
                StatusWriter.EmitUpload(summary, percent);
                LogUploadProgress($"-upload {summary} -progress {percent.ToString()}");
            };

            try
            {
                var completedAsset = await UploadAssetAsync(remoteAsset, assetPath, progressAction);
                if (completedAsset != null) await AssetCache.SetInstalledAsset(completedAsset);
                return completedAsset != null;
            }
            catch (Exception e)
            {
                Log(e.Message);
                return false;
            }
        }

        public static Task<bool> UploadAssemblyAssetForNode(string assetType, Node node)
            => UploadTemporaryFileForNode("CaffeinePlus.dll", "Assembly", assetType, node);

        /// <summary>
        /// The Caffeine+ symbols (CaffeinePlus.pdb, design §16 #1), right after
        /// the DLL, as an asset of their own type (<c>&lt;assembly tag&gt;_PDB</c>)
        /// with the same PublishId (UploadAssetAsync stamps it). Best-effort: no
        /// pdb, or one that fails to upload or takes longer than
        /// AssemblySymbols.UploadLimit, is logged and never fails the publish;
        /// the course's errors then just have no lines. A pdb without the mark of a
        /// compile that mapped the builder project's folder is never sent (review
        /// B-2, re-review B3-3).
        ///
        /// Ending an unfinished version (review B N5, re-review B3): storage makes
        /// the version at the transfer's init, and the engine names it from then on
        /// (ITransfer.AssetVersionId). Past the limit the transfer is cancelled
        /// through its token and its version terminated; still running after the
        /// grace, it is ended before this returns; the builder exiting mid-transfer
        /// ends it too (the quit handler, which stays until the transfer has really
        /// ended). A builder that is killed (a cancel or a stop: SIGKILL) runs none
        /// of this, and its version stays pending (accepted: storage has no sweep of
        /// pending versions yet, a platform-wide gap).
        /// </summary>
        public static async Task<bool> UploadAssemblySymbolsForNode(string assetType, Node node)
        {
            try
            {
                if (string.IsNullOrEmpty(assetType)) return false;
                var symbolsPath = Path.GetFullPath(Path.Combine(Paths.DataPath, "..", "Temporary", AssemblySymbols.FileName));
                if (!File.Exists(symbolsPath))
                {
                    Log("No Assembly Symbols To Upload - Publishing Without Them");
                    return false;
                }
                if (!AssemblySymbols.HasMappedMark(symbolsPath))
                {
                    Log("Assembly Symbols Not Uploaded - No Mark Of A Compile That Mapped The Builder Project's Folder, So They Could Name It");
                    return false;
                }

                // Bounded (review B M12): a stalled transfer never holds the publish up.
                EditorApplication.quitting += EndSymbolsTransferAtExit;
                _symbolsFilePath = symbolsPath;
                Task<bool> transfer = null;
                bool uploaded;
                try
                {
                    uploaded = await AssemblySymbols.WithinLimit(
                        cancel => transfer = UploadTemporaryFileForNode(AssemblySymbols.FileName, "Assembly Symbols", assetType, node, cancel, endAtExit: true),
                        AssemblySymbols.UploadLimit,
                        abandon: EndAbandonedSymbolsTransfer);
                }
                finally
                {
                    if (transfer == null || transfer.IsCompleted) ForgetSymbolsTransfer();
                    else _ = transfer.ContinueWith(_ => ForgetSymbolsTransfer(), TaskScheduler.Default);
                }
                if (!uploaded) Log("Assembly Symbols Not Uploaded - Publishing Without Them");
                return uploaded;
            }
            catch (Exception e)
            {
                Log("Assembly Symbols Not Uploaded - Publishing Without Them: " + e.Message);
                return false;
            }
        }

        // The symbols transfer in flight and its file: what an exit mid-transfer, or the
        // abandon after the grace, ends (review B N5). Its storage version is the engine's
        // (ITransfer.AssetVersionId), known from the transfer's init, read when it is ended.
        private static ITransfer _symbolsTransfer;
        private static string _symbolsFilePath;

        // How long an exit waits for storage to end the unfinished version.
        private static readonly TimeSpan ExitTerminateBound = TimeSpan.FromSeconds(10);

        // How long a cancelled upload waits for storage's terminate (within AssemblySymbols.UploadLimitGrace).
        private static readonly TimeSpan TerminateBound = TimeSpan.FromSeconds(15);

        // The transfer has ended (or was never started): the quit handler goes.
        private static void ForgetSymbolsTransfer()
        {
            EditorApplication.quitting -= EndSymbolsTransferAtExit;
            _symbolsTransfer = null;
        }

        // Review B N5 (1): the grace ran out with the transfer still going: its resume token
        // is dropped, and it is cancelled and its version terminated (WithinLimit bounds this).
        private static async Task EndAbandonedSymbolsTransfer()
        {
            var transfer = _symbolsTransfer;
            if (!string.IsNullOrEmpty(_symbolsFilePath)) Utilities.TransferTokens.DeleteTransferToken(_symbolsFilePath);
            using var bound = new CancellationTokenSource(AssemblySymbols.AbandonBound);
            // The version logged is the one EndAsync read after its cancel (final review B4-2).
            var end = await UnfinishedUpload.EndAsync(transfer, "the Caffeine+ symbols upload was still running past its time limit", bound.Token);
            Log(end.Version == 0 ? "Assembly Symbols Upload Given Up Before Storage Named Its Version - None Known To End"
                : end.Terminated ? $"Assembly Symbols Upload Given Up - Version {end.Version} Terminated"
                : $"Assembly Symbols Upload Given Up - Version {end.Version} Not Terminated; It Stays Pending");
        }

        // EditorApplication.quitting while the symbols upload: the transfer is cancelled and
        // its version terminated before the process goes, off this (the quitting) thread and
        // bounded. Not ended in time, it stays pending.
        private static void EndSymbolsTransferAtExit()
        {
            var transfer = _symbolsTransfer;
            if (transfer == null) return;
            var end = default(UnfinishedUpload.Result);
            var ended = AssemblySymbols.EndBeforeExit(async () =>
                {
                    end = await UnfinishedUpload.EndAsync(transfer, "the builder exited while the Caffeine+ symbols uploaded");
                    return end.Terminated;
                },
                ExitTerminateBound);
            // The version EndAsync read after its cancel (final review B4-2); when the bound ran
            // out first, the transfer's own, read now, after that cancel.
            var version = ended ? end.Version : transfer.AssetVersionId;
            Log(version == 0 ? "Assembly Symbols Upload Cancelled At Exit Before Storage Named Its Version"
                : ended ? $"Assembly Symbols Upload Ended At Exit - Version {version} Terminated"
                : $"Assembly Symbols Upload Not Ended At Exit - Version {version} Stays Pending");
        }

        // A file the Caffeine+ compile wrote into <project>/Temporary, uploaded as
        // assetType. "what" names it in the log lines ("Starting Assembly Upload").
        // Cancelling cancel stops the transfer and terminates its unfinished version;
        // endAtExit makes it the transfer an exit ends (the symbols').
        private static async Task<bool> UploadTemporaryFileForNode(string fileName, string what, string assetType, Node node, CancellationToken cancel = default, bool endAtExit = false)
        {
            Log($"Starting {what} Upload");

            var jwtPath = SessionManager.JWTPath;
            if (string.IsNullOrEmpty(jwtPath))
            {
                Log($"Failed {what} Upload - Session Inactive");
                return false;
            }
            
            var assemblyAssetPath = Path.GetFullPath(Path.Combine(Paths.DataPath, "..", "Temporary", fileName));
            if (string.IsNullOrEmpty(assemblyAssetPath) || !File.Exists(assemblyAssetPath))
            {
                Log($"Failed {what} Upload - No {what} Found");
                return false;
            }
            
            Session.InitForBuilderWithJWTPath(jwtPath);
            await Config.InitEditorAsync(Application.dataPath, Application.temporaryCachePath, RapidSyncSetup.EditorEnvironment);
            
            var fileInfo = new FileInfo(assemblyAssetPath);
            if (!fileInfo.Exists)
            {
                Log($"Failed {what} Upload - No {what} Found");
                return false;
            }

            var remoteAsset = await GetAsset(assetType, node, assemblyAssetPath).ConfigureAwait(true);
            if (remoteAsset == null)
            {
                Log($"Failed To Create {what} On Remote");
                return false; 
            }
            if (cancel.IsCancellationRequested)
            {
                Log($"{what} Upload Ran Past Its Time Limit");
                return false;
            }
            
            remoteAsset.Length = fileInfo.Length;
            remoteAsset.Name = assetType;

            Action<ITransfer, double> progressAction = (upload, progress) =>
            {
                // progress is a fraction in [0, 1] per the ITransfer.Progress
                // contract; the parent project's PublishPlatformCell parses the
                // -progress token straight into a 0–100 ProgressBar, so emit a
                // percentage on the wire.
                var percent = progress * 100.0;
                var summary = upload.Statistics.FormattedSummary("{rate} [ {progress} ] {eta}");
                StatusWriter.EmitUpload(summary, percent);
                LogUploadProgress($"-upload {summary} -progress {percent.ToString()}");
            };

            try
            {
                var completedAsset = await UploadAssetAsync(remoteAsset, assemblyAssetPath, progressAction, cancel, endAtExit);
                if (completedAsset != null) await AssetCache.SetInstalledAsset(completedAsset);
                return completedAsset != null;
            }
            catch (Exception e)
            {
                Log(e.Message);
                return false;
            }
        }
        
        public static async Task<Asset> GetAsset(string assetType, Node parentNode, string filePath)
        {
            // Fetch directly from API — BuildUpload runs in batch mode where AssetCache is unavailable,
            // and content/assembly asset types are not included in the editor cache.
            // A failed list must never be read as "no assets yet": that creates a duplicate asset of
            // this type on the node. Only a list the server actually answered may lead to a create.
            var assets = await FetchNodeAssetsAsync(parentNode);
            if (assets == null)
            {
                Log($"Could Not List Existing Assets - Not Creating A New Asset");
                return null;
            }

            try
            {
                var remoteAssets = assets.Where(i => i?.MetaData?.DataType == assetType).ToList();
                var asset = remoteAssets.FirstOrDefault();
                if (asset is { Id: > 0 }) { return asset; }
                
                var fileInfo = new FileInfo(filePath);
                var metaData = new AssetMetaData() { DataType = assetType };

                var assetCreate = new AssetCreate()
                {
                    NodeID = (int)parentNode.Id,
                    Name = $"{metaData.DataType}",
                    Length = fileInfo.Length,
                    MetaData = metaData
                };
                    
                return await assetCreate.CreateAssetAsync();
            }
            catch (Exception e)
            {
                Log(e.Message);
            }

            return null;
        }

        private static readonly int[] AssetListRetryDelaysMs = { 2000, 5000, 10000 };

        // Returns null when every attempt failed; a successful response with a null body is an empty list.
        private static async Task<List<Asset>> FetchNodeAssetsAsync(Node parentNode)
        {
            for (int attempt = 0; ; attempt++)
            {
                var response = await Adapter.ProcessRequestAsync(new NodeAssetListRequest { Node = parentNode });
                if (response is { Success: true, Exception: null })
                    return response.Value ?? new List<Asset>();

                var error = response?.ErrorMessage ?? response?.Exception?.Message ?? response?.Result?.StatusCode.ToString() ?? "no response";
                if (attempt >= AssetListRetryDelaysMs.Length)
                {
                    Log($"Asset List Failed: {error}");
                    return null;
                }

                Log($"Asset List Failed - Retrying ({error})");
                await Task.Delay(AssetListRetryDelaysMs[attempt]);
            }
        }

        public static async Task<Asset> UploadAssetAsync(Asset asset, string filePath, Action<ITransfer, double> progress, CancellationToken cancel = default, bool endAtExit = false)
        {
            using var upload = TransferFactory.CreateUpload(asset.Id, asset.Name, filePath);
            var course = UnityEngine.Object.FindFirstObjectByType<Caffeine.Runtime.Course.Course>();

            upload.SetMetadata(new AssetMetaData
            {
                EditorVersion   = Application.unityVersion,
                CaffeineVersion = Info.Version,
                Note            = course?.PublishSettings?.Notes ?? "",
                PublishId       = SessionManager.PublishId ?? "",
            });

            upload.SetMetadata(new UploadContext
            {
                AssetId   = asset.Id.ToString(),
                AssetName = asset.Name ?? "",
                Version   = asset.Version.ToString(),
            });
            var uploadError = false;

            upload.Progress += progress;
            upload.Error += (TransferError error) =>
            {
                if (error.Kind == TransferErrorKind.Unauthorized)
                {
                    Log($"Transfer Token Expired - Retrying Upload");
                    Utilities.TransferTokens.DeleteTransferToken(filePath);
                }
                uploadError = true;
                StatusWriter.EmitUpload($"Upload Failed: {error.Message}", 0);
                LogUploadProgress($"-upload Upload Failed: {error.Message} -progress 0");
                Log($"Upload Error ({error.Kind}): {error.Message}");
            };

            if (endAtExit) _symbolsTransfer = upload;
            using var cancelTransfer = cancel.Register(() =>
            {
                try { upload.Cancel(); }
                catch (Exception) { /* swallow-ok: a transfer already ended has nothing to cancel */ }
            });

            var transferToken = Utilities.TransferTokens.GetTransferToken(filePath);

            if (transferToken == null)
            {
                await upload.StartAsync(async (string token) =>
                {
                    // Skip on Cancel only — Stop's final emit must reach disk so resume picks up.
                    // The token's cancel counts too: Cancel() only marks the transfer
                    // pending-cancelled, and a part that lands meanwhile must not save a resume
                    // token after EndUnfinished dropped it (re-review B2).
                    if (!UnfinishedUpload.KeepsResumeToken(upload, cancel)) return;
                    await Utilities.TransferTokens.SaveTransferToken(token, filePath);
                });

                return await Ended(upload, uploadError, filePath, cancel);
            }
            else
            {
                var uploadToken = JsonConvert.DeserializeObject<UploadToken>(transferToken);
                if (uploadToken != null && uploadToken.IsComplete)
                {
                    progress?.Invoke(upload, 1.0f);
                    return upload.CompletedAsset;
                }

                await upload.ResumeAsync(transferToken, async (string token) =>
                {
                    // As in StartAsync: never a resume token once a cancel is pending.
                    if (!UnfinishedUpload.KeepsResumeToken(upload, cancel)) return;
                    await Utilities.TransferTokens.SaveTransferToken(token, filePath);
                });

                return await Ended(upload, uploadError, filePath, cancel);
            }
        }

        // The transfer returned. Cancelled through its token (its time limit) and unfinished:
        // its version is ended here, with that cause (EndUnfinished). A transfer that failed on
        // its own is the engine's to end, with the real cause (re-review B3-5: ThreadedUpload
        // terminates its version on an error with the error's reason); otherwise the asset or null.
        private static async Task<Asset> Ended(ITransfer upload, bool uploadError, string filePath, CancellationToken cancel)
        {
            if (cancel.IsCancellationRequested && !upload.IsComplete) return await EndUnfinished(upload, filePath);
            return uploadError ? null : upload.CompletedAsset;
        }

        // A transfer cancelled through its token (review B N5): its version, the one its init
        // made (ITransfer.AssetVersionId), is terminated through storage's terminate route
        // (bounded, awaited, so the builder never exits first) and its resume token dropped (a
        // terminated version can't be resumed).
        private static async Task<Asset> EndUnfinished(ITransfer upload, string filePath)
        {
            Utilities.TransferTokens.DeleteTransferToken(filePath);
            using var bound = new CancellationTokenSource(TerminateBound);
            // The version logged is the one EndAsync read after its cancel (final review B4-2).
            var end = await UnfinishedUpload.EndAsync(upload, "the upload ran past its time limit", bound.Token);
            Log(end.Version == 0 ? "Upload Cancelled Before Storage Named Its Version - None Known To End"
                : end.Terminated ? $"Upload Cancelled - Version {end.Version} Terminated"
                : $"Upload Cancelled - Version {end.Version} Not Terminated; It Stays Pending");
            return null;
        }
        
        private static void Log(string message)
        {
            var logMessage = "[BUILDER] " + message;
            Logger.Log(logMessage);
            StatusWriter.EmitBuild(message);
        }
        
        private static void LogUploadProgress(string message)
        {
            var logMessage = "[UPLOADER] " + message;
            Logger.Log(logMessage);
        }
    }
}
#endif