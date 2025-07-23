using System;
using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [Serializable]
    public struct ClothingData
    {
        public BFDConstants.ThemesEnum theme;

        [SerializedDictionary("Item", "SO")]
        public SerializedDictionary<BFDConstants.CustomizableItemsEnum, BFDWearableBaseSO[]> items;

        [SerializedDictionary("Patterns", "SO")]
        public SerializedDictionary<BFDConstants.CustomizableItemsEnum, BFDWearableBaseSO[]> itemsPattern;
    }

    [CreateAssetMenu(fileName = "BFDClothingData", menuName = "Barbie Fashion Desinger/Clothing Data")]
    public class BFDClothingDataSO : ScriptableObject
    {

        public ClothingData[] clothingData;

    }
}
