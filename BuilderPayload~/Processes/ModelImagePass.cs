#if UNITY_EDITOR && !EDXR_VIEWER
namespace Caffeine.Editor.Management.Processes
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Caffeine.Editor.Build;
    using UnityEditor;

    /// <summary>
    /// The builder's side of <see cref="ModelImageFiles"/>, in every builder:
    /// before the course's first bundle is built, the images inside its glTF
    /// models are written out as image files, so each bundle compresses them
    /// in its own format (the desktop bundle in the platform's, the web phone
    /// bundle in ASTC 4x4) instead of shipping them uncompressed; after the
    /// last bundle is built and checked, the models go back as published.
    /// A builder stopped in between is put right when the next one starts
    /// (<see cref="RecoverFromAnUnfinishedPass"/>).
    /// </summary>
    public static class ModelImagePass
    {
        /// <summary>
        /// Writes out the images of the glTF models among the bundles' assets
        /// and everything they use. Returns the lines to log. Never throws: a
        /// model that can't be changed ships as it is. <paramref name="mustNotBuild"/>
        /// is true when a model changed and couldn't be put back after a failed
        /// check: building would publish it in the state the check found wrong,
        /// so the build stops (the next builder puts the model right first).
        /// </summary>
        public static List<string> WriteOut(AssetBundleBuild[] map, out bool mustNotBuild)
        {
            mustNotBuild = false;
            try
            {
                var assets = (map ?? Array.Empty<AssetBundleBuild>()).SelectMany(bundle => bundle.assetNames ?? Array.Empty<string>()).ToArray();
                var dependencies = AssetDatabase.GetDependencies(assets, true).Distinct(StringComparer.Ordinal).ToList();
                var outcome = ModelImageFiles.Convert(dependencies, assets, ModelImageFiles.FolderForThisProject);
                mustNotBuild = outcome.Unrestored.Count > 0;
                return outcome.LogLines();
            }
            catch (Exception e)
            {
                /* swallow-ok: logged; every model goes back now, and the build stops only if one can't. */
                var lines = new List<string> { $"{ModelImageFiles.LinePrefix}Could Not Write Out The Models' Images ({e.Message}); Putting Them Back, So They Ship Uncompressed" };
                var back = ModelImageFiles.PutBackAll(ModelImageFiles.FolderForThisProject);
                lines.AddRange(back.Lines);
                mustNotBuild = back.Failed > 0;
                return lines;
            }
        }

        /// <summary>Every model <see cref="WriteOut"/> changed goes back as published. Returns the lines to log.</summary>
        public static List<string> PutBack()
        {
            try
            {
                return ModelImageFiles.PutBack(ModelImageFiles.FolderForThisProject);
            }
            catch (Exception e)
            {
                /* swallow-ok: logged; the journal stays, and the next builder puts the models back. */
                return new List<string> { $"{ModelImageFiles.LinePrefix}Could Not Put The Models Back ({e.Message}); The Next Build Tries Again" };
            }
        }

        /// <summary>
        /// At a builder's start: models whose images a stopped builder had
        /// written out go back as published, before anything imports for this
        /// build. Returns the lines to log (none when there was nothing).
        /// </summary>
        public static List<string> RecoverFromAnUnfinishedPass()
        {
            try
            {
                return ModelImageFiles.PutBack(ModelImageFiles.FolderForThisProject);
            }
            catch (Exception e)
            {
                /* swallow-ok: logged; the journal stays for the next builder. */
                return new List<string> { $"{ModelImageFiles.LinePrefix}Could Not Check An Unfinished Build's Models ({e.Message})" };
            }
        }
    }
}
#endif
