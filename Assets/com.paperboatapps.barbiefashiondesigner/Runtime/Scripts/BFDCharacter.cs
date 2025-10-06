using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using AYellowpaper.SerializedCollections;
using pblib;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

namespace BarbieFashionDesigner
{
    public class BFDCharacter : MonoBehaviour
    {
        public static BFDCharacter Instance { get; set; }

        public BFDGameDataSO gameDataSO;

        [Header("Main Character Reference")]
        [SerializeField] private BFDCharacterBody characterBody;
        BFDBarbieAppearance bFDBarbieAppearance;
        BFDBarbieAnimation bfdBarbieAnimation;

        [Header("Sprite Renderer Reference / Dress Holders")]
        [Space]
        [SerializeField] private SpriteRenderer hat_sr;
        [SerializeField] private SpriteRenderer hat_sr_back;

        [Space]
        [SerializeField] private SpriteRenderer glasses_sr;

        [Space]
        [SerializeField] private SpriteRenderer shoes_sr_left;
        [SerializeField] private SpriteRenderer shoes_sr_right;


        [Space]
        [SerializeField] private Transform topsHolder;
        [SerializeField] private Transform bottomsHolder;
        [SerializeField] private Transform jacketsHolder; // Not used in this code, but can be added later


        [Header("Runtime Variables")]
        public BFDTop_SO crrTop_SO;
        public BFDBottom_SO crrBottom_SO;
        public BFDJacket_SO crrJacket_SO;

        public GameObject crrTopHolder;
        public GameObject crrBottomHolder;
        public GameObject crrJacketHolder;

        [Space]
        [SerializedDictionary("Tops SO", "Pattern SO")]
        public SerializedDictionary<ScriptableObject, ScriptableObject> topsPattern_Dict;
        public SerializedDictionary<ScriptableObject, ScriptableObject> bottomPattern_Dict;

        //[SerializeField] private GameObject bodyMask;
        [SerializeField] private SpriteRenderer body_torso, body_legs;

        GameObject parentHolder;

        BarbiePlacementData gameplayPlacementData;
        BarbiePlacementData studioPlacementData;

        public bool isLongFrock = false;

        void Awake()
        {
            if (Instance == null)
            {
                print("BFDCharacter instance created");
                Instance = this;
                parentHolder = transform.parent.gameObject;
                DontDestroyOnLoad(parentHolder);
            }
            else
            {
                print("Duplicate BFDCharacter instance destroyed");
                Destroy(gameObject);
            }
            SetPlacementData();

            // if (characterBody != null) Destroy(characterBody.gameObject);
            // if (BFDConstants.CURRENT_BODY_TYPE == BFDConstants.BodyType.Original)
            // {
            //     characterBody = Instantiate(gameDataSO.barbie_Original, transform).GetComponent<BFDCharacterBody>();
            // }
            // else if (BFDConstants.CURRENT_BODY_TYPE == BFDConstants.BodyType.Curvy)
            // {
            //     characterBody = Instantiate(gameDataSO.barbie_Curvy, transform).GetComponent<BFDCharacterBody>();
            // }
            // CacheReflectionInfo();
            // BindCloth_ToCharacter(characterBody.Get_RootBone());

            bFDBarbieAppearance = characterBody.GetComponent<BFDBarbieAppearance>();
            bFDBarbieAppearance.SwitchEthnicity(BFDConstants.CURRENT_ETHNICITY);

            bfdBarbieAnimation = characterBody.GetComponent<BFDBarbieAnimation>();
            bfdBarbieAnimation.StartGameplayAnimation();

            // Initialize the sprite renderers
            hat_sr.enabled = false;
            hat_sr_back.enabled = false;
            glasses_sr.enabled = false;
            shoes_sr_left.enabled = false;
            shoes_sr_right.enabled = false;

            crrTopHolder = null;
            crrBottomHolder = null;
            crrJacketHolder = null;

            topsPattern_Dict.Clear();
            bottomPattern_Dict.Clear();
        }

        void Start()
        {
            RemoveHat();
            RemoveGlasses();
            RemoveShoes();

            Attach_Accessories();


            ScriptableObject firstTop = BFDClothingHandler.Instance.clothingDataSO.clothingData[0].items[BFDConstants.CustomizableItemsEnum.Top][0];
            WearCloths(BFDConstants.CustomizableItemsEnum.Top, firstTop);

            ScriptableObject firstBottom = BFDClothingHandler.Instance.clothingDataSO.clothingData[0].items[BFDConstants.CustomizableItemsEnum.Bottom][0];
            WearCloths(BFDConstants.CustomizableItemsEnum.Bottom, firstBottom);

            ScriptableObject firstShoe = BFDClothingHandler.Instance.clothingDataSO.clothingData[0].items[BFDConstants.CustomizableItemsEnum.Shoes][0];
            WearCloths(BFDConstants.CustomizableItemsEnum.Shoes, firstShoe);
        }

        void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        #region Setup Character Body

        public void SetupCharacterBody(BFDCharacterBody body)
        {
            characterBody = body;
            Attach_Accessories();
        }

