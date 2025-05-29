using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using System;
using System.Linq;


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


        [SerializedDictionary("Patterns", "Support")]
        public SerializedDictionary<BFDConstants.CustomizableItemsEnum, bool> patternSupport_Dict;

        [Space]
        [SerializeField] private ClothingData[] clothingData;

        [Header("Runtime Variables")]
        public BFDConstants.CustomizableItemsEnum crrItemEnum;
        public List<ScriptableObject> crrItemList = new List<ScriptableObject>();


        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        void Start()
        {
            CustomizationBegin();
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
            //Camera Zoom to body part
            Vector2 itemPos = BFDCharacter.Instance.GetItems_PivotPosition(itemsEnum);
            if (itemZoom_Dict.ContainsKey(itemsEnum))
            {
                float zoomValue = itemZoom_Dict[itemsEnum].zoomValue;

                itemPos.y += itemZoom_Dict[itemsEnum].zoomOffsetY;

                BFDCameraScript.Instance.ZoomCamera(itemPos, zoomValue, 0.5f);
            }
            else
                Debug.LogError($"Zoom value not found for {itemsEnum}, please check the 'itemZoom_Dict'");




            //Setting up run time variables
            crrItemEnum = itemsEnum;
            crrItemList.Clear();

            //Checking theme content
            if (BFDGameManager.CurrentTheme != BFDConstants.ThemesEnum.Default)
            {
                ClothingData themeClothingData = clothingData.FirstOrDefault(data => data.theme == BFDGameManager.CurrentTheme);

                int themeItemCount = themeClothingData.items[itemsEnum].Length;
                if (themeItemCount > 0)
                {
                    crrItemList.AddRange(themeClothingData.items[itemsEnum]);
                }
            }

            //Adding default items
            ClothingData defaultClothingData = clothingData.FirstOrDefault(data => data.theme == BFDConstants.ThemesEnum.Default);
            crrItemList.AddRange(defaultClothingData.items[itemsEnum]);





            //UI Setup
            bool havePattern = patternSupport_Dict.ContainsKey(itemsEnum) && patternSupport_Dict[itemsEnum];

            //Create thumbnails array
            Sprite[] cloths_thumbnails = new Sprite[crrItemList.Count];
            for (int i = 0; i < crrItemList.Count; i++)
            {
                if (crrItemList[i] is BFDWearableBaseSO wearable)
                {
                    cloths_thumbnails[i] = wearable.thumbnail;
                }
                else
                {
                    Debug.LogError($"Item at index {i} is not of type BFDWearableBaseSO");
                }
            }

            BFDUIManager.Instance.ShowCustomizePanel(cloths_thumbnails, null);
        }


        public void SelectPattern(int index)
        {

        }
        public void SelectCloth(int index)
        {
            if (index == -1)
                BFDCharacter.Instance.RemoveCloths(crrItemEnum);
            else
                BFDCharacter.Instance.WearCloths(crrItemEnum, crrItemList[index]);
        }


        public GameObject H1, H2;

        public void H1Pressed()
        {
            H1.SetActive(true);
            H2.SetActive(false);
        }
        public void H2Pressed()
        {
            H1.SetActive(false);
            H2.SetActive(true);
        }
    }
}
