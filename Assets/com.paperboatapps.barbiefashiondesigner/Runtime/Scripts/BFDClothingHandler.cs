using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using System;
using System.Linq;
using pblib;


namespace BarbieFashionDesigner
{
    public class BFDClothingHandler : MonoBehaviour
    {
        [Serializable]
        public struct zoomOffset
        {
            public float zoomValue;
            public float zoomOffsetY;
        }

        public static BFDClothingHandler Instance { get; private set; }


        //public Character character;
        [Header("Scene Values")]
        [SerializeField] private float camSize_iPad = 5.0f;
        [SerializeField] private float camSize_iPhone = 8f;

        [Space]
        [SerializedDictionary("Item", "Zoom value")]
        [SerializeField] SerializedDictionary<BFDConstants.CustomizableItemsEnum, zoomOffset> itemZoom_Dict_iPad;
        [SerializeField] SerializedDictionary<BFDConstants.CustomizableItemsEnum, zoomOffset> itemZoom_Dict_iPhone;

        //[SerializeField]
        SerializedDictionary<BFDConstants.CustomizableItemsEnum, zoomOffset> itemZoom_Dict;

        [Header("Clothing Database")]
        public BFDClothingDataSO clothingDataSO;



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
            SetupCameraZoom_Initial();

        }


        void Start()
        {
            UpdateZoomInfo_Dict();
            CustomizationBegin();
        }


        void CustomizationBegin()//Event fired from GameManager
        {
            Debug.Log("Customization Begin");
            SetupCharacter();
        }

        void SetupCharacter()
        {

            // TextMeshPro charName = BFDCharacter.Instance.gameObject.transform.Find("Text3D").GetComponent<TextMeshPro>();
            // charName.text = BFDConstants.CURRENT_ETHNICITY.ToString() + "\n" +
            //     BFDConstants.CURRENT_BODY_TYPE.ToString();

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
            if (BFDConstants.currentTheme != BFDConstants.ThemesEnum.Default)
            {
                AddThemeContent(itemsEnum, BFDConstants.currentTheme, BFDConstants.CURRENT_BODY_TYPE);//some items are specific to Original/Curvy
            }
            //Adding default items
            AddThemeContent(itemsEnum, BFDConstants.ThemesEnum.Default, BFDConstants.CURRENT_BODY_TYPE);

            //UI Setup
            BFDUIManager.Instance.ShowCustomizePanel(crrItemList_Cloth.ToArray(), crrItemList_Pattern.ToArray(), itemsEnum);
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
            BFDCharacter.Instance.WearPattern(crrItemEnum, crrItemList_Pattern[index]);
        }
        public void RemovePattern()
        {
            BFDCharacter.Instance.RemovePattern(crrItemEnum);
        }

        public void SelectCloth(int index)
        {
            BFDCharacter.Instance.WearCloths(crrItemEnum, crrItemList_Cloth[index]);
        }
        public void RemoveCloth()
        {
            BFDCharacter.Instance.RemoveCloths(crrItemEnum);
        }

