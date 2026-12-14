#if UNITY_EDITOR && !EDXR_VIEWER && UNITY_WEBGL
namespace Caffeine.Editor.Management.Processes
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using Caffeine.Editor.Build;
    using UnityEditor;
    using UnityEngine;

    /// <summary>
    /// Imports each texture of the web phone build with the phone format
    /// (<see cref="PhoneTextureFormat"/>): ASTC 4x4 when compressed, or
    /// uncompressed when its size isn't a multiple of 4. Unity's own ASTC
    /// choice (6x6) left WebGPU drawing nothing.
    ///
    /// It acts only on imports for the WebGL ASTC subtarget, which only the
    /// builder's phone pass asks for, so the desktop (DXT) imports are never
    /// touched, and the phone imports are cached under the ASTC subtarget.
    /// The format is a WebGL override set before the import reads it and put
    /// back in the postprocess step, and the importer is then marked clean,
    /// so it is never saved: Unity would otherwise re-save it, which rewrites
    /// an older .meta in today's format (seen on 170 of caffeine's own
    /// textures, which the phone pass imports along with the course's). The
    /// override itself is <see cref="PhoneTextureImport"/>'s, which notes each
    /// texture in the pass's journal before changing it.
    /// It is compiled only where WebGL is the active target (the Web builder
    /// project): no other builder's texture imports see it.
    /// </summary>
    public sealed class PhoneTexturePostprocessor : AssetPostprocessor
    {
        // Bump whenever the choice changes, so Unity imports the phone
        // textures again instead of reusing the cached ones.
        public override uint GetVersion() => 2;

        private static PhoneTextureMetaJournal _journal;
        private static PhoneTextureMetaJournal Journal => _journal ??= PhoneTextureMetaJournal.ForThisProject();

        private void OnPreprocessTexture()
        {
            if (context.selectedBuildTarget != BuildTarget.WebGL) return;
            if (EditorUserBuildSettings.webGLBuildSubtarget != WebGLTextureSubtarget.ASTC) return;
            if (!(assetImporter is TextureImporter importer)) return;

            // A failed note is listed in the journal too: most imports run in
            // import workers, whose own count never reaches the builder.
            PhoneTextureImport.Override(importer, assetPath, PhoneTextureImport.ImportedSizes(importer, assetPath, Sizes()), Journal.NoteTouched, Journal.NoteFailed);
        }

        // The import has read the format by now: the author's settings go
        // back, and the importer is marked clean so it is not saved at all.
        private void OnPostprocessTexture(Texture2D texture) => PutBack();
        private void OnPostprocessCubemap(Cubemap texture) => PutBack();
        private void OnPostprocessTexture2DArray(Texture2DArray texture) => PutBack();
        private void OnPostprocessTexture3D(Texture3D texture) => PutBack();

        private void PutBack()
        {
            if (assetImporter is TextureImporter importer) PhoneTextureImport.PutBack(importer, assetPath);
        }

        private static Dictionary<string, Vector2Int> _sizes;
        private static DateTime _sizesWritten;

        private static Dictionary<string, Vector2Int> Sizes()
        {
            var file = PhoneTextureImport.SizesFile;
            var written = File.Exists(file) ? File.GetLastWriteTimeUtc(file) : DateTime.MinValue;
            if (_sizes == null || written != _sizesWritten)
            {
                _sizes = PhoneTextureImport.ReadSizes(file);
                _sizesWritten = written;
            }

            return _sizes;
        }
    }
}
#endif
