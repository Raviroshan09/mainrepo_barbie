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
        [Space]
        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> topOffset_Dict;

        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> jacketOffset_Dict;

        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> bottomOffset_Dict;

    }
}
