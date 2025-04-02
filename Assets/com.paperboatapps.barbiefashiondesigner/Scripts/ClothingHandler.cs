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
        public Constants.ThemesEnum theme;

        [SerializedDictionary("Item", "SO")]
        [SerializeField] private SerializedDictionary<Constants.CustomizableItemsEnum, CharacterItem_SO[]> items;

        [SerializedDictionary("Patterns", "SO")]
        [SerializeField] private SerializedDictionary<Constants.CustomizableItemsEnum, CharacterItem_SO[]> itemsPattern;

    }

    public class ClothingHandler : MonoBehaviour
    {
        public static ClothingHandler Instance { get; private set; }

        //[SerializeField] private CharacterSO[] allCharacters;

        //public Character character;

        [Header("Camera controls")]
        [SerializedDictionary("Item", "Zoom value")]
        [SerializeField] SerializedDictionary<Constants.CustomizableItemsEnum, float> itemZoom_Dict;

        [SerializeField] private float zoomOffsetY = 0.5f;

        [Space]
        [SerializeField] private ClothingData[] clothingData;
        public Constants.CustomizableItemsEnum crrItemEnum;

        void OnEnable()
        {
            EventManager.OnCustomizationBegin += CustomizationBegin;
        }
        void OnDisable()
        {
            EventManager.OnCustomizationBegin -= CustomizationBegin;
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
            int selectedCharacter = Constants.CURRENT_CHARACTER;

            TextMeshPro charName = Character.Instance.gameObject.transform.Find("Text3D").GetComponent<TextMeshPro>();
            charName.text = "Barbie " + (selectedCharacter + 1);

            //Now i have to spawn respective barbie character...
        }

        public void Customize_ItemFn(Constants.CustomizableItemsEnum itemsEnum)
        {
            Vector2? itemPivot = Character.Instance.GetItems_PivotPosition(itemsEnum);
            if (itemPivot != null)
            {
                if (itemZoom_Dict.ContainsKey(itemsEnum))
                {
                    crrItemEnum = itemsEnum;
                    float zoomValue = itemZoom_Dict[itemsEnum];

                    //Camera Zoom & UI update...
                    Vector2 pivotValue = itemPivot.Value;
                    pivotValue.y += zoomOffsetY;
                    itemPivot = pivotValue;

                    CameraScript.Instance.ZoomCamera((Vector2)itemPivot, zoomValue, 0.5f);
                    bool havePattern = itemsEnum == Constants.CustomizableItemsEnum.Top || itemsEnum == Constants.CustomizableItemsEnum.Pants;
                    UIManager.Instance.ShowCustomizePanel(itemsEnum, havePattern);
                }
                else
                    Debug.LogError($"Zoom value not found for {itemsEnum}, please check the 'itemZoom_Dict' script");
            }
            else
                Debug.LogError($"Item pivot not found for {itemsEnum}, please check the 'Character' script");

        }
    }
}
