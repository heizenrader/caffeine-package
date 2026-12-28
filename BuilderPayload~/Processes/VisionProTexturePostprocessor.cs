#if UNITY_EDITOR && !EDXR_VIEWER && UNITY_VISIONOS
namespace Caffeine.Editor.Management.Processes
{
    using Caffeine.Editor.Build;
    using UnityEditor;
    using UnityEngine;

    /// <summary>
    /// Imports a texture its author sized for Quest at that size for Vision Pro too (<see cref="VisionProTextures"/>).
    /// The setting is made before the import reads it and put back after it, and the importer is marked clean, so no
    /// .meta is saved: Caffeine's own textures are the author's files (PhoneTexturePostprocessor does the same).
    /// Compiled only where Vision Pro is the active target, the VisionOS builder project.
    /// </summary>
    public sealed class VisionProTexturePostprocessor : AssetPostprocessor
    {
        // Bump whenever the choice changes, so Unity imports the textures again instead of reusing the cached ones.
        public override uint GetVersion() => 1;

        private TextureImporterPlatformSettings _authored;

        private void OnPreprocessTexture()
        {
            if (context.selectedBuildTarget != BuildTarget.VisionOS || !(assetImporter is TextureImporter importer)) return;

            var visionPro = importer.GetPlatformTextureSettings(VisionProTextures.VisionPro);
            var settings = VisionProTextures.FromQuest(importer.GetPlatformTextureSettings(VisionProTextures.Quest), visionPro);
            if (settings == null) return;

            _authored = visionPro;
            importer.SetPlatformTextureSettings(settings);
        }

        private void OnPostprocessTexture(Texture2D texture) => PutBack();
        private void OnPostprocessCubemap(Cubemap texture) => PutBack();
        private void OnPostprocessTexture2DArray(Texture2DArray texture) => PutBack();
        private void OnPostprocessTexture3D(Texture3D texture) => PutBack();

        private void PutBack()
        {
            if (_authored == null || !(assetImporter is TextureImporter importer)) return;
            importer.SetPlatformTextureSettings(_authored);
            EditorUtility.ClearDirty(importer);
            _authored = null;
        }
    }
}
#endif
