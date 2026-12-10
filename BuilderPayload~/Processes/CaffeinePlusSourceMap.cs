#if UNITY_EDITOR && !EDXR_VIEWER
namespace Caffeine.Editor.Management.Processes
{
    using System;
    using System.IO;
    using Caffeine.Services.Content;
    using UnityEngine;

    /// <summary>
    /// The Caffeine+ compile names its sources under /course (re-review B1 M13 (b),
    /// AssemblySymbols.SourceRoot), so CaffeinePlus.pdb, which reaches learners' devices,
    /// holds no author's or build machine's folder: a csc.rsp beside each CaffeinePlus.asmdef
    /// maps this builder project's folder, keeping the file's other lines.
    ///
    /// It is written when the course's package puts the asmdef in Assets/ (PackageImporter,
    /// review B-1), before the import's Refresh compiles anything, so every compile of the
    /// assembly sees it and the editor pre-compile CompilePlayerScripts runs later is a no-op
    /// (written there instead, it rebuilt the editor CaffeinePlus.dll in the middle of the
    /// publish). A folder the file can't carry gets no map (review B-2), and then the pdb is
    /// never shipped: <see cref="Mapped"/>.
    /// </summary>
    public static class CaffeinePlusSourceMap
    {
        public const string AsmdefFileName = "CaffeinePlus.asmdef";
        public const string RspFileName = "csc.rsp";

        /// <summary>This builder project's folder, as csc sees the sources under it.</summary>
        public static string ProjectRoot => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

        /// <summary>
        /// Writes the map beside <paramref name="asmdefPath"/> (absolute, or relative to the
        /// project), only when the text changes. False when the folder can't be mapped (the
        /// file is then left as it is) or the write fails; logged either way.
        /// </summary>
        public static bool WriteBeside(string asmdefPath)
        {
            try
            {
                var rsp = Path.Combine(Path.GetDirectoryName(asmdefPath) ?? "", RspFileName);
                var existing = File.Exists(rsp) ? File.ReadAllText(rsp) : null;
                var text = AssemblySymbols.PathMapResponse(ProjectRoot, existing);
                if (text == null)
                {
                    Logger.Log("[BUILDER] Caffeine+ Sources Not Path-Mapped - The Builder Project's Folder Can't Be Written In csc.rsp; Its Symbols Will Be Left Out");
                    return false;
                }
                if (text != existing) File.WriteAllText(rsp, text);
                return true;
            }
            catch (Exception e)
            {
                Logger.Log("[BUILDER] Caffeine+ Sources Not Path-Mapped: " + e.Message);
                return false;
            }
        }

        /// <summary>The map beside every CaffeinePlus.asmdef in Assets/ (normally already there from the import).</summary>
        public static void WriteAll()
        {
            foreach (var asmdef in Asmdefs()) WriteBeside(asmdef);
        }

        /// <summary>
        /// Whether every CaffeinePlus.asmdef's csc.rsp holds this project's map, so the pdb its
        /// compile wrote names /course and no folder of the author's (review B-2). False when
        /// there is no asmdef, or one has no map.
        /// </summary>
        public static bool Mapped()
        {
            try
            {
                var any = false;
                foreach (var asmdef in Asmdefs())
                {
                    any = true;
                    var rsp = Path.Combine(Path.GetDirectoryName(asmdef) ?? "", RspFileName);
                    if (!AssemblySymbols.ShipsWithoutAuthorPath(ProjectRoot, File.Exists(rsp) ? File.ReadAllText(rsp) : null)) return false;
                }
                return any;
            }
            catch (Exception)
            {
                return false; // swallow-ok: unknown is not mapped; the symbols are left out
            }
        }

        private static string[] Asmdefs()
        {
            try { return Directory.GetFiles(Application.dataPath, AsmdefFileName, SearchOption.AllDirectories); }
            catch (Exception) { return Array.Empty<string>(); /* swallow-ok: no Assets/ to search has no asmdef */ }
        }
    }
}
#endif
