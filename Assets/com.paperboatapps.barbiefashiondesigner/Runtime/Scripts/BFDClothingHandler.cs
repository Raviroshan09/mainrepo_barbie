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

        [Space]
        [SerializeField] private ClothingData[] clothingData;

        [Space]
        public Material topMat;
        public Material bottomMat;


        [Header("Runtime Variables")]
        public bool isCustomizing = false;
        public BFDConstants.CustomizableItemsEnum crrItemEnum;
        public List<ScriptableObject> crrItemList_Cloth = new List<ScriptableObject>();
        public List<ScriptableObject> crrItemList_Pattern = new List<ScriptableObject>();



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
            isCustomizing = true;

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
            crrItemList_Cloth.Clear();
            crrItemList_Pattern.Clear();


            //Checking theme content
            if (BFDGameManager.CurrentTheme != BFDConstants.ThemesEnum.Default)
            {
                AddThemeContent(itemsEnum, BFDGameManager.CurrentTheme);
            }
            //Adding default items
            AddThemeContent(itemsEnum, BFDConstants.ThemesEnum.Default);

            //UI Setup
            BFDUIManager.Instance.ShowCustomizePanel(crrItemList_Cloth.ToArray(), crrItemList_Pattern.ToArray());
        }

        public void BackToCategory()
        {
            isCustomizing = false;

            //Reset Camera
            BFDCameraScript.Instance.ResetCam(0.5f);

            //Save the customization ...

        }

        public void Customize_NextItem()
        {
            int crrItemIndex = (int)crrItemEnum;
            crrItemIndex++;
            if (crrItemIndex >= Enum.GetValues(typeof(BFDConstants.CustomizableItemsEnum)).Length)
            {
                crrItemIndex = 0; // Loop back to the first item
            }
            BFDConstants.CustomizableItemsEnum nextItemEnum = (BFDConstants.CustomizableItemsEnum)crrItemIndex;
            Customize_ItemFn(nextItemEnum);
        }


        public void SelectPattern(int index)
        {
            if (index == -1)
                BFDCharacter.Instance.RemovePattern(crrItemEnum);
            else
                BFDCharacter.Instance.WearPattern(crrItemEnum, crrItemList_Pattern[index]);
        }

        public void SelectCloth(int index)
        {
            if (index == -1)
                BFDCharacter.Instance.RemoveCloths(crrItemEnum);
            else
                BFDCharacter.Instance.WearCloths(crrItemEnum, crrItemList_Cloth[index]);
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

        #region Helpers

        void AddThemeContent(BFDConstants.CustomizableItemsEnum itemsEnum, BFDConstants.ThemesEnum targetTheme)
        {
            ClothingData themeClothingData = clothingData.FirstOrDefault(data => data.theme == targetTheme);

            //Cloths
            if (themeClothingData.items.TryGetValue(itemsEnum, out BFDWearableBaseSO[] themeItems))
            {
                int themeItemCount = themeClothingData.items[itemsEnum].Length;
                if (themeItemCount > 0)
                {
                    crrItemList_Cloth.AddRange(themeClothingData.items[itemsEnum]);//Filling cloths
                }
            }
            else
                Debug.Log($"No items found for {itemsEnum} in theme {BFDGameManager.CurrentTheme}");


            //Patterns
            if (themeClothingData.itemsPattern.TryGetValue(itemsEnum, out BFDWearableBaseSO[] patternSO))
            {
                int themeItemCount_Ptrn = patternSO.Length;
                if (themeItemCount_Ptrn > 0)
                {
                    crrItemList_Pattern.AddRange(patternSO);//Filling patterns
                }
            }
            else
                Debug.Log($"No patterns found for {itemsEnum} in theme {BFDGameManager.CurrentTheme}");
        }

        #endregion
    }
}
