using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using System;
using System.Linq;
using pblib;
using JetBrains.Annotations;
using VContainer;


namespace BarbieFashionDesigner
{
    public class BFDClothingHandler : MonoBehaviour, IBFDClothingHandler, IBFDClothingData
    {
        [Inject] private BFDPopupBarbie _popupBarbie;
        [Inject] private BFDCameraScript _cameraScript;
        private BFDUIManager _uiManager; // No [Inject]: circular dep with BFDUIManager → IBFDClothingHandler
        [Inject] private IBFDGameState _gameState;
        [Inject] private BFDCharacterProvider _characterProvider;

        private BFDPopupBarbie PopupBarbie => _popupBarbie != null ? _popupBarbie : BFDPopupBarbie.Instance;
#pragma warning disable CS0612 // Suppress obsolete warning for dual-access fallback
        private BFDCameraScript CameraScript => _cameraScript != null ? _cameraScript : BFDCameraScript.Instance;
        private BFDUIManager UIManager => _uiManager != null ? _uiManager : BFDUIManager.Instance;
        private IBFDGameState GameState => _gameState ?? BFDGameState.Instance;
        private IBFDCharacter Character
        {
            get
            {
                // Check provider first (DI path)
                var ch = _characterProvider?.Character;
                if (ch != null && ch is UnityEngine.Object obj && obj != null)
                    return ch;

                // Fallback to static singleton
#pragma warning disable CS0612
                var instance = BFDCharacter.Instance;
#pragma warning restore CS0612
                if (instance != null) // Unity's == null catches destroyed objects
                    return instance;

                return null;
            }
        }
#pragma warning restore CS0612

        [Serializable]
        public struct zoomOffset
        {
            public float zoomValue;
            public float zoomOffsetY;
        }

        [System.Obsolete("Phase 6: Use [Inject] IBFDClothingHandler via VContainer. Instance retained for clothingDataSO access and BFDCharacter/dynamic components.")]
        public static BFDClothingHandler Instance { get; private set; }

        // IBFDClothingHandler explicit property implementations
        bool IBFDClothingHandler.IsCustomizing => isCustomizing;
        BFDConstants.CustomizableItemsEnum IBFDClothingHandler.CurrentItemEnum => crrItemEnum;

        //public Character character;
        [Header("Scene Values")]
        public Transform pointA, pointB;
        public Camera cam;

        [Space]
        [SerializeField] private float camY_iPad = 0;
        [SerializeField] private float camY_iPhone = -0.75f;

        [Space]
        [SerializedDictionary("Item", "Zoom value")]
        [SerializeField] SerializedDictionary<BFDConstants.CustomizableItemsEnum, zoomOffset> itemZoom_Dict_iPad;
        [SerializeField] SerializedDictionary<BFDConstants.CustomizableItemsEnum, zoomOffset> itemZoom_Dict_iPhone;

        //[SerializeField]
        SerializedDictionary<BFDConstants.CustomizableItemsEnum, zoomOffset> itemZoom_Dict;

        [Header("Clothing Database")]
        public BFDClothingDataSO clothingDataSO;

        [Space]
        public BFDStickerThemeIcon[] themeIcons;


        [Header("Runtime Variables")]
        public bool isCustomizing = false;
        public BFDConstants.CustomizableItemsEnum crrItemEnum;
        public List<ScriptableObject> crrItemList_Cloth = new List<ScriptableObject>();
        public List<ScriptableObject> crrItemList_Pattern = new List<ScriptableObject>();



#pragma warning disable CS0612 // Singleton self-assignment
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
#pragma warning restore CS0612
            SetupCameraZoom_Initial();

        }

#if UNITY_EDITOR
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                WearRandomCloths();
            }
        }
