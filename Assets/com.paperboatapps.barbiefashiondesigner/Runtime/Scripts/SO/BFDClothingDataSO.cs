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

    [Serializable]
    public struct ClothingOffsetData
    {
        public Vector2 arm_l_offset;
        public Vector2 arm_r_offset;
        public Vector2 forearm_l_offset;
        public Vector2 forearm_r_offset;
        public Vector2 torso_offset;
    }

    [CreateAssetMenu(fileName = "BFDClothingData", menuName = "Barbie Fashion Desinger/Clothing Data")]
    public class BFDClothingDataSO : ScriptableObject
    {
        public ClothingData[] clothingData;
        [Space]
        public ClothingOffsetData topOffset;
        public ClothingOffsetData jacketOffset;
        public Vector2 pantOffset;
        public Vector2 frockOffset;
    }
}