        void Attach_Accessories()
        {
            if (characterBody == null)
            {
                Debug.LogError("Character Body is not assigned in BFDCharacter.");
                return;
            }

            print("body name: " + characterBody.name);

            /// ----HAT SETUP----
            Transform hatPivot = characterBody.Get_HatPivot();

            print("Hat Pivot: " + hatPivot.name);

            hat_sr.transform.SetParent(hatPivot);
            hat_sr.transform.localPosition = Vector3.zero;
            hat_sr.transform.localRotation = Quaternion.identity;
            hat_sr.transform.localScale = Vector3.one;

            hat_sr_back.transform.SetParent(hatPivot);
            hat_sr_back.transform.localPosition = Vector3.zero;
            hat_sr_back.transform.localRotation = Quaternion.identity;
            hat_sr_back.transform.localScale = Vector3.one;


            /// ----GLASSES SETUP----
            Transform glassesPivot = characterBody.Get_GlassesPivot();

            glasses_sr.transform.SetParent(glassesPivot);
            glasses_sr.transform.localPosition = Vector3.zero;
            glasses_sr.transform.localRotation = Quaternion.identity;
            glasses_sr.transform.localScale = Vector3.one;


            /// ----SHOES SETUP----
            /// Left Shoe
            Transform shoeLeftPivot = characterBody.Get_ShoeLeftPivot();
            shoes_sr_left.transform.SetParent(shoeLeftPivot);
            shoes_sr_left.transform.localPosition = Vector3.zero;
            shoes_sr_left.transform.localRotation = Quaternion.identity;
            shoes_sr_left.transform.localScale = Vector3.one;

            /// Right Shoe
            Transform shoeRightPivot = characterBody.Get_ShoeRightPivot();
            shoes_sr_right.transform.SetParent(shoeRightPivot);
            shoes_sr_right.transform.localPosition = Vector3.zero;
            shoes_sr_right.transform.localRotation = Quaternion.identity;
            shoes_sr_right.transform.localScale = Vector3.one;

        }
        #endregion

        public Vector2 GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum itemEnum)
        {
            return characterBody.Get_CustomizableItems()[itemEnum].transform.position;
        }

        #region Cloths Management ----------------------

        public void WearCloths(BFDConstants.CustomizableItemsEnum itemEnum, ScriptableObject itemSO)
        {
            switch (itemEnum)
            {
                case BFDConstants.CustomizableItemsEnum.Hat:
                    WearHat(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Glasses:
                    WearGlasses(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Top:
                    WearTop(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Jacket:
                    WearJacket(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Bottom:
                    WearBottom(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Shoes:
                    WearShoes(itemSO);
                    break;
                default:
                    Debug.LogWarning("Unsupported item enum: " + itemEnum);
                    break;
            }
        }

        public void RemoveCloths(BFDConstants.CustomizableItemsEnum itemEnum)
        {
            switch (itemEnum)
            {
                case BFDConstants.CustomizableItemsEnum.Hat:
                    RemoveHat();
                    break;
                case BFDConstants.CustomizableItemsEnum.Glasses:
                    RemoveGlasses();
                    break;
                case BFDConstants.CustomizableItemsEnum.Top:
                    RemoveTop();
                    break;
                case BFDConstants.CustomizableItemsEnum.Jacket:
                    RemoveJacket();
                    break;
                case BFDConstants.CustomizableItemsEnum.Bottom:
                    RemoveBottom();
                    break;
                case BFDConstants.CustomizableItemsEnum.Shoes:
                    RemoveShoes();
                    break;
                default:
                    Debug.LogWarning("Unsupported item enum: " + itemEnum);
                    break;
            }
        }

        /// <summary>
        /// These two function set/get the isNew'Item'Equipped  vaariable to false/true, currently used to show star particle on them if new item is equipped
        /// </summary>
        public void SetNewItemEquippedFalse()
        {
            isNewHatEquipped = false;
            isNewGlassesEquipped = false;
            isNewTopEquipped = false;
            isNewBottomEquipped = false;
            isNewJacketEquipped = false;
            isNewShoeEquipped = false;

            isNewTopPatternEquipped = false;
            isNewBottomPatternEquipped = false;
        }
        public bool IsNewItemEquipped(BFDConstants.CustomizableItemsEnum itemEnum)
        {
            if (itemEnum == BFDConstants.CustomizableItemsEnum.Hat)
            {
                return isNewHatEquipped;
            }
            else if (itemEnum == BFDConstants.CustomizableItemsEnum.Glasses)
            {
                return isNewGlassesEquipped;
            }
            else if (itemEnum == BFDConstants.CustomizableItemsEnum.Top)
            {
                if (isNewTopEquipped || isNewTopPatternEquipped)
                    return true;
                else
                    return false;
            }
            else if (itemEnum == BFDConstants.CustomizableItemsEnum.Bottom)
            {
                if (isNewBottomEquipped || isNewBottomPatternEquipped)
                    return true;
                else
                    return false;
            }
            else if (itemEnum == BFDConstants.CustomizableItemsEnum.Jacket)
            {
                return isNewJacketEquipped;
            }
            else if (itemEnum == BFDConstants.CustomizableItemsEnum.Shoes)
            {
                return isNewShoeEquipped;
            }
            else
            {
                return false;
            }
        }

        #region Hat
        ScriptableObject lastHatSO;
        bool isNewHatEquipped = false;
        void WearHat(ScriptableObject itemSO)
        {
            if (itemSO == null)
            {
                RemoveHat();
                return;
            }
            if (itemSO == lastHatSO) return;
            lastHatSO = itemSO;

            isNewHatEquipped = true;

            BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.hatSwitch);

            bfdBarbieAnimation.PlayTopBounceAnimation();
            BFDHat_SO hatSO = itemSO as BFDHat_SO;

            Sprite hatSprite = hatSO.Get_HatSprite();
            Sprite hatSpriteBack = hatSO.Get_HatSprite_Back();

            if (hatSprite != null)
            {
                hat_sr.sprite = hatSprite;
                hat_sr.enabled = true;
            }
            else
            {
                hat_sr.enabled = false;
            }

            if (hatSpriteBack != null)
            {
                hat_sr_back.sprite = hatSpriteBack;
                hat_sr_back.enabled = true;
            }
            else
            {
                hat_sr_back.enabled = false;
            }

            // Custom African hair bun check
            bool showAfricanHairBun = hatSO.hide_African_HairBun;
            Alter_AfricanHairBun(!showAfricanHairBun);
        }

        void RemoveHat()
        {
            lastHatSO = null;
            isNewHatEquipped = false;
            Alter_AfricanHairBun(true);

            if (hat_sr.sprite == null && hat_sr_back.sprite == null)
            {
                return; // No hat to remove
            }

            BFDGameManager.Instance.Play_ObjectPoofEffect(BFDCharacter.Instance.GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum.Hat), BFDConstants.CustomizableItemsEnum.Hat);

            hat_sr.sprite = null;
            hat_sr.enabled = false;
            hat_sr_back.sprite = null;
            hat_sr_back.enabled = false;
        }

        #endregion

        #region Glasses
        ScriptableObject lastGlassesSO;
        bool isNewGlassesEquipped = false;
        public void WearGlasses(ScriptableObject itemSO)
        {
            if (itemSO == null)
            {
                RemoveGlasses();
                return;
            }
            if (itemSO == lastGlassesSO) return;
            lastGlassesSO = itemSO;

            isNewGlassesEquipped = true;

            BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.sunglassesSwitch);

            bfdBarbieAnimation.PlayTopBounceAnimation();

            BFDGlasses_SO glassesSO = itemSO as BFDGlasses_SO;

            Sprite glassesSprite = glassesSO.Get_GlassesSprite();

            if (glassesSprite != null)
            {
                glasses_sr.sprite = glassesSprite;
                glasses_sr.enabled = true;
            }
            else
            {
                glasses_sr.enabled = false;
            }
        }

        public void RemoveGlasses()
        {
            lastGlassesSO = null;
            isNewGlassesEquipped = false;
            if (glasses_sr.sprite == null)
            {
                return; // No glasses to remove
            }
            BFDGameManager.Instance.Play_ObjectPoofEffect(BFDCharacter.Instance.GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum.Glasses), BFDConstants.CustomizableItemsEnum.Glasses);

            glasses_sr.sprite = null;
            glasses_sr.enabled = false;
        }

        #endregion

        #region Shoes

        ScriptableObject lastShoeSO;
        bool isNewShoeEquipped = false;
        public void WearShoes(ScriptableObject itemSO)
        {
            if (itemSO == null)
            {
                RemoveShoes();
                return;
            }
            if (itemSO == lastShoeSO) return;
            lastShoeSO = itemSO;

            isNewShoeEquipped = true;

            //bfdBarbieAnimation.PlayShoeBounceAnimation();

            BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.shoesSwitch);

            characterBody.GetComponent<BFDBarbieAppearance>().AlterDefaultShoe(false); // Ensure African hair bun is hidden when wearing a top

            BFDShoes_SO shoesSO = itemSO as BFDShoes_SO;

            Sprite leftShoeSprite = shoesSO.Get_ShoeSprite();
            Sprite rightShoeSprite = shoesSO.Get_ShoeSprite();

            if (leftShoeSprite != null)
            {
                shoes_sr_left.sprite = leftShoeSprite;
                shoes_sr_left.enabled = true;
            }
            else
            {
                shoes_sr_left.enabled = false;
            }

            if (rightShoeSprite != null)
            {
                shoes_sr_right.sprite = rightShoeSprite;
                shoes_sr_right.enabled = true;
            }
            else
            {
                shoes_sr_right.enabled = false;
            }

            //Custom check to hide foot
            bool showLegs = shoesSO.CanShowLegs();
            characterBody.GetComponent<BFDBarbieAppearance>().Set_FeetsVisibility(showLegs);

            float yOffset = shoesSO.Get_YOffset();
            transform.localPosition = new Vector3(transform.localPosition.x, yOffset, 0);
        }

