using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VContainer;

namespace BarbieFashionDesigner
{
    public class BFDUIManager : MonoBehaviour
    {
        [System.Obsolete("Phase 6: Use [Inject] BFDUIManager via VContainer. Instance retained for BFDCharacter and testing fallback.")]
        public static BFDUIManager Instance { get; private set; }

        [Inject] private BFDScreenBlocker _screenBlocker;
        [Inject] private BFDCurtains _curtains;
        [Inject] private BFDTutorialManager _tutorialManager;
        [Inject] private BFDCameraScript _cameraScript;
        [Inject] private IBFDClothingHandler _clothingHandler;
        [Inject] private IBFDGameState _gameState;

        private BFDScreenBlocker ScreenBlocker => _screenBlocker != null ? _screenBlocker : BFDScreenBlocker.instance;
        private BFDCurtains Curtains => _curtains != null ? _curtains : BFDCurtains.Instance;
#pragma warning disable CS0612 // Suppress obsolete warning for dual-access fallback
        private BFDTutorialManager TutorialManager => _tutorialManager != null ? _tutorialManager : BFDTutorialManager.Instance;
        private BFDCameraScript CameraScript => _cameraScript != null ? _cameraScript : BFDCameraScript.Instance;
        private IBFDClothingHandler ClothingHandler => _clothingHandler ?? (IBFDClothingHandler)BFDClothingHandler.Instance;
        private IBFDGameState GameState => _gameState ?? BFDGameState.Instance;
#pragma warning restore CS0612

        [Header("Panels")]
        [SerializeField] private GameObject categoryPanel;
        [SerializeField] private GameObject customizePanel;
        [SerializeField] private GameObject patternScrollView;
        [SerializeField] private GameObject clothScrollView;


        [Space]
        [SerializeField] private GameObject BarbiePopupPanel;
        [SerializeField] private Animation ClothingButtonAnim, propsAnim;


        [Header("Pattern Pool")]

        [SerializeField] private Button patternBtn_Prefab;
        [SerializeField] private Button patternRemoveBtn_Prefab;
        [SerializeField] private Transform patternBtn_Parent;
        [SerializeField] private int patternPoolSize = 10;
        [SerializeField] private List<Button> patterBtn_List = new List<Button>();
        [Space]//Scrollbar Animation
        [SerializeField] private AnimationCurve animCurve_PatternScrollbar;
        [SerializeField] private float animDuration_PatternScrollbar = 0.5f;
        [SerializeField] private float normalizedPosition_PatternScrollbar = 0.5f;

        public Animation patternPalletAnim;

        [Header("Cloths Pool")]
        [SerializeField] private Button clothBtn_Prefab;
        [SerializeField] private Button clothRemoveBtn_Prefab;
        [SerializeField] private Transform clothBtn_Parent;
        [SerializeField] private int clothPoolSize = 10;
        [SerializeField] private List<Button> clothBtn_List = new List<Button>();
        [Space]//Scrollbar Animation
        [SerializeField] private AnimationCurve animCurve_ClothScrollbar;
        [SerializeField] private float animDuration_ClothScrollbar = 0.5f;
        [SerializeField] private float normalizedPosition_ClothScrollbar = 0.5f;

        [Header("Lock Panel")]
        [SerializeField]
        private GameObject randomOutfitButton_Main;
        [SerializeField]
        private GameObject randomOutfitButton_Category;


#pragma warning disable CS0612 // Singleton self-assignment
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
#pragma warning restore CS0612

            categoryPanel.SetActive(true);
            customizePanel.SetActive(false);
            BarbiePopupPanel.SetActive(true);

            patternPoolSize = BFDGameConfig.Instance.Gameplay.uiPools.patternButtons;
            clothPoolSize = BFDGameConfig.Instance.Gameplay.uiPools.clothButtons;
            SetupPool();
        }
        void Start()
        {
            BFDItemLockManager.ToggleLock_RandomOutfit(randomOutfitButton_Main, GameState.IsFreeUser);
            BFDItemLockManager.ToggleLock_RandomOutfit_Category(randomOutfitButton_Category, GameState.IsFreeUser);

        }

        #region Input Methods

        public void Customize_Hat()
        {
            BFDGameEvents.RaiseVO(VO_Enum.Headwear);
            Customize_Item(BFDConstants.CustomizableItemsEnum.Hat);
        }
        public void Customize_Glasses()
        {
            BFDGameEvents.RaiseVO(VO_Enum.Eyewear);
            Customize_Item(BFDConstants.CustomizableItemsEnum.Glasses);
        }
        public void Customize_Top()
        {
            BFDGameEvents.RaiseVO(VO_Enum.Tops);
            Customize_Item(BFDConstants.CustomizableItemsEnum.Top);
        }
        public void Customize_Jacket()
        {
            print("Customize_Jacket");
            BFDGameEvents.RaiseVO(VO_Enum.Jackets);
            Customize_Item(BFDConstants.CustomizableItemsEnum.Jacket);
        }
        public void Customize_Pants()
        {
            BFDGameEvents.RaiseVO(VO_Enum.Bottoms);
            Customize_Item(BFDConstants.CustomizableItemsEnum.Bottom);
        }
        public void Customize_Shoes()
        {
            BFDGameEvents.RaiseVO(VO_Enum.Footwear);
            Customize_Item(BFDConstants.CustomizableItemsEnum.Shoes);
        }

