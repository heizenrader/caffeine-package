#if UNITY_EDITOR && !EDXR_VIEWER
namespace Caffeine.Editor.Management.Processes
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Caffeine.Editor.Build;
    using UnityEditor;
    using UnityEngine;

    /// <summary>
    /// The builder's side of the phone build's texture formats
    /// (<see cref="PhoneTextureFormat"/>; each import's override is
    /// <see cref="PhoneTextureImport"/>, called by PhoneTexturePostprocessor).
    /// Around the phone pass it:
    /// - writes each texture's imported size where the import can read it
    ///   (an import may run in a worker process, which shares no memory with
    ///   this one); the desktop pass has just imported every texture at the
    ///   same size the phone pass will;
    /// - keeps the .meta bytes of every texture in the project (the phone pass
    ///   imports them all, not only the course's) in a journal on disk
    ///   (<see cref="PhoneTextureMetaJournal"/>), and afterwards puts back a
    ///   .meta only when it holds the pass's own override, which its saved
    ///   copy lacked. Every other change is left as is and logged: an
    ///   author's edit and a format-only re-save by the pass (P6) look the
    ///   same, so the journal writes neither, and keeps the saved copy of a
    ///   touched texture left like that (Library/CaffeinePhoneTexturePass/
    ///   displaced/&lt;utc&gt;/saved). So the journal catches a saved override,
    ///   not a re-save: what keeps a re-save out of the author's clone is that
    ///   the imports never save an importer (PhoneTextureImport marks it
    ///   clean). Textures under Packages/ are the author's own files
    ///   (caffeine's own are linked into every builder). A builder killed
    ///   mid-pass is put right when the next one starts;
    ///   The images inside the course's glTF models are already image files
    ///   by then (<see cref="ModelImagePass"/>, around every builder's bundle
    ///   builds), so they get the phone format like any other;
    /// - checks the phone bundle's textures that the ASTC 4x4 rule doesn't
    ///   cover, so the bundle is dropped rather than shipped black on WebGPU;
    /// - logs what the phone build did with the textures.
    /// </summary>
    public static class PhoneTexturePass
    {
        public static string SizesFile => PhoneTextureImport.SizesFile;

        /// <summary>
        /// One phone pass. Made before <see cref="Begin"/>, so <see cref="End"/>
        /// gets it even when Begin throws: its lines are logged, and a journal
        /// it opened is closed.
        /// </summary>
        public sealed class Pass
        {
            internal PhoneTextureMetaJournal Journal;
            internal bool JournalOpened;
            internal int MetasKept;
            internal readonly List<string> Dependencies = new List<string>();
            internal readonly List<string> Recovered = new List<string>();
            internal readonly List<(string Path, int Width, int Height, PhoneTextureChoice Choice)> Textures = new List<(string, int, int, PhoneTextureChoice)>();
        }

        public static void Begin(Pass pass, AssetBundleBuild[] map)
        {
            PhoneTextureImport.ResetNoteFailures();
            var assets = (map ?? Array.Empty<AssetBundleBuild>()).SelectMany(bundle => bundle.assetNames ?? Array.Empty<string>()).ToArray();
            var sizes = new List<(string, int, int)>();

            foreach (var path in AssetDatabase.GetDependencies(assets, true).Distinct())
            {
                pass.Dependencies.Add(path);
                if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) continue;
                if (!(AssetDatabase.LoadMainAssetAtPath(path) is Texture texture)) continue;

                pass.Textures.Add((path, texture.width, texture.height, ChoiceForLog(importer, texture.width, texture.height)));
                sizes.Add((path, texture.width, texture.height));
            }

            var metas = new List<KeyValuePair<string, string>>();
            foreach (var guid in AssetDatabase.FindAssets("t:Texture", new[] { "Assets", "Packages" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is TextureImporter)) continue;

                // Path.GetFullPath resolves Packages/<name>/ through the package's link.
                var meta = path + ".meta";
                metas.Add(new KeyValuePair<string, string>(meta, Path.GetFullPath(meta)));
            }

            // An earlier pass whose builder was killed is put right first: its
            // bytes are the only true "before" for what it changed. Its lines
            // are kept on the pass even when it can't be, and Begin refuses.
            pass.Journal = PhoneTextureMetaJournal.ForThisProject();
            pass.MetasKept = pass.Journal.BeginAfterAnyUnfinishedPass(metas, pass.Recovered);
            pass.JournalOpened = true;
            PhoneTextureImport.WriteSizes(SizesFile, sizes);
        }

        /// <summary>
        /// Puts back what the pass left: overrides of imports that failed
        /// before their postprocess, then any .meta holding the pass's own
        /// override. Removes the sizes file and returns the lines to log.
        /// </summary>
        public static List<string> End(Pass pass)
        {
            var lines = new List<string>();

            var leftovers = PhoneTextureImport.PutBackLeftovers();
            if (leftovers.Count > 0)
            {
                lines.Add($"Phone Textures: Put Back {leftovers.Count} Override(s) Of Imports That Failed Before Their Postprocess: {string.Join(", ", leftovers)}");
            }

            try
            {
                if (File.Exists(SizesFile)) File.Delete(SizesFile);
            }
            catch (Exception e)
            {
                lines.Add($"Could Not Remove {PhoneTextureImport.SizesFileName} ({e.Message})");
            }

            // Notes that failed in this process. An import worker's are in the
            // journal, which the restore below reads (N2).
            var notNotedHere = PhoneTextureImport.NoteFailedPaths.ToList();

            // An earlier pass's lines, even when Begin then refused (m3).
            if (pass != null) lines.AddRange(pass.Recovered);
            if (pass == null || !pass.JournalOpened || pass.Journal == null)
            {
                var notNoted = PhoneTextureMetaRestore.NotNotedLine(notNotedHere);
                if (notNoted != null) lines.Add(notNoted);
                return lines;
            }

            // This pass opened the journal, so it closes it, even when the
            // pass failed after Begin.
            var restore = pass.Journal.Restore();
            lines.AddRange(restore.LogLines(notNotedHere));
            lines.Add(Summary(pass, restore));
            return lines;
        }

        /// <summary>
        /// At a builder's start: a phone pass whose builder was killed left its
        /// journal open; put its changes right before anything imports for the
        /// desktop bundle. Returns the lines to log (none when there was none).
        /// </summary>
        public static List<string> RecoverFromAnUnfinishedPass()
        {
            var lines = new List<string>();

            try
            {
                var journal = PhoneTextureMetaJournal.ForThisProject();
                if (!journal.IsOpen) return lines;

                var restore = journal.Restore();
                lines.Add($"Phone Textures: A Phone Pass Didn't Finish (Its Builder Stopped); Checked {restore.Checked} Import Settings File(s)");
                lines.AddRange(restore.LogLines());

                // The desktop bundle must import the put-back settings.
                if (restore.PutBack.Count > 0) AssetDatabase.Refresh();
            }
            catch (Exception e)
            {
                lines.Add($"Phone Textures: Could Not Check The Unfinished Phone Pass ({e.Message})");
            }

            return lines;
        }

        /// <summary>What the check of the built phone bundle's textures found.</summary>
        public sealed class ShippedCheck
        {
            /// <summary>Why the build's textures couldn't be listed; null when they were.</summary>
            public string ReadError;

            /// <summary>Each texture WebGPU would (or might) refuse, or that couldn't be checked, with its fix.</summary>
            public List<string> Problems = new List<string>();

            /// <summary>The counts for the build log; null when the textures couldn't be listed.</summary>
            public string Summary;
        }

        /// <summary>
        /// Checks every texture the phone bundle in <paramref name="outputPath"/> holds,
        /// as Unity's report of its build lists them (<see cref="PhoneShippedTextures"/>):
        /// textures from image files follow the pass's own rule; every other one is found
        /// and checked.
        /// </summary>
        public static ShippedCheck CheckShippedTextures(string outputPath, DateTime buildStartedUtc, Pass pass)
        {
            var check = new ShippedCheck();
            if (!PhoneShippedTextures.TryRead(PhoneShippedTextures.ReportPath, outputPath, buildStartedUtc, out var shipped, out var textureObjects, out check.ReadError)) return check;

            // A report that lists none of the textures the pass just converted is not a
            // report of this bundle's contents (a Unity that reports a scene bundle
            // differently): nothing could be checked.
            var fromImages = shipped.Count(texture => !string.IsNullOrEmpty(texture.SourcePath) && AssetImporter.GetAtPath(texture.SourcePath) is TextureImporter);
            if (pass != null && pass.Textures.Count > 0 && fromImages == 0)
            {
                check.ReadError = $"its report lists none of the course's {pass.Textures.Count} image-file texture(s)";
                return check;
            }

            check.Problems = PhoneShippedTextures.Problems(shipped);
            check.Summary = PhoneShippedTextures.Summary(shipped, textureObjects, check.Problems.Count);
            return check;
        }

        private static string Summary(Pass pass, PhoneTextureMetaRestore restore)
        {
            int Count(PhoneTextureChoice choice) => pass.Textures.Count(texture => texture.Choice == choice);

            var summary = $"Phone Textures: {pass.Textures.Count} ({Count(PhoneTextureChoice.Astc4x4) + Count(PhoneTextureChoice.AstcHdr4x4)} ASTC 4x4, " +
                          $"{Count(PhoneTextureChoice.Uncompressed)} Uncompressed, {Count(PhoneTextureChoice.Keep)} Kept As Authored); " +
                          $"Import Settings Files: {pass.MetasKept} Checked, {restore.Touched} Touched, {restore.PutBack.Count} Put Back, {restore.LeftAsIs.Count} Changed And Left As Is";

            var uncompressed = pass.Textures.Where(texture => texture.Choice == PhoneTextureChoice.Uncompressed)
                .Select(texture => $"{Path.GetFileNameWithoutExtension(texture.Path)} {texture.Width}x{texture.Height}").ToList();
            if (uncompressed.Count > 0)
            {
                summary += $"; Uncompressed (Size Not A Multiple Of 4): {string.Join(", ", uncompressed.Take(20))}" + (uncompressed.Count > 20 ? ", ..." : "");
            }

            return summary;
        }

        // For the log only. This domain sees the desktop subtarget, where
        // Unity's automatic choice is DXT rather than ASTC; compressed or not
        // is the same either way.
        private static PhoneTextureChoice ChoiceForLog(TextureImporter importer, int width, int height)
        {
            var webGL = importer.GetPlatformTextureSettings(PhoneTextureFormat.WebGLPlatform);
            var format = webGL.overridden && webGL.format != TextureImporterFormat.Automatic ? webGL.format : importer.GetAutomaticFormat(PhoneTextureFormat.WebGLPlatform);
            return PhoneTextureFormat.Choose(format, width, height);
        }

        /// <summary>The sizes file as the import reads it (path → imported size).</summary>
        public static Dictionary<string, Vector2Int> ReadSizes() => PhoneTextureImport.ReadSizes(SizesFile);
    }
}
#endif