        public void RemoveShoes()
        {
            lastShoeSO = null;
            isNewShoeEquipped = false;
            characterBody.GetComponent<BFDBarbieAppearance>().AlterDefaultShoe(true);
            shoes_sr_left.sprite = null;
            shoes_sr_left.enabled = false;
            shoes_sr_right.sprite = null;
            shoes_sr_right.enabled = false;

            characterBody.GetComponent<BFDBarbieAppearance>().Set_FeetsVisibility(true);

        }

        #endregion

        #region Tops

        ScriptableObject lastTopSO;
        bool isNewTopEquipped = false;
        public void WearTop(ScriptableObject itemSO)
        {
            // if (itemSO == null)//can not remove top and bottom
            // {
            //     RemoveTop();
            //     return;
            // }

            if (itemSO == lastTopSO) return;
            lastTopSO = itemSO;

            isNewTopEquipped = true;

            bfdBarbieAnimation.PlayTopBounceAnimation();

            BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.topSwitch);

            characterBody.GetComponent<BFDBarbieAppearance>().AlterDefaultTop(false); // Ensure African hair bun is hidden when wearing a top

            crrTop_SO = (BFDTop_SO)itemSO;
            BFDTop_SO topSO = itemSO as BFDTop_SO;

            //Hide pattern pallet for themematic content
            if (topSO.theme == BFDConstants.ThemesEnum.Default)
                BFDUIManager.Instance.AlterPatternPallet(true);
            else
                BFDUIManager.Instance.AlterPatternPallet(false);


            Setup_Cloth(ref crrTopHolder, topsHolder, topSO.GetClothData(BFDConstants.CURRENT_BODY_TYPE), BFDConstants.CustomizableItemsEnum.Top);

            //bodyMask.SetActive(crrTop_SO.IsBodyMaskRequired());
            AlterBodyMask(crrTop_SO.IsBodyMaskRequired());
            if (crrJacket_SO != null) AlterTopMask(crrJacket_SO.IsTopMaskRequired());
            HideTopArmsIfJacketOnTop(crrJacket_SO);

