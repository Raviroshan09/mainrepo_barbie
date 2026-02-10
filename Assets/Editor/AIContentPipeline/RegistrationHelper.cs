using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BarbieFashionDesigner.EditorTools
{
    public static class RegistrationHelper
    {
        private const string CLOTHING_DATA_ASSET_FILTER = "t:BFDClothingDataSO";

        /// <summary>
        /// Registers a hat SO in the BFDClothingDataSO for the specified theme.
        /// Returns true if registration was successful.
        /// </summary>
        public static bool RegisterHat(BFDHat_SO hatSO, ValidationReporter reporter)
        {
            var clothingData = FindClothingDataSO();
            if (clothingData == null)
            {
                reporter.Error("Could not find BFDClothingData asset in project");
                return false;
            }

            BFDConstants.ThemesEnum theme = hatSO.theme;

            // Find the ClothingData entry for this theme
            int themeIndex = -1;
            for (int i = 0; i < clothingData.clothingData.Length; i++)
            {
                if (clothingData.clothingData[i].theme == theme)
                {
                    themeIndex = i;
                    break;
                }
            }

            if (themeIndex < 0)
            {
                reporter.Error($"Theme '{theme}' not found in BFDClothingData. " +
                    "Add this theme entry manually first.");
                return false;
            }

            var items = clothingData.clothingData[themeIndex].items;
            var hatKey = BFDConstants.CustomizableItemsEnum.Hat;

            // Ensure Hat key exists in the dictionary
            if (!items.ContainsKey(hatKey))
            {
                items[hatKey] = new BFDWearableBaseSO[0];
                reporter.Warning($"Created new Hat entry in theme '{theme}'");
            }

            // Check if this SO is already registered
            var existingArray = items[hatKey];
            for (int i = 0; i < existingArray.Length; i++)
            {
                if (existingArray[i] == hatSO)
                {
                    reporter.Success($"Hat SO already registered in theme '{theme}' at index {i}");
                    return true;
                }
            }

            // Add to the array
            var newArray = new BFDWearableBaseSO[existingArray.Length + 1];
            existingArray.CopyTo(newArray, 0);
            newArray[newArray.Length - 1] = hatSO;
            items[hatKey] = newArray;

            // Save
            EditorUtility.SetDirty(clothingData);
            AssetDatabase.SaveAssets();

            reporter.Success($"Registered in BFDClothingData [{theme}] → Hat (total: {newArray.Length} hats)");
            return true;
        }

        private static BFDClothingDataSO FindClothingDataSO()
        {
            string[] guids = AssetDatabase.FindAssets(CLOTHING_DATA_ASSET_FILTER);
            if (guids.Length == 0) return null;

            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            return AssetDatabase.LoadAssetAtPath<BFDClothingDataSO>(path);
        }
    }
}