#endif


        void Start()
        {
            //PBAssetBundleManager._Instance.PrintAllBundles();
            //clothingDataSO.PopulateAllThemeAssets();

            // Character is spawned asynchronously by BFDGameManager.Start() (coroutine).
            // It may not be ready yet — BFDGameManager destroys old children, yields a frame,
            // then instantiates the new character. Guard against the gap.
            var character = Character;
            if (character != null)
                character.GetBFDBarbieAnimation().StartGameplayAnimation();
            else
                Debug.Log("BFDClothingHandler.Start: Character not ready yet, animation will start after spawn.");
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
            //     GameState.CurrentBodyType.ToString();

            //Now i have to spawn respective barbie character...
        }

        public void Customize_ItemFn(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            print("Customize_ItemFn: ClothingHandler" + itemsEnum);

            var character = Character;
            if (character == null)
            {
                Debug.LogWarning("Customize_ItemFn: Character not ready yet, ignoring.");
                return;
            }

            isCustomizing = true;

            //Camera Zoom to body part
            Vector2 itemPos = character.GetItems_PivotPosition(itemsEnum);
            if (itemZoom_Dict.ContainsKey(itemsEnum))
            {
                float zoomValue = itemZoom_Dict[itemsEnum].zoomValue;

                itemPos.y += itemZoom_Dict[itemsEnum].zoomOffsetY;

                CameraScript.ZoomCamera(itemPos, zoomValue, BFDGameConfig.Instance.Timing.cameraZoomDuration);
            }
            else
                Debug.LogError($"Zoom value not found for {itemsEnum}, please check the 'itemZoom_Dict'");

            //Setting up run time variables
            crrItemEnum = itemsEnum;
            crrItemList_Cloth.Clear();
            crrItemList_Pattern.Clear();


            //Checking theme content
            if (GameState.CurrentTheme != BFDConstants.ThemesEnum.Default)
            {
                AddThemeContent(itemsEnum, GameState.CurrentTheme, GameState.CurrentBodyType);//ex: Glasses, Halloween, Curvy
            }
            //Adding default items
            AddThemeContent(itemsEnum, BFDConstants.ThemesEnum.Default, GameState.CurrentBodyType);

            //UI Setup
            print("ShowCustomizePanel");
            UIManager.ShowCustomizePanel(crrItemList_Cloth.ToArray(), crrItemList_Pattern.ToArray(), itemsEnum);
        }

        public void BackToCategory()
        {
            isCustomizing = false;

            //Reset Camera
            CameraScript.ResetCam(BFDGameConfig.Instance.Timing.cameraZoomDuration);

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
            if (UIManager.ShouldBreakNextLoop(nextItemEnum))
            {
                UIManager.BackToCategory();
            }
            else
            {
                Customize_ItemFn(nextItemEnum);
            }
        }


        public void SelectPattern(int index)
        {
            BFDGameEvents.RaiseEncouragementVO();
            Character.WearPattern(crrItemEnum, crrItemList_Pattern[index]);
        }
        public void RemovePattern()
        {
            Character.RemovePattern(crrItemEnum);
        }

        public void SelectCloth(int index)
        {
            BFDGameEvents.RaiseEncouragementVO();
            Character.WearCloths(crrItemEnum, crrItemList_Cloth[index]);
        }
        public void RemoveCloth()
        {
            Character.RemoveCloths(crrItemEnum);
        }

        public static bool wearingRandomOutfit = false;
        void Set_RandomOutfit_False() => wearingRandomOutfit = false;

        int GetRandomOutfitThemeIndex()
        {
            bool allowMixAndMatch = clothingDataSO.clothingData.Where(x => x.theme == GameState.CurrentTheme).FirstOrDefault().allowMixAndMatch;

            if (allowMixAndMatch)
            {
                return -1;//-1 means current theme will mixed with default theme, if default then no problem.
            }

            int randomThemeIndex = 0;//Default theme
            if (GameState.CurrentTheme != BFDConstants.ThemesEnum.Default && UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.themeMixChance)
            {
                randomThemeIndex = (int)GameState.CurrentTheme;
            }
            return randomThemeIndex;
        }

        public void WearRandomCloths()//<<---- Main random outfit function
        {
            wearingRandomOutfit = true;
            Invoke(nameof(Set_RandomOutfit_False), BFDGameConfig.Instance.Timing.randomOutfitFlagReset);

            int themeIndex = GetRandomOutfitThemeIndex();

            print("Theme: Decided :-" + (BFDConstants.ThemesEnum)themeIndex);

            BFDGameEvents.RaiseRandomOutfitVFX();
            BFDGameEvents.RaiseRandomOutfitUsed();

            //Hat
            if (UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.hatChance)
            {
                ScriptableObject hat_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Hat, themeIndex);
                Character.WearCloths(BFDConstants.CustomizableItemsEnum.Hat, hat_SO);
            }
            else
            {
                Character.RemoveCloths(BFDConstants.CustomizableItemsEnum.Hat);
            }


            //Glasses
            if (UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.glassesChance)
            {
                ScriptableObject glasses_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Glasses, themeIndex);
                Character.WearCloths(BFDConstants.CustomizableItemsEnum.Glasses, glasses_SO);
            }
            else
            {
                Character.RemoveCloths(BFDConstants.CustomizableItemsEnum.Glasses);
            }


            //Top
            ScriptableObject top_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Top, themeIndex);
            if (top_SO == null) print("Theme: Top not found");
            Character.WearCloths(BFDConstants.CustomizableItemsEnum.Top, top_SO);

            //Jacket
            if (UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.jacketChance)
            {
                ScriptableObject jacket_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Jacket, themeIndex);
                Character.WearCloths(BFDConstants.CustomizableItemsEnum.Jacket, jacket_SO);
            }
            else
            {
                Character.RemoveCloths(BFDConstants.CustomizableItemsEnum.Jacket);
            }


            //Bottom
            ScriptableObject bottom_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Bottom, themeIndex);
            if (bottom_SO == null) print("Theme: Bottom not found");
            Character.WearCloths(BFDConstants.CustomizableItemsEnum.Bottom, bottom_SO);

            //Shoes
            ScriptableObject shoes_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Shoes, themeIndex);
            Character.WearCloths(BFDConstants.CustomizableItemsEnum.Shoes, shoes_SO);

            //Patterns Top
            ScriptableObject topPatternSo = GetRandomSO_Patterns(BFDConstants.CustomizableItemsEnum.Top, themeIndex);
            Character.WearPattern(BFDConstants.CustomizableItemsEnum.Top, topPatternSo);

            //Patterns Bottom
            ScriptableObject bottomPatternSo = GetRandomSO_Patterns(BFDConstants.CustomizableItemsEnum.Bottom, themeIndex);
            Character.WearPattern(BFDConstants.CustomizableItemsEnum.Bottom, bottomPatternSo);


            print("Theme: End::::::::::");


            Character.GetBFDBarbieAnimation().RandomDressEquipped();
        }

        public void WearRandomCloth_Individual()
        {
            switch (crrItemEnum)
            {
                case BFDConstants.CustomizableItemsEnum.Hat:
                    ScriptableObject hat_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Hat);
                    Character.WearCloths(BFDConstants.CustomizableItemsEnum.Hat, hat_SO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Glasses:
                    ScriptableObject glasses_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Glasses);
                    Character.WearCloths(BFDConstants.CustomizableItemsEnum.Glasses, glasses_SO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Top:

                    ScriptableObject top_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Top);
                    Character.WearCloths(BFDConstants.CustomizableItemsEnum.Top, top_SO);

                    ScriptableObject topPatternSo = GetRandomSO_Patterns(BFDConstants.CustomizableItemsEnum.Top);
                    Character.WearPattern(BFDConstants.CustomizableItemsEnum.Top, topPatternSo);

                    break;
                case BFDConstants.CustomizableItemsEnum.Jacket:
                    ScriptableObject jacket_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Jacket);
                    Character.WearCloths(BFDConstants.CustomizableItemsEnum.Jacket, jacket_SO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Bottom:

                    ScriptableObject bottom_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Bottom);
                    Character.WearCloths(BFDConstants.CustomizableItemsEnum.Bottom, bottom_SO);

                    ScriptableObject bottomPatternSo = GetRandomSO_Patterns(BFDConstants.CustomizableItemsEnum.Bottom);
                    Character.WearPattern(BFDConstants.CustomizableItemsEnum.Bottom, bottomPatternSo);

                    break;
                case BFDConstants.CustomizableItemsEnum.Shoes:
                    ScriptableObject shoes_SO = GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum.Shoes);
                    Character.WearCloths(BFDConstants.CustomizableItemsEnum.Shoes, shoes_SO);
                    break;
                default:
                    break;
            }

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
                Debug.Log($"No patterns found for {itemsEnum} in theme {GameState.CurrentLocale}");
        }

        ScriptableObject GetRandomSO_Cloths(BFDConstants.CustomizableItemsEnum itemEnum, int themeIndex = -1)//-1 means random theme index
        {
            if (themeIndex == -1)
            {
                themeIndex = 0;
                if (GameState.CurrentTheme != BFDConstants.ThemesEnum.Default && UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.themeMixChance)
                {
                    themeIndex = (int)GameState.CurrentTheme;
                }
            }

            int totalItems = clothingDataSO.clothingData[themeIndex].items[itemEnum].Length;
            if (totalItems == 0) return null;

            int randomItemIndex = UnityEngine.Random.Range(0, clothingDataSO.clothingData[themeIndex].items[itemEnum].Length);
            return clothingDataSO.clothingData[themeIndex].items[itemEnum][randomItemIndex];
        }

        ScriptableObject GetRandomSO_Patterns(BFDConstants.CustomizableItemsEnum itemEnum, int themeIndex = -1)//-1 means any random theme
        {
            if (themeIndex == -1)
            {
                themeIndex = 0;
                if (GameState.CurrentTheme != BFDConstants.ThemesEnum.Default && UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.themeMixChance)
                {
                    if (clothingDataSO.clothingData[themeIndex].itemsPattern[itemEnum].Length > 0)//theme should have enough patterns, as some themes do not have patterns
                    {
                        themeIndex = (int)GameState.CurrentTheme;
                    }
                }
            }

            int totalItems = clothingDataSO.clothingData[themeIndex].itemsPattern[itemEnum].Length;
            if (totalItems == 0) return null;

            int randomItemIndex = UnityEngine.Random.Range(0, clothingDataSO.clothingData[themeIndex].itemsPattern[itemEnum].Length);
            return clothingDataSO.clothingData[themeIndex].itemsPattern[itemEnum][randomItemIndex];
        }

        void SetupCameraZoom_Initial()
        {
            //Setting up camera zoom values
            if (DeviceInfo.IsPhone)
            {
                Vector3 camPos_iPhone = CameraScript.transform.position;
                camPos_iPhone.y = camY_iPhone;
                CameraScript.transform.position = camPos_iPhone;

                float size = SetCameraFOV_orthographic();
                CameraScript.SetZoom_Instant(size);
            }
            else
            {
                Vector3 camPos_iPad = CameraScript.transform.position;
                camPos_iPad.y = camY_iPad;
                CameraScript.transform.position = camPos_iPad;

                float size = SetCameraFOV_orthographic();
                CameraScript.SetZoom_Instant(size);
            }

            CameraScript.SetOG_Values();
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
            var character = Character;
            if (character == null) return;
            character.SetNewItemEquippedFalse();//No new item equipped as of now!!
            character.GetBFDBarbieAnimation().CustomizationScreenOpened();
            ChangeThemeIconVisibility(false);
        }
        public void CustomizationScreenClosed(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            var character = Character;
            if (character == null) return;
            BFDGameEvents.RaiseCustomizationCompleteVFX(character.GetItems_PivotPosition(itemsEnum), itemsEnum);
            BFDGameEvents.RaiseCustomizationClosed(itemsEnum);

            character.GetBFDBarbieAnimation().CustomizationScreenClosed(itemsEnum);
            PopupBarbie.PopupBarbie_CustomizationScreenClosed(itemsEnum);
            ChangeThemeIconVisibility(true);
        }

        void ChangeThemeIconVisibility(bool x)
        {
            foreach (var icon in themeIcons)
            {
                icon.SetThemeIconTempVisiblity(x);
            }
        }

        float SetCameraFOV_orthographic()
        {
            if (!cam || !pointA || !pointB || !cam.orthographic)
                return 7.19f;

            // Get the horizontal distance between points
            float width = Mathf.Abs(pointA.position.x - pointB.position.x);

            // Compute the required orthographic size to fit horizontally
            float orthoSize = (width * 0.5f) / cam.aspect;

            print("Calculated ortho size: " + orthoSize);


            return orthoSize;
        }

        #region IBFDClothingData

        Vector2 IBFDClothingData.GetLayerOffset(BFDConstants.BodyLayerType layerType, BFDConstants.CustomizableItemsEnum itemType, BFDConstants.BodyType bodyType)
        {
            if (bodyType == BFDConstants.BodyType.Curvy)
            {
                if (itemType == BFDConstants.CustomizableItemsEnum.Top)
                    return clothingDataSO.topOffset_Dict_Curvy[layerType];
                else if (itemType == BFDConstants.CustomizableItemsEnum.Bottom)
                    return clothingDataSO.bottomOffset_Dict_Curvy[layerType];
                else if (itemType == BFDConstants.CustomizableItemsEnum.Jacket)
                    return clothingDataSO.jacketOffset_Dict_Curvy[layerType];
            }
            else
            {
                if (itemType == BFDConstants.CustomizableItemsEnum.Top)
                    return clothingDataSO.topOffset_Dict_Original[layerType];
                else if (itemType == BFDConstants.CustomizableItemsEnum.Bottom)
                    return clothingDataSO.bottomOffset_Dict_Original[layerType];
                else if (itemType == BFDConstants.CustomizableItemsEnum.Jacket)
                    return clothingDataSO.jacketOffset_Dict_Original[layerType];
            }
            return Vector2.zero;
        }

        Vector2 IBFDClothingData.GetLayerOffsetRuntimePattern(BFDConstants.BodyLayerType layerType)
        {
            if (clothingDataSO.runtime_PatterOffset_Dict.TryGetValue(layerType, out Vector2 offset))
                return offset;
            return Vector2.zero;
        }

        Vector2 IBFDClothingData.GetReferenceDimension(BFDConstants.BodyType bodyType)
        {
            if (bodyType == BFDConstants.BodyType.Curvy)
                return clothingDataSO.referenceDimension_Curvy;
            return clothingDataSO.referenceDimension_Original;
        }

        (Texture mask, Vector2 offset) IBFDClothingData.GetTopMaskAndOffset()
        {
            return clothingDataSO.GetTopMaskAndOffset();
        }

        BFDWearableBaseSO[] IBFDClothingData.GetItems(int themeIndex, BFDConstants.CustomizableItemsEnum itemType)
        {
            return clothingDataSO.clothingData[themeIndex].items[itemType];
        }

        #endregion
    }
}