            // Check if there's a pattern for the top
            if (topsPattern_Dict.TryGetValue(itemSO, out ScriptableObject patternSO))
            {
                WearPattern_Top(patternSO);
            }
            else
            {
                RemovePattern_Top();
            }
        }

        public void RemoveTop()
        {
            lastTopSO = null;
            isNewTopEquipped = false;
            Destroy(crrTopHolder);
            characterBody.GetComponent<BFDBarbieAppearance>().AlterDefaultTop(true); // Ensure African hair bun is hidden when wearing a top
                                                                                     //bodyMask.SetActive(false);
            AlterBodyMask(false);

            // foreach (Transform child in topsHolder)
            // {
            //     Destroy(child.gameObject);
            // }
        }

        public void HideTopArmsIfJacketOnTop(BFDJacket_SO jacketSO)
        {
            print("Hiding top arms if jacket is on top");
            if (crrTopHolder == null) return;

            if (jacketSO == null)//Jacket is removed, Show full top
            {
                SO_Filler itemSOFiller = crrTopHolder.GetComponent<SO_Filler>();
                for (int i = 0; i < itemSOFiller.allChild.Count; i++)
                {
                    Transform child = itemSOFiller.allChild[i].transform;
                    child.gameObject.SetActive(true);
                }
            }
            else
            {
                for (int i = 0; i < jacketSO.GetClothData(BFDConstants.CURRENT_BODY_TYPE).Count; i++)
                {
                    if (jacketSO.GetClothData(BFDConstants.CURRENT_BODY_TYPE)[i].layerType == BFDConstants.BodyLayerType.torso) continue;

                    //Check base shape texture
                    BFDConstants.BodyLayerType layerType = jacketSO.GetClothData(BFDConstants.CURRENT_BODY_TYPE)[i].layerType;
                    List<GameObject> layerObjs = crrTopHolder.GetComponent<SO_Filler>().GetObjectListFrom_AllChildList(layerType);

                    if (jacketSO.GetClothData(BFDConstants.CURRENT_BODY_TYPE)[i].baseShapeTexture != null)
                    {
                        for (int j = 0; j < layerObjs.Count; j++)
                        {
                            layerObjs[j].SetActive(false);
                        }
                    }
                    else
                    {
                        for (int j = 0; j < layerObjs.Count; j++)
                        {
                            layerObjs[j].SetActive(true);
                        }
                    }
                }
            }

        }

        #endregion

        #region Bottoms

        ScriptableObject lastBottomSO;
        bool isNewBottomEquipped = false;
        public void WearBottom(ScriptableObject itemSO)
        {
            // if (itemSO == null)//can not remove top and bottom
            // {
            //     RemoveBottom();
            //     return;
            // }

            if (itemSO == lastBottomSO) return;
            lastBottomSO = itemSO;

            isNewBottomEquipped = true;

            bfdBarbieAnimation.PlayTopBounceAnimation();

            BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.bottomSwitch);

            characterBody.GetComponent<BFDBarbieAppearance>().AlterDefaultBottom(false); // Ensure African hair bun is hidden when wearing a top

            crrBottom_SO = (BFDBottom_SO)itemSO;
            BFDBottom_SO bottomSO = itemSO as BFDBottom_SO;

            //Hide pattern pallet for themematic content
            if (bottomSO.theme == BFDConstants.ThemesEnum.Default)
                BFDUIManager.Instance.AlterPatternPallet(true);
            else
                BFDUIManager.Instance.AlterPatternPallet(false);


            Setup_Cloth(ref crrBottomHolder, bottomsHolder, bottomSO.GetClothData(BFDConstants.CURRENT_BODY_TYPE), BFDConstants.CustomizableItemsEnum.Bottom);
            isLongFrock = bottomSO.isLongFrock;

            bool hasFrockElement = CheckIfFrockElement(bottomSO);
            if (hasFrockElement)
            {
                AlterLegsMask(false);

                Transform hipBone = characterBody.Get_FrockHolder();
                int childCount = crrBottomHolder.transform.childCount;

                List<GameObject> frockLayer = new List<GameObject>();
                for (int i = 0; i < childCount; i++)
                {
                    Transform child = crrBottomHolder.transform.GetChild(i);
                    BFDBodyPartInfo bodyPartInfo = child.GetComponent<BFDBodyPartInfo>();
                    if (bodyPartInfo.clothLayerData.layerType == BFDConstants.BodyLayerType.frock)
                    {
                        frockLayer.Add(child.gameObject);
                    }
                }
                for (int i = 0; i < frockLayer.Count; i++)
                {
                    Transform child = frockLayer[i].transform;
                    child.transform.SetParent(hipBone);
                    child.GetComponent<BFDBoneFollower>().SetLocalPosition();
                }
            }
            else
                AlterLegsMask(true);//hide top part of legs, so skin is not visible 


            // Check if there's a pattern for the bottom
            if (bottomPattern_Dict.TryGetValue(itemSO, out ScriptableObject patternSO))
            {
                WearPattern_Bottom(patternSO);
            }
            else
            {
                RemovePattern_Bottom();
            }
        }

        bool CheckIfFrockElement(BFDBottom_SO bottomSO)
        {
            bool hasFrockElement = false;
            for (int i = 0; i < bottomSO.GetClothData(BFDConstants.CURRENT_BODY_TYPE).Count; i++)
            {
                if (bottomSO.GetClothData(BFDConstants.CURRENT_BODY_TYPE)[i].layerType == BFDConstants.BodyLayerType.frock)
                {
                    hasFrockElement = true;
                    break;
                }
            }
            return hasFrockElement;
        }

        public void RemoveBottom()
        {
            lastBottomSO = null;
            isNewBottomEquipped = false;
            Destroy(crrBottomHolder);
            characterBody.GetComponent<BFDBarbieAppearance>().AlterDefaultBottom(true); // Ensure African hair bun is hidden when wearing a top

            // foreach (Transform child in bottomsHolder)
            // {
            //     Destroy(child.gameObject);
            // }
        }

        #endregion

        #region Jackets

        ScriptableObject lastJacketSO;
        bool isNewJacketEquipped = false;
        public void WearJacket(ScriptableObject itemSO)
        {
            if (itemSO == null)
            {
                RemoveJacket();
                return;
            }

            if (itemSO == lastJacketSO) return;
            lastJacketSO = itemSO;

            isNewJacketEquipped = true;

            bfdBarbieAnimation.PlayTopBounceAnimation();

            BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.jacketSwitch);

            crrJacket_SO = (BFDJacket_SO)itemSO;

            BFDJacket_SO jacketSO = itemSO as BFDJacket_SO;
            Setup_Cloth(ref crrJacketHolder, jacketsHolder, jacketSO.GetClothData(BFDConstants.CURRENT_BODY_TYPE), BFDConstants.CustomizableItemsEnum.Jacket);

            AlterTopMask(jacketSO.IsTopMaskRequired());
            HideTopArmsIfJacketOnTop(jacketSO);
        }

        public void RemoveJacket()
        {
            lastJacketSO = null;
            isNewJacketEquipped = false;
            AlterTopMask(false);
            Destroy(crrJacketHolder);
            crrJacket_SO = null;
            HideTopArmsIfJacketOnTop(null);

            // foreach (Transform child in jacketsHolder)
            // {
            //     Destroy(child.gameObject);
            // }
        }

        #endregion

        #endregion

        #region Pattern Management

        public void WearPattern(BFDConstants.CustomizableItemsEnum itemEnum, ScriptableObject itemSO)
        {
            BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.colorSwitch);

            print("Wearing pattern for item enum: " + itemEnum);
            switch (itemEnum)
            {
                case BFDConstants.CustomizableItemsEnum.Top:
                    WearPattern_Top(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Bottom:
                    WearPattern_Bottom(itemSO);
                    break;
                default:
                    Debug.LogWarning("Unsupported item enum for patterns: " + itemEnum);
                    break;
            }

        }

        public void RemovePattern(BFDConstants.CustomizableItemsEnum itemEnum)
        {
            switch (itemEnum)
            {
                case BFDConstants.CustomizableItemsEnum.Top:
                    RemovePattern_Top();
                    break;
                case BFDConstants.CustomizableItemsEnum.Bottom:
                    RemovePattern_Bottom();
                    break;
                default:
                    Debug.LogWarning("Unsupported item enum for patterns: " + itemEnum);
                    break;
            }
        }

        #region Pattern Top
        ScriptableObject lastTopPatternSO;
        bool isNewTopPatternEquipped = false;
        void WearPattern_Top(ScriptableObject itemSO)
        {
            if (itemSO == null) return;

            if (crrTopHolder == null) return;
            if (crrTop_SO.theme != BFDConstants.ThemesEnum.Default) return;

            if (itemSO == lastTopPatternSO) return;
            lastTopPatternSO = itemSO;

            isNewTopPatternEquipped = true;

            bfdBarbieAnimation.PlayTopBounceAnimation();

            BFDTopPattern_SO pattern_SO = itemSO as BFDTopPattern_SO;

            ApplyPattern(crrTopHolder, pattern_SO, crrTop_SO.CanApplyComboClr());

            // Update the pattern dictionary
            if (!topsPattern_Dict.ContainsKey(crrTop_SO))
            {
                topsPattern_Dict.Add(crrTop_SO, itemSO);
            }
            else
            {
                topsPattern_Dict[crrTop_SO] = itemSO;
            }
        }

        void RemovePattern_Top()
        {
            lastTopPatternSO = null;
            isNewTopPatternEquipped = false;
            if (crrTopHolder == null) return;

            //Remove Texture
            SO_Filler itemSOFiller = crrTopHolder.GetComponent<SO_Filler>();
            for (int i = 0; i < itemSOFiller.allChild.Count; i++)
            {
                Transform child = itemSOFiller.allChild[i].transform;
                Material mat = child.GetComponent<SpriteRenderer>().material;
                mat.SetTexture("_PatternTex", null);
                mat.SetColor("_PatternColor", new Color(0, 0, 0, 0));
            }

            // Update the pattern dictionary
            if (topsPattern_Dict.ContainsKey(crrTop_SO))
            {
                topsPattern_Dict.Remove(crrTop_SO);
            }
        }

        #endregion

        #region Pattern Bottom
        ScriptableObject lastBottomPatternSO;
        bool isNewBottomPatternEquipped = false;

        void WearPattern_Bottom(ScriptableObject itemSO)
        {
            if (itemSO == null) return;

            if (crrBottomHolder == null) return;
            if (crrBottom_SO.theme != BFDConstants.ThemesEnum.Default) return;

            if (itemSO == lastBottomPatternSO) return;
            lastBottomPatternSO = itemSO;

            isNewBottomPatternEquipped = true;


            bfdBarbieAnimation.PlayTopBounceAnimation();

            BFDTopPattern_SO pattern_SO = itemSO as BFDTopPattern_SO;

            ApplyPattern(crrBottomHolder, pattern_SO, crrBottom_SO.CanApplyComboClr());

            // Update the pattern dictionary
            if (!bottomPattern_Dict.ContainsKey(crrBottom_SO))
            {
                bottomPattern_Dict.Add(crrBottom_SO, itemSO);
            }
            else
            {
                bottomPattern_Dict[crrBottom_SO] = itemSO;
            }
        }

        void RemovePattern_Bottom()
        {
            lastBottomPatternSO = null;
            isNewBottomPatternEquipped = false;
            if (crrBottomHolder == null) return;

            //Remove Texture
            for (int i = 0; i < crrBottomHolder.transform.childCount; i++)
            {
                Transform child = crrBottomHolder.transform.GetChild(i);
                Material mat = child.GetComponent<SpriteRenderer>().material;
                mat.SetTexture("_PatternTex", null);
                mat.SetColor("_PatternColor", new Color(0, 0, 0, 0));
            }

            // Update the pattern dictionary
            if (bottomPattern_Dict.ContainsKey(crrBottom_SO))
            {
                bottomPattern_Dict.Remove(crrBottom_SO);
            }
        }

        #endregion

        void ApplyPattern(GameObject itemHolder, BFDTopPattern_SO pattern_SO, bool canApplyComboClr)
        {
            SO_Filler itemSOFiller = itemHolder.GetComponent<SO_Filler>();
            for (int i = 0; i < itemSOFiller.allChild.Count; i++)
            {
                Transform child = itemSOFiller.allChild[i].transform;
                //if (!child.gameObject.activeInHierarchy) continue;
                BFDBodyPartInfo bodyPartInfo = child.GetComponent<BFDBodyPartInfo>();
                ClothLayerData layerData = bodyPartInfo.clothLayerData;

                print("Get Layer Runtime Offset" + child.name + layerData.layerType);
                Vector2 patternOffset = GetLayerOffset_RuntimePattern(layerData.layerType);

                Material mat = child.GetComponent<SpriteRenderer>().material;

                print("Get Layer data ");

                if (layerData.isPrimaryLayer || layerData.isMask)
                {
                    if (mat.GetTexture("_BaseTex") != null)
                    {
                        //Color baseColor = pattern_SO.GetBaseColor();// BFDClothingHandler.Instance.GetBaseColor(baseColorIndex);
                        //Color shadowClr = pattern_SO.GetBaseShadowColor(); //BFDClothingHandler.Instance.GetShadowColor(baseColorIndex);

                        mat.SetColor("_BaseColor", pattern_SO.GetBaseColor());
                        mat.SetColor("_ShadowColor", pattern_SO.GetBaseShadowColor());

                        if (!layerData.isMask)
                        {
                            mat.SetTexture("_PatternTex", pattern_SO.Get_PatternTexture());
                            mat.SetColor("_PatternColor", pattern_SO.GetPatternColor());
                            mat.SetColor("_BasePatternColor", pattern_SO.GetBaseShadowColor());
                            mat.SetVector("_PatternTex_ST", new Vector4(1, 1, patternOffset.x, patternOffset.y));
                        }
                    }
                }
                else
                {
                    if (mat.GetTexture("_BaseTex") != null && canApplyComboClr)
                    {
                        // int comboClrIndex = BFDClothingHandler.Instance.GetComboColor(baseColorIndex);

                        // Color comboClr = BFDClothingHandler.Instance.GetBaseColor(comboClrIndex);
                        // Color shadowClr = BFDClothingHandler.Instance.GetShadowColor(comboClrIndex);

                        mat.SetColor("_BaseColor", pattern_SO.GetComboColor());
                        mat.SetColor("_ShadowColor", pattern_SO.GetComboShadowColor());
                        mat.SetVector("_PatternTex_ST", new Vector4(1, 1, patternOffset.x, patternOffset.y));
                    }
                }
            }
        }

        #endregion

        #region Bind Cloths

        //Need to call it first before Binding cloths...
        private void CacheReflectionInfo()
        {
            if (boneFieldInfo == null)
                boneFieldInfo = typeof(SpriteSkin).GetField("m_BoneTransforms", BindingFlags.NonPublic | BindingFlags.Instance);

            if (rootBoneProperty == null)
                rootBoneProperty = typeof(SpriteSkin).GetProperty("rootBone", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        }

        public void BindCloth_ToCharacter(Transform characterRootBone)
        {
            if (characterRootBone == null) return;

            // Cache character bones once
            Transform[] characterBones = GetAllBonesCached(characterRootBone);

            foreach (Transform child in topsHolder)
            {
                SpriteSkin skin = child.GetComponent<SpriteSkin>();
                if (skin != null)
                {
                    RebindClothToCharacter(skin, characterRootBone, characterBones);
                }
            }

            foreach (Transform child in bottomsHolder)
            {
                SpriteSkin skin = child.GetComponent<SpriteSkin>();
                if (skin != null)
                {
                    RebindClothToCharacter(skin, characterRootBone, characterBones);
                }
            }

            foreach (Transform child in jacketsHolder)
            {
                SpriteSkin skin = child.GetComponent<SpriteSkin>();
                if (skin != null)
                {
                    RebindClothToCharacter(skin, characterRootBone, characterBones);
                }
            }


        }

        //Getting all character bones here...
        private Dictionary<string, Transform> boneCache;
        private Transform[] GetAllBonesCached(Transform root)
        {
            if (boneCache == null)
            {
                boneCache = new Dictionary<string, Transform>();
                List<Transform> bonesList = new List<Transform>();
                CollectBonesRecursive(root, bonesList);
                foreach (var bone in bonesList)
                {
                    if (!boneCache.ContainsKey(bone.name))
                        boneCache[bone.name] = bone;
                }
            }

            // Return just the values (not used in matching, but for structure)
            Transform[] bonesArray = new Transform[boneCache.Count];
            boneCache.Values.CopyTo(bonesArray, 0);
            return bonesArray;
        }
        private void CollectBonesRecursive(Transform current, List<Transform> list)
        {
            list.Add(current);
            for (int i = 0; i < current.childCount; i++)
                CollectBonesRecursive(current.GetChild(i), list);
        }

        //Actuall Rebinding of cloths
        private static FieldInfo boneFieldInfo;
        private static PropertyInfo rootBoneProperty;
        private void RebindClothToCharacter(SpriteSkin clothSkin, Transform characterRootBone, Transform[] characterBones)
        {
            if (clothSkin == null || characterBones == null || characterBones.Length == 0)
                return;

            // Get current cloth bones
            Transform[] clothBones = boneFieldInfo?.GetValue(clothSkin) as Transform[];
            if (clothBones == null || clothBones.Length == 0) return;

            // Map cloth bone names to character bones
            Transform[] mappedBones = new Transform[clothBones.Length];
            for (int i = 0; i < clothBones.Length; i++)
            {
                string boneName = clothBones[i].name;
                mappedBones[i] = System.Array.Find(characterBones, bone => bone.name == boneName);

                if (mappedBones[i] == null)
                {
                    Debug.LogWarning($"[BFDCloth] Bone '{boneName}' not found in character rig.");
                    mappedBones[i] = clothBones[i]; // fallback to old bone
                }
            }

            // Apply new root and bones
            clothSkin.autoRebind = true;
            rootBoneProperty?.SetValue(clothSkin, characterRootBone);
            boneFieldInfo?.SetValue(clothSkin, mappedBones);

            // Refresh SpriteSkin
            clothSkin.enabled = false;
            clothSkin.enabled = true;
        }

        #endregion

        #region Helper Methods

        void Alter_AfricanHairBun(bool isActive)
        {
            characterBody.GetComponent<BFDBarbieAppearance>().Alter_AfricanHairBun(isActive);
        }

        GameObject GetChildByName(Transform parent, string childName)
        {
            foreach (Transform child in parent)
            {
                if (child.name == childName)
                {
                    print("child found with name: " + childName);

                    return child.gameObject;
                }
            }
            return null;
        }

        GameObject GetChildContainingName(Transform parent, string childName)
        {
            foreach (Transform child in parent)
            {
                if (childName.Contains(child.name))
                {
                    return child.gameObject;
                }
            }
            return null;
        }

        public void Setup_Cloth(ref GameObject crrClothHolder, Transform clothHolder, List<ClothLayerData> clothData, BFDConstants.CustomizableItemsEnum itemType)
        {
            if (crrClothHolder != null)
            {
                Destroy(crrClothHolder);
            }
            crrClothHolder = Instantiate(clothHolder.gameObject, clothHolder.parent);
            SO_Filler crrSOFiller = crrClothHolder.GetComponent<SO_Filler>();


            crrClothHolder.name = clothHolder.name + "_Instance";
            crrClothHolder.SetActive(true);

            Vector2 referenceDimension = GetCloth_ReferenceDimension(BFDConstants.CURRENT_BODY_TYPE);
            int sortingOrderOffset = 1;

            for (int i = 0; i < clothData.Count; i++)
            {
                ClothLayerData layerData = clothData[i];

                Vector2 layerOffset = GetLayerOffset(layerData, itemType, BFDConstants.CURRENT_BODY_TYPE);


                GameObject ogObj = crrSOFiller.GetObjectFrom_Dictonary(layerData.layerType);

                GameObject childObj = Instantiate(ogObj, crrClothHolder.transform);// GetChildByName(crrClothHolder.transform, layerName);
                childObj.gameObject.SetActive(true);
                childObj.name = layerData.layerType.ToString() + "_Instance";
                crrSOFiller.SaveChildReference(childObj);


                Material newMaterial = new Material(ogObj.GetComponent<SpriteRenderer>().sharedMaterial); // Create a new instance of the material
                childObj.GetComponent<SpriteRenderer>().material = newMaterial;
                childObj.GetComponent<BFDBodyPartInfo>().clothLayerData = layerData;
                Material childMaterial = childObj.GetComponent<SpriteRenderer>().sharedMaterial;
                //childMaterial.SetVector("_ReferenceResolution", referenceDimension);

                childObj.GetComponent<BFDSortingLayer>().sortingOrder_Offset += sortingOrderOffset;//For additional layers
                sortingOrderOffset++;

                //Highlight
                if (layerData.highlightTexture != null)
                {
                    childMaterial.SetTexture("_Highlight", layerData.highlightTexture);
                    childMaterial.SetColor("_HighlightColor", layerData.highlightColor);
                    childMaterial.SetVector("_Highlight_ST", new Vector4(1, 1, layerOffset.x, layerOffset.y));// layerData.highlightOffset.x, layerData.highlightOffset.y));
                }
                else
                {
                    childMaterial.SetTexture("_Highlight", null);
                }

                //Shadow
                if (layerData.shadowTexture != null)
                {
                    childMaterial.SetTexture("_ShadowTex", layerData.shadowTexture);
                    childMaterial.SetColor("_ShadowColor", layerData.shadowColor);
                    childMaterial.SetVector("_ShadowTex_ST", new Vector4(1, 1, layerOffset.x, layerOffset.y));// layerData.shadowOffset.x, layerData.shadowOffset.y));
                }
                else
                {
                    childMaterial.SetTexture("_ShadowTex", null);
                }

                //Base Pattern
                if (layerData.basePatternTexture != null)
                {
                    childMaterial.SetTexture("_BasePattern", layerData.basePatternTexture);
                    childMaterial.SetColor("_BasePatternColor", layerData.basePatternColor);
                    childMaterial.SetVector("_BasePatternTex_ST", new Vector4(1, 1, layerOffset.x, layerOffset.y));// layerData.basePatternOffset.x, layerData.basePatternOffset.y));
                }
                else
                {
                    childMaterial.SetTexture("_BasePattern", null);
                }

                //Base Shape
                if (layerData.baseShapeTexture != null)
                {
                    childMaterial.SetTexture("_BaseTex", layerData.baseShapeTexture);
                    childMaterial.SetColor("_BaseColor", layerData.baseShapeColor);
                    childMaterial.SetVector("_BaseTex_ST", new Vector4(1, 1, layerOffset.x, layerOffset.y));// layerData.baseShapeOffset.x, layerData.baseShapeOffset.y));
                }
                else
                {
                    childMaterial.SetTexture("_BaseTex", null);
                }

                childMaterial.SetTexture("_PatternTex", null);//runtime pattern not the base pattern

            }

            crrSOFiller.DeleteAllBodyLayerExtraObject();
        }

        public void PauseCharacterAnimation(bool isStatus)
        {
            characterBody.PauseAnimator(isStatus);
        }

        void TurnOffAllChild(GameObject cloths)
        {
            for (int i = 0; i < cloths.transform.childCount; i++)
            {
                Transform child = cloths.transform.GetChild(i);
                child.gameObject.SetActive(false);
            }
        }

        public BFDCharacterBody GetCharacterBody()
        {
            return characterBody;
        }

        Vector2 GetLayerOffset(ClothLayerData layerData, BFDConstants.CustomizableItemsEnum itemType, BFDConstants.BodyType bodyType)
        {
            BFDConstants.BodyLayerType layerType = layerData.layerType;

            if (bodyType == BFDConstants.BodyType.Curvy)
            {
                if (itemType == BFDConstants.CustomizableItemsEnum.Top)
                {
                    return BFDClothingHandler.Instance.clothingDataSO.topOffset_Dict_Curvy[layerType];
                }
                else if (itemType == BFDConstants.CustomizableItemsEnum.Bottom)
                {
                    return BFDClothingHandler.Instance.clothingDataSO.bottomOffset_Dict_Curvy[layerType];
                }
                else if (itemType == BFDConstants.CustomizableItemsEnum.Jacket)
                {
                    return BFDClothingHandler.Instance.clothingDataSO.jacketOffset_Dict_Curvy[layerType];
                }
            }
            else//Original is default
            {
                if (itemType == BFDConstants.CustomizableItemsEnum.Top)
                {
                    return BFDClothingHandler.Instance.clothingDataSO.topOffset_Dict_Original[layerType];
                }
                else if (itemType == BFDConstants.CustomizableItemsEnum.Bottom)
                {
                    return BFDClothingHandler.Instance.clothingDataSO.bottomOffset_Dict_Original[layerType];
                }
                else if (itemType == BFDConstants.CustomizableItemsEnum.Jacket)
                {
                    return BFDClothingHandler.Instance.clothingDataSO.jacketOffset_Dict_Original[layerType];
                }
            }


            return Vector2.zero;
        }
        Vector2 GetLayerOffset_RuntimePattern(BFDConstants.BodyLayerType layerData)
        {
            if (BFDClothingHandler.Instance.clothingDataSO.runtime_PatterOffset_Dict.TryGetValue(layerData, out Vector2 offset))
            {
                return offset;
            }
            return Vector2.zero;
        }
        Vector2 GetCloth_ReferenceDimension(BFDConstants.BodyType bodyType)
        {
            if (bodyType == BFDConstants.BodyType.Curvy)
            {
                return BFDClothingHandler.Instance.clothingDataSO.referenceDimension_Curvy;
            }
            else
            {
                return BFDClothingHandler.Instance.clothingDataSO.referenceDimension_Original;
            }
        }


        public BFDBarbieAnimation GetBFDBarbieAnimation()
        {
            return bfdBarbieAnimation;
        }
        public BFDBarbieAppearance GetBFDBarbieAppearance()
        {
            return characterBody.GetComponent<BFDBarbieAppearance>();
        }
        public void DestroyCharacter()
        {
            Destroy(parentHolder);
        }

        void SetPlacementData()
        {
            if (DeviceInfo.IsPhone)
            {
                gameplayPlacementData = new BarbiePlacementData();
                gameplayPlacementData.position = new Vector3(.05f, -4f, 0);
                gameplayPlacementData.rotation = Quaternion.identity;
                gameplayPlacementData.scale = Vector3.one * .25f;

                studioPlacementData = new BarbiePlacementData();
                studioPlacementData.position = new Vector3(.05f, -2.85f, 0);
                studioPlacementData.rotation = Quaternion.identity;
                studioPlacementData.scale = Vector3.one * .17f;
            }
            else
            {
                gameplayPlacementData = new BarbiePlacementData();
                gameplayPlacementData.position = new Vector3(.05f, -4f, 0);
                gameplayPlacementData.rotation = Quaternion.identity;
                gameplayPlacementData.scale = Vector3.one * .25f;

                studioPlacementData = new BarbiePlacementData();
                studioPlacementData.position = new Vector3(.05f, -3.45f, 0);
                studioPlacementData.rotation = Quaternion.identity;
                studioPlacementData.scale = Vector3.one * .2f;
            }
        }
        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == BFDConstants.Scene_GamePlayMain.ToString())
            {
                // Set the character's position, rotation, and scale for the gameplay scene
                parentHolder.transform.position = gameplayPlacementData.position;
                parentHolder.transform.rotation = gameplayPlacementData.rotation;
                parentHolder.transform.localScale = gameplayPlacementData.scale;

            }
            else if (scene.name == BFDConstants.Scene_Studio.ToString())
            {
                // Set the character's position, rotation, and scale for the studio scene
                parentHolder.transform.position = studioPlacementData.position;
                parentHolder.transform.rotation = studioPlacementData.rotation;
                parentHolder.transform.localScale = studioPlacementData.scale;

            }
        }
        #endregion

        void AlterBodyMask(bool isActive)
        {
            body_torso.GetComponent<SpriteRenderer>().material.SetFloat("_MaskOpacity", isActive ? 1 : 0);
        }
        void AlterLegsMask(bool isFrock)
        {
            body_legs.GetComponent<SpriteRenderer>().material.SetFloat("_MaskOpacity", isFrock ? 1 : 0);
        }
        void AlterTopMask(bool isActive)
        {
            if (crrTopHolder == null)
            {
                return;
            }

            Texture mask;
            Vector2 offset;
            if (isActive)
            {
                (mask, offset) = BFDClothingHandler.Instance.clothingDataSO.GetTopMaskAndOffset();//original or curvy
            }
            else
            {
                mask = null;
                offset = Vector2.zero;
            }

            SO_Filler itemSOFiller = crrTopHolder.GetComponent<SO_Filler>();
            for (int i = 0; i < itemSOFiller.allChild.Count; i++)
            {
                Transform child = itemSOFiller.allChild[i].transform;
                BFDSortingLayer bFDSortingLayer = child.GetComponent<BFDSortingLayer>();
                if (bFDSortingLayer != null && bFDSortingLayer.sortingOrderEnum == BFDConstants.SortingOrderEnum.Top_Torso)
                {
                    child.GetComponent<SpriteRenderer>().material.SetTexture("_UltimateMask", mask);
                    child.GetComponent<SpriteRenderer>().material.SetVector("_UltimateMask_ST", new Vector4(1, 1, offset.x, offset.y));
                }
            }

        }
    }
    [Serializable]
    public class BarbiePlacementData
    {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
    }

}
