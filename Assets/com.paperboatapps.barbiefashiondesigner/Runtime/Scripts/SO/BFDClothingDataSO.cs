using System;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [Serializable]
    public struct ClothingData
    {
        public BFDConstants.ThemesEnum theme;
        public bool allowMixAndMatch;//On pressing random outfit, can this theme be mixed with default theme

        [SerializedDictionary("Item", "SO")]
        public SerializedDictionary<BFDConstants.CustomizableItemsEnum, BFDWearableBaseSO[]> items;

        [SerializedDictionary("Patterns", "SO")]
        public SerializedDictionary<BFDConstants.CustomizableItemsEnum, BFDWearableBaseSO[]> itemsPattern;

    }

    [CreateAssetMenu(fileName = "BFDClothingData", menuName = "Barbie Fashion Designer/Clothing Data")]
    public class BFDClothingDataSO : ScriptableObject
    {
        public ClothingData[] clothingData;

        [Header("-----------------------")]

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
        public Texture mask_top_original;
        public Vector2 mask_top_offset_original;


        [Header("-----------------------")]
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
        public Texture mask_top_curvy;
        public Vector2 mask_top_offset_curvy;

        [Header("Theme Sticker")]
        [SerializedDictionary("Theme", "sticker")]
        public SerializedDictionary<BFDConstants.ThemesEnum, Sprite> themeSticker_Dict;

        [Header("-----------------------")]
        [Space]
        [Header("Runtime Patter")]
        [SerializedDictionary("layer", "offset")]
        public SerializedDictionary<BFDConstants.BodyLayerType, Vector2> runtime_PatterOffset_Dict;



        public (Texture, Vector2) GetTopMaskAndOffset()
        {
            if (BFDConstants.CURRENT_BODY_TYPE == BFDConstants.BodyType.Curvy)
            {
                return (mask_top_curvy, mask_top_offset_curvy);
            }
            else
            {
                return (mask_top_original, mask_top_offset_original);
            }
        }

        public Sprite GetThemeSticker(BFDConstants.ThemesEnum theme)
        {
            if (themeSticker_Dict.ContainsKey(theme))
            {
                return themeSticker_Dict[theme];
            }
            return null;
        }



        public void PopulateAllThemeAssets()
        {
            BFDConstants.ThemesEnum currentTheme = BFDConstants.GetCurrentTheme();
            if (currentTheme != BFDConstants.ThemesEnum.Default)
            {
                for (int i = 0; i < clothingData.Length; i++)
                {
                    BFDConstants.ThemesEnum theme = clothingData[i].theme;
                    if (theme == currentTheme)
                    {
                        //Items
                        for (int j = 0; j < clothingData[i].items.Count; j++)//Hat, glasses  etc...
                        {
                            var allItems = clothingData[i].items.ElementAt(j).Value;
                            for (int k = 0; k < allItems.Length; k++)//Individual items
                            {
                                var item = allItems[k];
                                if (item != null)
                                {
                                    item.LoadAssetsFromPath();
                                }
                            }

                        }
                    }
                }
            }

        }
    }
}
