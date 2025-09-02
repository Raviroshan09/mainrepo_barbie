using System;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesigner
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

    [CreateAssetMenu(fileName = "BFDClothingData", menuName = "Barbie Fashion Designer/Clothing Data")]
    public class BFDClothingDataSO : ScriptableObject
    {
        public ClothingData[] clothingData;

        [Space]
        public BFDColorComboSO colorComboSO;
        public BFDColorShadowSO colorShadowSO;

        [Space]
        public Vector2 referenceDimension_Original;
        [Space]
        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> topOffset_Dict_Original;

        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> jacketOffset_Dict_Original;

        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> bottomOffset_Dict_Original;

        [Space]
        public Vector2 referenceDimension_Curvy;
        [Space]
        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> topOffset_Dict_Curvy;

        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> jacketOffset_Dict_Curvy;

        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> bottomOffset_Dict_Curvy;

        [Space]
        [Header("Runtime Patter")]
        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> runtime_PatterOffset_Dict;
    }
}
