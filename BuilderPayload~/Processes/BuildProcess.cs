#if UNITY_EDITOR && !EDXR_VIEWER
namespace Caffeine.Editor.Management.Processes
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Build.Process;
    using Build.Protocol;
    using Build.Session;
    using Caffeine.Flow.Graphs.SceneGraphs;
    using Caffeine.Runtime.Core.Models;
    using Caffeine.Services.Content;
    using RenderPipeline;
    using Runtime.Course;
    using Scriptables.Cache.Graphics;
    using UnityEditor;
    using UnityEditor.Build.Player;
    using UnityEditor.SceneManagement;
    using UnityEngine;
    using UnityEngine.Rendering;
    using Object = UnityEngine.Object;


    static class BuildProcess
    {
        private static BuildProfile _buildProfile;
        
        public static async void BuildPackagedScene()
        {
            try
            {
                StatusWriter.EmitPhase(BuildPhases.ImportComplete);
                LogImmediate($"Package Was Imported");
                SessionManager.AttemptingBuild = true;
                
                var scenePackageName = SessionManager.PackageScenePath;
                var sceneName = "";
                
                if (!string.IsNullOrEmpty(scenePackageName))
                {
                    sceneName = Path.GetFileNameWithoutExtension(scenePackageName);
                }
                
                if (string.IsNullOrEmpty(sceneName))
                {
                    LogImmediate("Unable To Locate Scene - Aborting");
                    EditorApplication.Exit((int)ExitCodes.SceneNotFound);
                    return;
                }
                
                // Load And Unpack Prefabs For Performance Also Loading Scene For Course Detection For RenderPipeline
                var scenePaths = AssetDatabase.FindAssets("t:Scene").Select(AssetDatabase.GUIDToAssetPath);
                var scenePathToLoad = scenePaths.FirstOrDefault(scenePath => scenePath.Contains(sceneName));
                
                if (string.IsNullOrEmpty(scenePathToLoad) || !File.Exists(scenePathToLoad))
                {
                    LogImmediate($"Build Aborting ({(int)ExitCodes.SceneNotFound})");
                    EditorApplication.Exit((int)ExitCodes.SceneNotFound);
                    return;
                }
                
                var sceneLoadedAndUnpacked = UnpackPrefabsInScene(scenePathToLoad);
                if (!sceneLoadedAndUnpacked)
                {
                    LogImmediate($"Build Failed ({(int)ExitCodes.SceneInvalidOrFailedToLoad})");
                    EditorApplication.Exit((int)ExitCodes.SceneInvalidOrFailedToLoad);
                    return;
                }
                
                CheckForAndSetCustomAssetPipeline();
                
                await Build(sceneName);
            }
            catch (Exception e)
            {
                Debug.LogError("Inside Try For BuildPackagedScene");
                Debug.LogError("💥 EXCEPTION OCCURRED 💥");
                Debug.LogError("Message: " + e.Message);
                Debug.LogError("StackTrace: " + e.StackTrace);
                Debug.LogError("Source: " + e.Source);
                Debug.LogError("TargetSite: " + e.TargetSite);
                Debug.LogError("Exception Type: " + e.GetType().FullName);

                if (e.InnerException != null)
                {
                    Debug.LogError("Inner Exception: " + e.InnerException.Message);
                    Debug.LogError("Inner StackTrace: " + e.InnerException.StackTrace);
                }
                
                LogImmediate("Exception After Package Import - Check Unity Log");
                EditorApplication.Exit((int)ExitCodes.ExceptionWithProcessingBuildingPackagedScene);
            }
        }

        private static void CheckForAndSetCustomAssetPipeline()
        {
            var loadedCourse = Object.FindFirstObjectByType<Course>();
            if (loadedCourse == null) { return; }

            LogImmediate("Setting RenderPipeline");

            // Clear per-level QualitySettings overrides before assigning the
            // course's authored pipeline to GraphicsSettings. Any AssetBundle
            // written downstream of this call needs the per-level overrides
            // out of the way so the bundle reflects loadedCourse.RenderPipeLine
            // rather than whatever the builder project's QualitySettings.asset
            // ships with.
            PipelineSetter.NullAllQualityLevelPipelines();

            if (loadedCourse.RenderPipeLine != null)
            {
                GraphicsSettings.defaultRenderPipeline = loadedCourse.RenderPipeLine;
            }
            else if (GraphicsSettings.currentRenderPipeline != null)
            {
                GraphicsSettings.defaultRenderPipeline = null;
            }
        }
        
        private static async Task Build(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                LogImmediate("Build Aborting - Scene Not Found");
                EditorApplication.Exit((int)ExitCodes.SceneNotFound);
                return;
            }
            
            try
            {
                var currentPlatform = EditorUserBuildSettings.activeBuildTarget;
                var nodePath = SessionManager.NodePath;
                Node node = null;
                
                if (!string.IsNullOrEmpty(nodePath))
                {
                    node = Node.NodeAtPath(nodePath);
                }
                
                var contentTag = currentPlatform switch
                {
                    BuildTarget.Android => "ANDROID_CONTENT",
                    BuildTarget.iOS => "IOS_CONTENT",
                    BuildTarget.StandaloneWindows64 => "STANDALONE_CONTENT",
                    BuildTarget.StandaloneOSX => "STANDALONE_MAC_CONTENT",
                    (BuildTarget)47 => "VISION_OS_CONTENT",
                    BuildTarget.WebGL => "WEB_CONTENT",
                    _ => null
                };
                
                var assemblyTag = currentPlatform switch
                {
                    BuildTarget.Android => "ANDROID_ASSEMBLY",
                    BuildTarget.iOS => "IOS_ASSEMBLY",
                    BuildTarget.StandaloneWindows64 => "STANDALONE_ASSEMBLY",
                    BuildTarget.StandaloneOSX => "STANDALONE_MAC_ASSEMBLY",
                    (BuildTarget)47 => "VISION_OS_ASSEMBLY",
                    BuildTarget.WebGL => "WEB_ASSEMBLY",
                    _ => null
                };

                // The Caffeine+ symbols beside it: WEB_ASSEMBLY_PDB (AssemblySymbols).
                var assemblySymbolsTag = AssemblySymbols.TagFor(assemblyTag);
                
                if (SessionManager.UploadAssemblyOnly)
                {
                    if (node == null)
                    {
                        LogImmediate("Failed To Upload Assembly - Invalid Node");
                        EditorApplication.Exit((int)ExitCodes.NodeMissing);
                        return;
                    }
                    
                    if (assemblyTag == null)
                    {
                        LogImmediate("Failed To Upload Assembly - Unknown Build Platform");
                        EditorApplication.Exit((int)ExitCodes.AssemblyTagInvalid);
                        return;
                    }

                    var assemblyUploaded = await BuildUpload.UploadAssemblyAssetForNode(assemblyTag, node);
                    if (assemblyUploaded) await BuildUpload.UploadAssemblySymbolsForNode(assemblySymbolsTag, node); // best-effort
                 
                    LogImmediate(!assemblyUploaded ? "Failed To Upload Assembly" : "Assembly Upload Succeeded");
                    var statusCode = !assemblyUploaded ? (int)ExitCodes.AssemblyFailedToUpload : 0;
                    StatusWriter.EmitTerminal(assemblyUploaded, !assemblyUploaded ? "Failed To Upload Assembly" : "Assembly Upload Succeeded", statusCode);
                    EditorApplication.Exit(statusCode);
                }
                
                StatusWriter.EmitPhase(BuildPhases.BundleStart);
                LogImmediate($"Creating Streaming Asset Bundle");
                var scenePaths = AssetDatabase.FindAssets("t:Scene").Select(AssetDatabase.GUIDToAssetPath);
                var scenePathToLoad = scenePaths.FirstOrDefault(scenePath => scenePath.Contains(sceneName));

                if (string.IsNullOrEmpty(scenePathToLoad) || !File.Exists(scenePathToLoad))
                {
                    LogImmediate($"Build Aborting ({(int)ExitCodes.SceneNotFound})");
                    EditorApplication.Exit((int)ExitCodes.SceneNotFound);
                    return;
                }
                
                _buildProfile = BuildProfile.BuildProfileForResourcePath(scenePathToLoad);

                var bundlePath = Path.Combine(_buildProfile.outputPath, _buildProfile.bundleName);
                if (File.Exists(bundlePath)) File.Delete(bundlePath);
                
                // Read at once: the manifest is a Unity object, and the phone
                // build and the models' put-back after it unload it, so a later
                // `manifest == null` is true for a bundle that built.
                var bundleBuilt = false;
                var modelsUnrestored = false;
                string mobileBundlePath = null;
                try
                {
                    // The images inside the course's glTF models become image files
                    // for this builder's bundle builds, so every bundle compresses
                    // them (glTFast keeps them uncompressed). The models go back in
                    // the finally below, after the last bundle is built and checked
                    // (the phone check reads those files), and before any upload or
                    // exit. A model that couldn't be put back after a failed check
                    // stops the build: it would ship broken.
                    foreach (var line in ModelImagePass.WriteOut(_buildProfile.Map, out modelsUnrestored)) LogImmediate(line);
                    if (modelsUnrestored) return;

                    // Shader compilation runs inside BuildAssetBundles and reports
                    // per pass via ShaderCompileReporter (IPreprocessShaders). The
                    // closing line goes out in `finally` so the supervisor's shader
                    // sub-state ends even when the bundle build fails or throws.
                    try
                    {
                        var manifest = BuildPipeline.BuildAssetBundles(_buildProfile.outputPath, _buildProfile.Map, BuildAssetBundleOptions.ChunkBasedCompression, currentPlatform);
                        bundleBuilt = manifest != null;
                    }
                    finally
                    {
                        StatusWriter.EmitShaderComplete();
                        // The Flow ports the build left out of the scene (FlowPublishPorts), one line per scene.
                        foreach (var line in Caffeine.Flow.FlowPublishPorts.TakeLines()) LogImmediate(line);
                    }

                    // Web also gets a phone build (ASTC textures) of the same course,
                    // into its own folder so FindNewestBundle(Assets/Builds) never
                    // sees it. A failure here is logged and ignored: the publish
                    // goes on without it and phones fall back to WEB_CONTENT.
                    if (bundleBuilt && WebBuildTags.HasMobileBuild(contentTag))
                    {
                        mobileBundlePath = BuildMobileWebBundle(currentPlatform);
                    }
                }
                finally
                {
                    // Every glTF model whose images were written out goes back as published.
                    foreach (var line in ModelImagePass.PutBack()) LogImmediate(line);

                    if (modelsUnrestored)
                    {
                        LogImmediate($"{Caffeine.Editor.Build.ModelImageFiles.LinePrefix}Not Built: A Model Couldn't Be Put Back After Its Images Didn't Come Out As Expected");
                        LogImmediate($"Build Failed ({(int)ExitCodes.FailedAssetBundleCreation})");
                        EditorApplication.Exit((int)ExitCodes.FailedAssetBundleCreation);
                    }
                }

                if (!bundleBuilt)
                {
                    LogImmediate($"Build Failed ({(int)ExitCodes.FailedAssetBundleCreation})");
                    EditorApplication.Exit((int)ExitCodes.FailedAssetBundleCreation);
                    return;
                }

                var bypassUpload = SessionManager.BypassUpload;
                if (bypassUpload)
                {
                    if (File.Exists(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Library", "ScriptAssemblies", "CaffeinePlus.dll"))))
                    {
                        // Generate Assembly
                        CollectAndCompileScripts(currentPlatform);
                    }
                    
                    LogImmediate("Build Succeeded");
                    StatusWriter.EmitTerminal(true, "Build Succeeded", 0);
                    EditorApplication.Exit(0);
                    return;
                }

                if (node == null)
                {
                    LogImmediate("Build Succeeded - Failed To Upload");
                    StatusWriter.EmitTerminal(true, "Build Succeeded - Failed To Upload", (int)ExitCodes.AssetBundleFailedToUpload);
                    EditorApplication.Exit((int)ExitCodes.AssetBundleFailedToUpload);
                    return;
                }

                if (string.IsNullOrEmpty(contentTag))
                {
                    LogImmediate($"Build Aborting ({(int)ExitCodes.AssetBundleTagInvalid})");
                    EditorApplication.Exit((int)ExitCodes.AssetBundleTagInvalid);
                    return;
                }
                
                var assetBundleUploaded = await BuildUpload.UploadBundleAssetForNode(bundlePath, contentTag, node);
                
                if (!File.Exists(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Library", "ScriptAssemblies", "CaffeinePlus.dll"))))
                {
                    // No custom code: nothing between the desktop and phone uploads.
                    if (assetBundleUploaded) await UploadMobileBundle(mobileBundlePath, node);
                    var statusCode = assetBundleUploaded ? 0 : (int)ExitCodes.AssetBundleFailedToUpload;
                    LogImmediate(assetBundleUploaded ? "Publish Succeeded" : $"Publish Failed ({statusCode})");
                    StatusWriter.EmitTerminal(assetBundleUploaded, assetBundleUploaded ? "Publish Succeeded" : $"Publish Failed ({statusCode})", statusCode);
                    EditorApplication.Exit(statusCode);
                    return;
                }
                
                // Generate Assembly
                CollectAndCompileScripts(currentPlatform);
                
                // Check For Created Assembly
                if (!File.Exists(Path.Combine(Application.dataPath, "..", "Temporary", "CaffeinePlus.dll")))
                {
                    var statusCode = (int)ExitCodes.AssemblyFailedToUpload;
                    LogImmediate($"Assembly Failed To Upload ({statusCode})");
                    EditorApplication.Exit(statusCode);
                    return;
                }
                
                if (assemblyTag == null)
                {
                    LogImmediate($"Assembly Aborting ({(int)ExitCodes.AssemblyTagInvalid})");
                    EditorApplication.Exit((int)ExitCodes.AssemblyTagInvalid);
                    return;
                }

                var aUploaded = await BuildUpload.UploadAssemblyAssetForNode(assemblyTag, node);
                if (aUploaded) await BuildUpload.UploadAssemblySymbolsForNode(assemblySymbolsTag, node); // best-effort

                // Upload order: content, assembly (and its symbols), then the phone
                // bundle. Only after both landed, so a phone bundle never outruns its code.
                if (assetBundleUploaded && aUploaded) await UploadMobileBundle(mobileBundlePath, node);
                
                LogImmediate(assetBundleUploaded && aUploaded ? "Publish Succeeded" : $"Publish Succeeded With Error ({(int)ExitCodes.BundleOrAssemblyFailedUpload})");
                var fallThroughStatusCode = !assetBundleUploaded || !aUploaded ? (int)ExitCodes.BundleOrAssemblyFailedUpload : 0;
                // success:true even on the with-error path — the builder's own rails
                // finished, which is what arms the parent's shutdown watchdog; the
                // publish verdict still comes from the exit code.
                StatusWriter.EmitTerminal(true, assetBundleUploaded && aUploaded ? "Publish Succeeded" : $"Publish Succeeded With Error ({(int)ExitCodes.BundleOrAssemblyFailedUpload})", fallThroughStatusCode);
                EditorApplication.Exit(fallThroughStatusCode);
            }
            catch (Exception e)
            {
                Debug.LogError("Inside Try For Build");
                Debug.LogError("💥 EXCEPTION OCCURRED 💥");
                Debug.LogError("Message: " + e.Message);
                Debug.LogError("StackTrace: " + e.StackTrace);
                Debug.LogError("Source: " + e.Source);
                Debug.LogError("TargetSite: " + e.TargetSite);
                Debug.LogError("Exception Type: " + e.GetType().FullName);

                if (e.InnerException != null)
                {
                    Debug.LogError("Inner Exception: " + e.InnerException.Message);
                    Debug.LogError("Inner StackTrace: " + e.InnerException.StackTrace);
                }
                
                LogImmediate($"Build Aborting With Exception - Check Unity Log");
                EditorApplication.Exit((int)ExitCodes.ExceptionWithBuildUploadProcess);
            }
        }
        
        // The same bundle map again with ASTC textures, into Assets/BuildsMobile.
        // Returns the bundle's path, or null when the phone build failed.
        private static string BuildMobileWebBundle(BuildTarget currentPlatform)
        {
            var outputPath = Path.Combine(Path.GetFullPath(Path.Combine(Application.dataPath, "..")), "Assets", "BuildsMobile");
            try
            {
                if (Directory.Exists(outputPath)) Directory.Delete(outputPath, true);
                Directory.CreateDirectory(outputPath);

                LogImmediate(Caffeine.Editor.Build.PhoneBuildNote.PassStartLine);
                AssetBundleManifest mobileManifest;
                // Made first, so End always gets it, even when Begin throws.
                var phoneTextures = new PhoneTexturePass.Pass();
                // Unity's report of the build must be from after this moment (a margin
                // for clock rounding): an older one is of another bundle.
                var phoneBuildStartedUtc = DateTime.UtcNow.AddSeconds(-2);
                try
                {
                    // ASTC 4x4 for every compressed texture, uncompressed where
                    // the size isn't a multiple of 4 (WebGPU refuses any other):
                    // PhoneTexturePostprocessor, which puts the author's import
                    // settings back as each texture imports.
                    // The glTF models' images are image files already
                    // (ModelImagePass, around both bundle builds), so they get
                    // the same format.
                    PhoneTexturePass.Begin(phoneTextures, _buildProfile.Map);

                    mobileManifest = BuildPipeline.BuildAssetBundles(new BuildAssetBundlesParameters
                    {
                        outputPath = outputPath,
                        bundleDefinitions = _buildProfile.Map,
                        options = BuildAssetBundleOptions.ChunkBasedCompression,
                        targetPlatform = currentPlatform,
                        subtarget = (int)WebGLTextureSubtarget.ASTC,
                    });
                }
                finally
                {
                    StatusWriter.EmitShaderComplete();
                    foreach (var line in Caffeine.Flow.FlowPublishPorts.TakeLines()) LogImmediate(line);
                    foreach (var line in PhoneTexturePass.End(phoneTextures)) LogImmediate(line);
                }

                var mobileBundlePath = Path.Combine(outputPath, _buildProfile.bundleName);
                if (mobileManifest == null || !File.Exists(mobileBundlePath))
                {
                    LogImmediate("Phone (ASTC) Asset Bundle Failed - Publishing Without It");
                    LogImmediate(Caffeine.Editor.Build.PhoneBuildNote.NotBuiltLine("Its Asset Bundle Build Failed; See The Unity Log"));
                    DiscardMobileBundleFolder(outputPath);
                    return null;
                }

                // One texture WebGPU refuses makes the whole course draw
                // nothing on phones. Every texture the bundle holds is checked
                // here, as Unity's report of the build lists it; if any would be
                // refused, or can't be checked, phones get WEB_CONTENT instead of
                // a black course.
                var shipped = PhoneTexturePass.CheckShippedTextures(outputPath, phoneBuildStartedUtc, phoneTextures);
                if (shipped.ReadError != null)
                {
                    LogImmediate($"PHONE BUILD DROPPED: Its Textures Couldn't Be Listed ({shipped.ReadError}) - Phones Get The Desktop Web Build. Publishing Without It");
                    Debug.LogError($"[Caffeine] The phone build was dropped: its textures couldn't be listed to check ({shipped.ReadError}). Phones get the desktop web build instead.");
                    LogImmediate(Caffeine.Editor.Build.PhoneBuildNote.NotBuiltLine($"Its Textures Couldn't Be Checked ({shipped.ReadError})"));
                    DiscardMobileBundleFolder(outputPath);
                    return null;
                }

                LogImmediate(shipped.Summary);
                var refused = shipped.Problems;
                if (refused.Count > 0)
                {
                    LogImmediate($"PHONE BUILD DROPPED: WebGPU Would Refuse Or Couldn't Check {refused.Count} Texture(s) - Phones Get The Desktop Web Build. Publishing Without It");
                    foreach (var problem in refused) LogImmediate($"PHONE BUILD DROPPED: {problem}");
                    Debug.LogError($"[Caffeine] The phone build was dropped: WebGPU would refuse, or nothing could check, {refused.Count} texture(s), and one refused texture makes the course draw nothing on phones. Phones get the desktop web build instead.\n{string.Join("\n", refused)}");
                    // The Web card's last line carries this (PhoneBuildNote).
                    LogImmediate(Caffeine.Editor.Build.PhoneBuildNote.NotBuiltLine($"WebGPU Would Refuse Or Couldn't Check {refused.Count} Texture(s); Their Fix Is In The Build Log"));
                    DiscardMobileBundleFolder(outputPath);
                    return null;
                }

                return mobileBundlePath;
            }
            catch (Exception e)
            {
                LogImmediate($"Phone (ASTC) Asset Bundle Failed - Publishing Without It ({e.Message})");
                LogImmediate(Caffeine.Editor.Build.PhoneBuildNote.NotBuiltLine($"It Failed ({e.Message}); See The Build Log"));
                DiscardMobileBundleFolder(outputPath);
                return null;
            }
        }

        // A failed phone build can leave a partial or broken bundle behind. The
        // supervisor decides only by "is there a *.bundle in Assets/BuildsMobile",
        // so every failure branch empties the folder: no bundle there is the one
        // signal both upload paths read.
        private static void DiscardMobileBundleFolder(string outputPath)
        {
            try
            {
                if (Directory.Exists(outputPath)) Directory.Delete(outputPath, true);
            }
            catch (Exception e)
            {
                LogImmediate($"Could Not Remove The Failed Phone Bundle Folder ({e.Message})");
            }
        }

        // In-builder (non-delegated) upload of the phone bundle; its failure
        // never fails the publish.
        private static async Task UploadMobileBundle(string mobileBundlePath, Node node)
        {
            if (string.IsNullOrEmpty(mobileBundlePath) || node == null) return;

            try
            {
                var uploaded = await BuildUpload.UploadBundleAssetForNode(mobileBundlePath, WebBuildTags.MobileContent, node);
                if (!uploaded) LogImmediate("Phone (ASTC) Asset Bundle Upload Failed - Publishing Without It");
            }
            catch (Exception e)
            {
                LogImmediate($"Phone (ASTC) Asset Bundle Upload Failed - Publishing Without It ({e.Message})");
            }
        }

        private static void CollectAndCompileScripts(BuildTarget buildTarget)
        {
            var buildTargetGroup = BuildTargetGroup.Unknown;
           
            switch (buildTarget)
            {
                case BuildTarget.iOS:
                    buildTargetGroup = BuildTargetGroup.iOS;
                    break;
                case BuildTarget.Android:
                    buildTargetGroup = BuildTargetGroup.Android;
                    break;
                case BuildTarget.StandaloneWindows64:
                    buildTargetGroup = BuildTargetGroup.Standalone;
                    break;
                case BuildTarget.StandaloneOSX:
                    buildTargetGroup = BuildTargetGroup.Standalone;
                    break;
                case BuildTarget.VisionOS:
                    buildTargetGroup = BuildTargetGroup.VisionOS;
                    break;
                case BuildTarget.WebGL:
                    buildTargetGroup = BuildTargetGroup.WebGL;
                    break;
            }

            if (buildTargetGroup == BuildTargetGroup.Unknown) return;
            
            var scriptCompilationSettings = new ScriptCompilationSettings
            {
                target = buildTarget,
                group = buildTargetGroup
            };

            // Review B-1: no domain reload from here to the builder's Exit. The import is done
            // (BuildSessionManager's after-import restart has run), and a reload now would drop
            // the async publish that awaits the uploads; the process exits holding the lock.
            EditorApplication.LockReloadAssemblies();

            // The import wrote the source map (CaffeinePlusSourceMap); this only fills in one
            // it missed, and with the reload lock held a late write can't drop the publish.
            CaffeinePlusSourceMap.WriteAll();
            var outputPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Temporary"));
            PlayerBuildInterface.CompilePlayerScripts(scriptCompilationSettings, outputPath);

            // Review B-2: a pdb whose compile could not map this project's folder names it,
            // and must never reach learners' devices: it is left out (the course just has no
            // lines). Fail closed (re-review B3-3): a pdb ships only with the mark written here
            // for a mapped compile, which both the builder's own upload and the supervisor's
            // check, so one whose delete fails still never ships.
            var symbols = Path.Combine(outputPath, AssemblySymbols.FileName);
            if (!File.Exists(symbols)) return;
            if (!CaffeinePlusSourceMap.Mapped())
            {
                try { File.Delete(symbols); }
                catch (Exception e) { LogImmediate("Caffeine+ Symbols Could Not Be Removed (Unmarked, So Never Sent): " + e.Message); }
                LogImmediate("Caffeine+ Symbols Left Out - Their Compile Could Not Map The Builder Project's Folder");
            }
            else if (!AssemblySymbols.WriteMappedMark(symbols))
            {
                LogImmediate("Caffeine+ Symbols Left Out - Their Mapped Mark Could Not Be Written");
            }
        }

        private static bool UnpackPrefabsInScene(string scenePath)
        {
            if (File.Exists(scenePath))
            {
                var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
                if (!scene.IsValid() || !scene.isLoaded) return false;
                
                foreach (GameObject rootObject in scene.GetRootGameObjects())
                {
                    UnpackPrefabRecursive(rootObject);
                }
                
                EditorSceneManager.SaveScene(scene);

                return true;
            }

            return false;
        }
    
        private static void UnpackPrefabRecursive(GameObject obj)
        {
            if (PrefabUtility.IsPartOfAnyPrefab(obj))
            {
                // Check To See If Any Part Of The Prefab Has A Scene Graph
                if (HasScriptInHierarchy<EdXR_SceneGraph>(obj))
                {
                    //This is in OutermostRoot because it breaks the fix references process for prefabs that contain nested prefabs
                
                    if (PrefabUtility.IsPartOfVariantPrefab(obj))
                    {
                        var root = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);
                        if (root != null)
                        {
                            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);

                            if (PrefabUtility.IsPartOfAnyPrefab(root))
                            {
                                PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
                            }
                        }
                    }
                    else
                    {
                        // Double Check To Ensure Is Root Object
                        var root = PrefabUtility.GetOutermostPrefabInstanceRoot(obj);
                        if (root != null)
                        {
                            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
                        }
                    }
                }
            }

            foreach (Transform child in obj.transform)
            {
                UnpackPrefabRecursive(child.gameObject);
            }
        }
        
        private static bool HasScriptInHierarchy<T>(GameObject obj) where T : Component
        {
            return obj.GetComponent<T>() != null || obj.transform.Cast<Transform>().Any(child => HasScriptInHierarchy<T>(child.gameObject));
        }
        
        private static void LogImmediate(string message)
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
