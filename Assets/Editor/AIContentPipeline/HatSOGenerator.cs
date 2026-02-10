using System.IO;
using UnityEditor;
using UnityEngine;

namespace BarbieFashionDesigner.EditorTools
{
    public static class HatSOGenerator
    {
        /// <summary>
        /// Creates or updates a BFDHat_SO from extracted PSD data.
        /// Returns the created/updated SO, or null on failure.
        /// </summary>
        public static BFDHat_SO Generate(PSDExtractionResult extraction, string soOutputDir, ValidationReporter reporter)
        {
            // Ensure output directory exists in Assets/
            string soDir = soOutputDir; // e.g. "Assets/SO/WearablesSO/_Default Theme/Cloths/Hat"
            if (!AssetDatabase.IsValidFolder(soDir))
            {
                CreateFolderRecursive(soDir);
                reporter.Success($"Created directory: {soDir}");
            }

            // Import extracted PNGs into Unity (synchronous to avoid race conditions)
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            // Configure texture import settings for extracted sprites
            if (!string.IsNullOrEmpty(extraction.hatFrontPath))
                ConfigureSpriteImport(extraction.hatFrontPath, reporter);
            if (!string.IsNullOrEmpty(extraction.hatBackPath))
                ConfigureSpriteImport(extraction.hatBackPath, reporter);
            if (!string.IsNullOrEmpty(extraction.thumbnailPath))
                ConfigureSpriteImport(extraction.thumbnailPath, reporter);

            // Ensure all reimports are complete before loading sprites
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            // Determine SO asset path
            string soName = extraction.itemName.Replace("_", " "); // "Hat_001" → "Hat 001"
            string soPath = Path.Combine(soDir, $"{soName}.asset").Replace("\\", "/");

            // Check if SO already exists
            BFDHat_SO hatSO = AssetDatabase.LoadAssetAtPath<BFDHat_SO>(soPath);
            bool isUpdate = hatSO != null;

            if (hatSO == null)
            {
                hatSO = ScriptableObject.CreateInstance<BFDHat_SO>();
                AssetDatabase.CreateAsset(hatSO, soPath);
                reporter.Success($"Created new Hat SO: {soPath}");
            }
            else
            {
                reporter.Success($"Updating existing Hat SO: {soPath}");
            }

            // Load sprites from imported assets
            Sprite frontSprite = null;
            Sprite backSprite = null;
            Sprite thumbnailSprite = null;

            if (!string.IsNullOrEmpty(extraction.hatFrontPath))
                frontSprite = AssetDatabase.LoadAssetAtPath<Sprite>(extraction.hatFrontPath);
            if (!string.IsNullOrEmpty(extraction.hatBackPath))
                backSprite = AssetDatabase.LoadAssetAtPath<Sprite>(extraction.hatBackPath);
            if (!string.IsNullOrEmpty(extraction.thumbnailPath))
                thumbnailSprite = AssetDatabase.LoadAssetAtPath<Sprite>(extraction.thumbnailPath);

            // Populate SO fields
            hatSO.hatSprite = frontSprite;
            hatSO.hatSprite_back = backSprite;
            hatSO.theme = extraction.theme;
            hatSO.itemType = extraction.itemType;
            hatSO.hide_African_HairBun = extraction.hideAfricanHairBun;

            if (thumbnailSprite != null)
                hatSO.Set_Thumbnail_Sprite(thumbnailSprite);

            if (frontSprite != null)
                reporter.Success($"Assigned hat_front sprite: {extraction.hatFrontPath}");
            else
                reporter.Error($"Failed to load hat_front sprite from: {extraction.hatFrontPath}");

            if (backSprite != null)
                reporter.Success($"Assigned hat_back sprite: {extraction.hatBackPath}");
            else if (!string.IsNullOrEmpty(extraction.hatBackPath))
                reporter.Warning($"Failed to load hat_back sprite from: {extraction.hatBackPath}");
            else
                reporter.Warning("No hat_back sprite — hat will be front-only");

            // Run existing pipeline helpers
            hatSO.SaveAssetsPath();
            reporter.Success("Saved asset paths for bundle loading");

            hatSO.SetBundleName();
            string bundleName = hatSO.GetBundleName();
            if (!string.IsNullOrEmpty(bundleName))
                reporter.Success($"Bundle name assigned: {bundleName}");
            else
                reporter.Success("Free default item — no bundle name needed");

            // Save
            EditorUtility.SetDirty(hatSO);
            AssetDatabase.SaveAssets();

            if (isUpdate)
                reporter.Success($"Updated Hat SO: {soName}");
            else
                reporter.Success($"Created Hat SO: {soName}");

            return hatSO;
        }

        private static void ConfigureSpriteImport(string assetPath, ValidationReporter reporter)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;

            bool changed = false;

            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                changed = true;
            }
            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }
            if (importer.alphaIsTransparency != true)
            {
                importer.alphaIsTransparency = true;
                changed = true;
            }

            // Disable compression for quality (matches existing hat textures)
            var platformSettings = importer.GetDefaultPlatformTextureSettings();
            if (platformSettings.textureCompression != TextureImporterCompression.Uncompressed)
            {
                platformSettings.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SetPlatformTextureSettings(platformSettings);
                changed = true;
            }

            if (changed)
            {
                // SaveAndReimport persists importer settings and triggers synchronous reimport
                importer.SaveAndReimport();
                reporter.Success($"Configured sprite import: {assetPath}");
            }
        }

        private static void CreateFolderRecursive(string folderPath)
        {
            // folderPath like "Assets/SO/WearablesSO/_Default Theme/Cloths/Hat"
            string[] parts = folderPath.Replace("\\", "/").Split('/');
            string current = parts[0]; // "Assets"

            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