        BFDConstants.CustomizableItemsEnum itemEnum_loopBreak;
        //Final Method
        void Customize_Item(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            if (ClothingHandler.IsCustomizing) return;

            itemEnum_loopBreak = itemsEnum;
            ClothingHandler.Customize_ItemFn(itemsEnum);
        }

        public bool ShouldBreakNextLoop(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            if (itemsEnum == itemEnum_loopBreak)
            {
                return true;
            }
            return false;
        }

        public void Customize_NextItem()
        {
            ClothingHandler.Customize_NextItem();
        }

        #endregion

        public void ShowCategoryPanel()
        {
            BarbiePopupPanel.SetActive(true);
            ShowClothingButtonAnim(true);

            categoryPanel.SetActive(true);
            customizePanel.SetActive(false);
        }

        BFDConstants.CustomizableItemsEnum currentCustomizationItem;
        public void ShowCustomizePanel(ScriptableObject[] cloths_SO, ScriptableObject[] patterns_SO, BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            currentCustomizationItem = itemsEnum;
            BarbiePopupPanel.SetActive(false);
            ShowClothingButtonAnim(false);

            categoryPanel.SetActive(false);
            customizePanel.SetActive(true);

            bool havePattern = patterns_SO != null && patterns_SO.Length > 0;
            patternScrollView.SetActive(havePattern);

            //Auto hide pattern pellte if theme is ON and item is Top or bottom
            if (itemsEnum == BFDConstants.CustomizableItemsEnum.Top || itemsEnum == BFDConstants.CustomizableItemsEnum.Bottom)
            {
                if (GameState.CurrentTheme != BFDConstants.ThemesEnum.Default)
                {
                    //AlterPatternPallet(false);
                    showingPatternPallet = false;

                    patternPalletAnim.Play("HidePatternUI_Instant");

                }
            }

            //Setup Cloth Buttons
            if (itemsEnum == BFDConstants.CustomizableItemsEnum.Top || itemsEnum == BFDConstants.CustomizableItemsEnum.Bottom || itemsEnum == BFDConstants.CustomizableItemsEnum.Shoes)
                AlterRemoveButtons(false);
            else
                AlterRemoveButtons(true);

            if (cloths_SO != null)
            {
                bool isSufficientClothBtn = clothBtn_List.Count >= cloths_SO.Length;
                if (!isSufficientClothBtn)
                {
                    //Increase the pool size
                    int additionalCount = cloths_SO.Length - clothBtn_List.Count;
                    for (int i = 0; i < additionalCount; i++)
                    {
                        AddButtonToPool(clothBtn_List, clothBtn_Prefab, clothBtn_Parent);
                    }
                }
                OverrideLockLogicSetup();

                for (int i = 0; i < clothBtn_List.Count; i++)
                {
                    if (i < cloths_SO.Length)
                    {
                        BFDWearableBaseSO crrClothSO = cloths_SO[i] as BFDWearableBaseSO;
                        bool isLocked = IsItemLocked(crrClothSO);

                        //Temp
                        if (GameState.IsFreeUser) isLocked = OverrideTheLockLogic(isLocked);

                        BFDItemLockManager.ToggleLock_Cloths(clothBtn_List[i].gameObject, isLocked);

                        clothBtn_List[i].gameObject.SetActive(true);
                        clothBtn_List[i].GetComponent<Image>().sprite = crrClothSO.Get_Thumbnail_Sprite();

                        //Theme sticker handling
                        GameObject sticker = clothBtn_List[i].transform.GetChild(0).gameObject;
                        if (sticker != null)
                        {
                            BFDWearableBaseSO bFDWearableBaseSO = cloths_SO[i] as BFDWearableBaseSO;
                            if (bFDWearableBaseSO.theme != BFDConstants.ThemesEnum.Default)
                            {
                                sticker.SetActive(true);
#pragma warning disable CS0612 // clothingDataSO not on IBFDClothingHandler — direct Instance access required
                                sticker.GetComponent<Image>().sprite = BFDClothingHandler.Instance.clothingDataSO.GetThemeSticker(bFDWearableBaseSO.theme);
#pragma warning restore CS0612
                            }
                            else
                            {
                                sticker.SetActive(false);
                            }
                        }


                        int index = i; // Capture the current index for the listener
                        clothBtn_List[i].onClick.RemoveAllListeners();
                        clothBtn_List[i].onClick.AddListener(() => SelectCloth(index));
                    }
                    else
                    {
                        clothBtn_List[i].gameObject.SetActive(false);
                    }
                }
            }

            //Setup Pattern Buttons
            if (patterns_SO != null)
            {
                bool isSufficientPatternBtn = patterBtn_List.Count >= patterns_SO.Length;
                if (!isSufficientPatternBtn)
                {
                    //Increase the pool size
                    int additionalCount = patterns_SO.Length - patterBtn_List.Count;
                    for (int i = 0; i < additionalCount; i++)
                    {
                        AddButtonToPool(patterBtn_List, patternBtn_Prefab, patternBtn_Parent);
                    }
                }
                for (int i = 0; i < patterBtn_List.Count; i++)
                {
                    if (i < patterns_SO.Length)
                    {
                        BFDWearableBaseSO crrPatternSO = patterns_SO[i] as BFDWearableBaseSO;
                        bool isLocked = IsItemLocked(crrPatternSO);
                        BFDItemLockManager.ToggleLock_Patterns(patterBtn_List[i].gameObject, isLocked);

                        patterBtn_List[i].gameObject.SetActive(true);
                        patterBtn_List[i].GetComponent<Image>().sprite = crrPatternSO.Get_Thumbnail_Sprite();

                        //Theme sticker handling
                        GameObject sticker = patterBtn_List[i].transform.GetChild(0).gameObject;
                        if (sticker != null)
                        {
                            BFDWearableBaseSO bFDWearableBaseSO = patterns_SO[i] as BFDWearableBaseSO;
                            if (bFDWearableBaseSO.theme != BFDConstants.ThemesEnum.Default)
                            {
                                sticker.SetActive(true);
#pragma warning disable CS0612 // clothingDataSO not on IBFDClothingHandler — direct Instance access required
                                sticker.GetComponent<Image>().sprite = BFDClothingHandler.Instance.clothingDataSO.GetThemeSticker(bFDWearableBaseSO.theme);
#pragma warning restore CS0612
                            }
                            else
                            {
                                sticker.SetActive(false);
                            }
                        }

                        int index = i; // Capture the current index for the listener
                        patterBtn_List[i].onClick.RemoveAllListeners();
                        patterBtn_List[i].onClick.AddListener(() => SelectPattern(index));
                    }
                    else
                    {
                        patterBtn_List[i].gameObject.SetActive(false);
                    }
                }
            }
            ClothingHandler.CustomizationScreenOpened();//Will play the idle animation
            BFDGameEvents.RaiseCustomizationOpened(itemsEnum);

            AnimateClothAndPatternScrollBarFn();

            //Color pellet tutorial
            if (itemsEnum == BFDConstants.CustomizableItemsEnum.Top)
            {
                StartCoroutine(ShowColorPelleteTutorial());
            }

            //Pattern pellet tutorial
            if (itemsEnum == BFDConstants.CustomizableItemsEnum.Bottom)
            {
                StartCoroutine(ShowPatternPelleteTutorial());
            }

            BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.selectionScreenSlideIn);

        }

        IEnumerator ShowColorPelleteTutorial()
        {
            float waitTime = BFDGameConfig.Instance.Timing.colorPelletTutorialWait;
            yield return new WaitForSeconds(waitTime);

            int pelletIndex = BFDTutorialManager.colorPelletTutorialIndex;
            RectTransform targetColorPellet = patterBtn_List[pelletIndex].GetComponent<RectTransform>();
            TutorialManager.ShowTutorial_ClickOnColorPellet(targetColorPellet);
        }

        IEnumerator ShowPatternPelleteTutorial()
        {
            float waitTime = BFDGameConfig.Instance.Timing.tutorialPatternWait;
            yield return new WaitForSeconds(waitTime);

            int pelletIndex = BFDTutorialManager.patternPelletTutorialIndex;
            RectTransform targetPatternPellet = patterBtn_List[pelletIndex].GetComponent<RectTransform>();
            TutorialManager.ShowTutorial_ClickOnPattern(targetPatternPellet);
        }

        public void SelectPattern(int id)
        {
            ClothingHandler.SelectPattern(id);
        }
        public void RemovePattern()
        {
            ClothingHandler.RemovePattern();
        }


        public void SelectCloth(int id)
        {
            ClothingHandler.SelectCloth(id);
        }
        public void RemoveCloth()
        {
            ClothingHandler.RemoveCloth();
        }


        public void BackToCategory()
        {
            BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.zoomOut);

            ShowCategoryPanel();

            ClothingHandler.BackToCategory();

            ClothingHandler.CustomizationScreenClosed(currentCustomizationItem);
        }
        public void ResetCustomization()
        {
            ShowCategoryPanel();
            CameraScript.ResetCam(BFDGameConfig.Instance.Timing.cameraZoomDuration);

            //Reset the customization ...

        }

        public void RandomCostume()
        {
            ClothingHandler.WearRandomCloths();

        }
        public void RandomCostume_Individual()
        {
            ClothingHandler.WearRandomCloth_Individual();
        }

        public void Open_StudioMode()
        {
            BFDGameEvents.RaiseStudioEntered();
            //Show the studio mode panel...
            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_Studio, BFDGameConfig.Instance.Timing.curtainCloseDelay));

        }
        public void BackToHome()
        {
            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, BFDGameConfig.Instance.Timing.curtainCloseDelay));
        }




        #region Helper Methods

        void SetupPool()
        {
            //Setup Pattern Button Pool
            for (int i = 0; i < patternPoolSize; i++)
            {
                AddButtonToPool(patterBtn_List, patternBtn_Prefab, patternBtn_Parent);
            }

            //Setup Cloth Button Pool
            for (int i = 0; i < clothPoolSize; i++)
            {
                AddButtonToPool(clothBtn_List, clothBtn_Prefab, clothBtn_Parent);
            }
        }

        void AddButtonToPool(List<Button> buttonList, Button buttonPrefab, Transform parent)
        {
            Button btn = Instantiate(buttonPrefab, parent);
            btn.gameObject.SetActive(false);
            buttonList.Add(btn);
        }

        void AlterRemoveButtons(bool status)
        {
            patternRemoveBtn_Prefab.gameObject.SetActive(status);
            clothRemoveBtn_Prefab.gameObject.SetActive(status);
        }


        void ShowClothingButtonAnim(bool show)
        {
            if (show)
            {
                ClothingButtonAnim.Play("Show_ClothingButton");
                propsAnim.Play("Show_Props");
            }
            else
            {
                ClothingButtonAnim.Play("Hide_ClothingButton");
                propsAnim.Play("Hide_Props");
            }
        }
        IEnumerator BlockScreenAndCloseCurtains()
        {
            ScreenBlocker.ActivateScreenBlocker(true);
            yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.screenBlockerWait);//Button animation
            Curtains.CloseCurtains();
        }

        IEnumerator LoadScene(string sceneName, float delay = 0)
        {
            yield return new WaitForSeconds(delay);
            SceneManager.LoadScene(sceneName);
        }


        #region Scrollbar Animation

        public void AnimateClothAndPatternScrollBarFn()
        {
            if (animateClothAndPatternScrollBar != null)
                StopCoroutine(animateClothAndPatternScrollBar);

            animateClothAndPatternScrollBar = AnimateClothAndPatternScrollBar();
            StartCoroutine(animateClothAndPatternScrollBar);
        }

        IEnumerator animateClothAndPatternScrollBar;
        IEnumerator AnimateClothAndPatternScrollBar()
        {
            //StartCoroutine(ScrollBackAnim_ClothIEnum());
            clothScrollView.GetComponent<BFDScrollBackAnimation>().AnimateScrollBar();
            yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.scrollAnimDelay);
            // StartCoroutine(ScrollBackAnim_PatternIEnum());
            patternScrollView.GetComponent<BFDScrollBackAnimation>().AnimateScrollBar();
        }

        #endregion

        #endregion


        bool showingPatternPallet = true;
        public void AlterPatternPallet(bool status)
        {
            if (status)
            {
                if (!showingPatternPallet)
                {
                    showingPatternPallet = true;
                    patternPalletAnim.Play("ShowPatternUI");


                }
            }
            else
            {
                if (showingPatternPallet)
                {
                    showingPatternPallet = false;
                    patternPalletAnim.Play("HidePatternUI");
                }
            }

        }

        bool IsItemLocked(BFDWearableBaseSO bFDWearableBaseSO)
        {
            if (GameState.IsFreeUser)
            {
                if (bFDWearableBaseSO.itemType == BFDConstants.ItemType.Free)
                {
                    return false;
                }
                else //Paid item
                {
                    return true;
                }
            }
            else //Paid user
            {
                return false;
            }
        }

        /// <summary>
        /// This funciton is used to make the unlocked thing locked if any lock thing comes before that
        /// for ex. halloween theme 2 item is unlcoked other are locked, now in default them no matter there state evreythign will be locked
        /// </summary>

        bool overrideNow = false;

        void OverrideLockLogicSetup()
        {
            overrideNow = false;
        }
        bool OverrideTheLockLogic(bool isLocked)
        {
            if (isLocked) overrideNow = true;

            if (!overrideNow)
            {
                return isLocked;
            }
            else
            {
                return true;
            }
        }


    }
}
