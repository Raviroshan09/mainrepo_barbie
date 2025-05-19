using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using System;


namespace BarbieFashionDesinger
{

    [Serializable]
    public struct ClothingData
    {
        public BFDConstants.ThemesEnum theme;

        [SerializedDictionary("Item", "SO")]
        [SerializeField] private SerializedDictionary<BFDConstants.CustomizableItemsEnum, BFDWearableBaseSO[]> items;

        [SerializedDictionary("Patterns", "SO")]
        [SerializeField] private SerializedDictionary<BFDConstants.CustomizableItemsEnum, BFDWearableBaseSO[]> itemsPattern;
    }

    public class BFDClothingHandler : MonoBehaviour
    {
        public static BFDClothingHandler Instance { get; private set; }

        //[SerializeField] private CharacterSO[] allCharacters;

        //public Character character;
        [Serializable]
        public struct zoomOffset
        {
            public float zoomValue;
            public float zoomOffsetY;
        }

        [Header("Camera controls")]
        [SerializedDictionary("Item", "Zoom value")]
        [SerializeField] SerializedDictionary<BFDConstants.CustomizableItemsEnum, zoomOffset> itemZoom_Dict;


        [Space]
        [Header("Clothing options")]
        [SerializeField] private ClothingData[] clothingData;
        public BFDConstants.CustomizableItemsEnum crrItemEnum;

        void OnEnable()
        {
            BFDEventManager.OnCustomizationBegin += CustomizationBegin;
        }
        void OnDisable()
        {
            BFDEventManager.OnCustomizationBegin -= CustomizationBegin;
        }

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        void CustomizationBegin()//Event fired from GameManager
        {
            Debug.Log("Customization Begin");
            SetupCharacter();
        }

        void SetupCharacter()
        {

            TextMeshPro charName = BFDCharacter.Instance.gameObject.transform.Find("Text3D").GetComponent<TextMeshPro>();
            charName.text = BFDConstants.CURRENT_ETHNICITY.ToString() + "\n" +
                BFDConstants.CURRENT_BODY_TYPE.ToString();

            //Now i have to spawn respective barbie character...
        }

        public void Customize_ItemFn(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            Vector2? itemPivot = BFDCharacter.Instance.GetItems_PivotPosition(itemsEnum);
            if (itemPivot != null)
            {
                if (itemZoom_Dict.ContainsKey(itemsEnum))
                {
                    crrItemEnum = itemsEnum;
                    float zoomValue = itemZoom_Dict[itemsEnum].zoomValue;

                    //Camera Zoom & UI update...
                    Vector2 pivotValue = itemPivot.Value;
                    pivotValue.y += itemZoom_Dict[itemsEnum].zoomOffsetY;
                    itemPivot = pivotValue;

                    BFDCameraScript.Instance.ZoomCamera((Vector2)itemPivot, zoomValue, 0.5f);
                    bool havePattern = itemsEnum == BFDConstants.CustomizableItemsEnum.Top || itemsEnum == BFDConstants.CustomizableItemsEnum.Pants;
                    BFDUIManager.Instance.ShowCustomizePanel(itemsEnum, havePattern);
                }
                else
                    Debug.LogError($"Zoom value not found for {itemsEnum}, please check the 'itemZoom_Dict' script");
            }
            else
                Debug.LogError($"Item pivot not found for {itemsEnum}, please check the 'Character' script");

        }
    }
}