        public void WearRandomCloths()
        {
            //Hat
            if (UnityEngine.Random.value < .8f)
            {
                ScriptableObject hat_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Hat);
                BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Hat, hat_SO);
            }
            else
            {
                BFDCharacter.Instance.RemoveCloths(BFDConstants.CustomizableItemsEnum.Hat);
            }


            //Glasses
            if (UnityEngine.Random.value < .8f)
            {
                ScriptableObject glasses_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Glasses);
                BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Glasses, glasses_SO);
            }
            else
            {
                BFDCharacter.Instance.RemoveCloths(BFDConstants.CustomizableItemsEnum.Glasses);
            }


            //Top
            ScriptableObject top_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Top);
            BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Top, top_SO);

            //Jacket
            if (UnityEngine.Random.value < .6f)
            {
                ScriptableObject jacket_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Jacket);
                BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Jacket, jacket_SO);
            }
            else
            {
                BFDCharacter.Instance.RemoveCloths(BFDConstants.CustomizableItemsEnum.Jacket);
            }


            //Bottom
            ScriptableObject bottom_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Bottom);
            BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Bottom, bottom_SO);

            //Shoes
            ScriptableObject shoes_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Shoes);
            BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Shoes, shoes_SO);

            //Patterns Top
            ScriptableObject topPatternSo = GetRandomSO_Patterns(BFDConstants.CustomizableItemsEnum.Top);
            BFDCharacter.Instance.WearPattern(BFDConstants.CustomizableItemsEnum.Top, topPatternSo);

            //Patterns Bottom
            ScriptableObject bottomPatternSo = GetRandomSO_Patterns(BFDConstants.CustomizableItemsEnum.Bottom);
            BFDCharacter.Instance.WearPattern(BFDConstants.CustomizableItemsEnum.Bottom, bottomPatternSo);

        }

        public void WearRandomCloth_Individual()
        {
            switch (crrItemEnum)
            {
                case BFDConstants.CustomizableItemsEnum.Hat:
                    ScriptableObject hat_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Hat);
                    BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Hat, hat_SO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Glasses:
                    ScriptableObject glasses_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Glasses);
                    BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Glasses, glasses_SO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Top:

                    ScriptableObject top_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Top);
                    BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Top, top_SO);

                    ScriptableObject topPatternSo = GetRandomSO_Patterns(BFDConstants.CustomizableItemsEnum.Top);
                    BFDCharacter.Instance.WearPattern(BFDConstants.CustomizableItemsEnum.Top, topPatternSo);

                    break;
                case BFDConstants.CustomizableItemsEnum.Jacket:
                    ScriptableObject jacket_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Jacket);
                    BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Jacket, jacket_SO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Bottom:

                    ScriptableObject bottom_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Bottom);
                    BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Bottom, bottom_SO);

                    ScriptableObject bottomPatternSo = GetRandomSO_Patterns(BFDConstants.CustomizableItemsEnum.Bottom);
                    BFDCharacter.Instance.WearPattern(BFDConstants.CustomizableItemsEnum.Bottom, bottomPatternSo);

                    break;
                case BFDConstants.CustomizableItemsEnum.Shoes:
                    ScriptableObject shoes_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Shoes);
                    BFDCharacter.Instance.WearCloths(BFDConstants.CustomizableItemsEnum.Shoes, shoes_SO);
                    break;
                default:
                    break;
            }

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

        void AddThemeContent(BFDConstants.CustomizableItemsEnum itemsEnum, BFDConstants.ThemesEnum targetTheme, BFDConstants.BodyType bodyType)
        {
            ClothingData themeClothingData = clothingDataSO.clothingData.FirstOrDefault(data => data.theme == targetTheme);

            //Common Dictonary
            if (themeClothingData.items.TryGetValue(itemsEnum, out BFDWearableBaseSO[] themeItems))
            {
                int themeItemCount = themeClothingData.items[itemsEnum].Length;
                if (themeItemCount > 0)
                {
                    crrItemList_Cloth.AddRange(themeClothingData.items[itemsEnum]);//Filling cloths
                }
            }
            else
            {
                Debug.LogError($"No items found for {itemsEnum} in theme {targetTheme}");
            }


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
                Debug.Log($"No patterns found for {itemsEnum} in theme {BFDConstants.currentLocale}");
        }

        ScriptableObject GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum itemEnum)
        {
            int randomThemeIndex = UnityEngine.Random.Range(0, clothingDataSO.clothingData.Length);
            int randomItemIndex = UnityEngine.Random.Range(0, clothingDataSO.clothingData[randomThemeIndex].items[itemEnum].Length);

            return clothingDataSO.clothingData[randomThemeIndex].items[itemEnum][randomItemIndex];
        }

        ScriptableObject GetRandomSO_Patterns(BFDConstants.CustomizableItemsEnum itemEnum)
        {
            int randomThemeIndex = UnityEngine.Random.Range(0, clothingDataSO.clothingData.Length);
            int randomItemIndex = UnityEngine.Random.Range(0, clothingDataSO.clothingData[randomThemeIndex].itemsPattern[itemEnum].Length);

            return clothingDataSO.clothingData[randomThemeIndex].itemsPattern[itemEnum][randomItemIndex];
        }

        void SetupCameraZoom_Initial()
        {
            //Setting up camera zoom values
            if (DeviceInfo.IsPhone)
            {
                Vector3 camPos_iPhone = BFDCameraScript.Instance.transform.position;
                camPos_iPhone.y -= 1;
                BFDCameraScript.Instance.transform.position = camPos_iPhone;

                BFDCameraScript.Instance.SetZoom_Instant(camSize_iPhone);
            }
            else
            {
                BFDCameraScript.Instance.SetZoom_Instant(camSize_iPad);
            }

            BFDCameraScript.Instance.SetOG_Values();
        }

        void UpdateZoomInfo_Dict()
        {
            if (DeviceInfo.IsPhone)
            {
                print("Using iPhone zoom dictionary");
                itemZoom_Dict = itemZoom_Dict_iPhone;
            }
            else
            {
                print("Using iPad zoom dictionary");
                itemZoom_Dict = itemZoom_Dict_iPad;
            }
        }
        #endregion

        public void CustomizationScreenOpened()
        {
            BFDCharacter.Instance.GetBFDBarbieAnimation().CustomizationScreenOpened();
        }
        public void CustomizationScreenClosed(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            BFDCharacter.Instance.GetBFDBarbieAnimation().CustomizationScreenClosed(itemsEnum);
            BFDPopupBarbie.Instance.PopupBarbie_CustomizationScreenClosed(itemsEnum);
        }

        public Color GetShadowColor(Color baseColor)
        {
            return clothingDataSO.colorShadowSO.colorShadowDict.TryGetValue(baseColor, out Color shadowColor) ? shadowColor : Color.black;
        }
        public Color GetComboColor(Color baseColor)
        {
            return clothingDataSO.colorComboSO.colorComboDict.TryGetValue(baseColor, out Color comboColor) ? comboColor : Color.white;
        }
    }
}
