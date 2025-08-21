using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BarbieFashionDesinger
{
    public class BFDUIManager : MonoBehaviour
    {
        public static BFDUIManager Instance { get; private set; }

        [Header("Panels")]
        [SerializeField] private GameObject categoryPanel;
        [SerializeField] private GameObject customizePanel;
        [SerializeField] private GameObject patternScrollView;


        [Space]
        [SerializeField] private GameObject BarbiePopupPanel;
        [SerializeField] private Animation ClothingButtonAnim;


        [Header("Pattern Pool")]

        [SerializeField] private Button patternBtn_Prefab;
        [SerializeField] private Button patternRemoveBtn_Prefab;
        [SerializeField] private Transform patternBtn_Parent;
        [SerializeField] private int patternPoolSize = 10;
        [SerializeField] private List<Button> patterBtn_List = new List<Button>();


        [Header("Cloths Pool")]
        [SerializeField] private Button clothBtn_Prefab;
        [SerializeField] private Button clothRemoveBtn_Prefab;
        [SerializeField] private Transform clothBtn_Parent;
        [SerializeField] private int clothPoolSize = 10;
        [SerializeField] private List<Button> clothBtn_List = new List<Button>();



        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }

            categoryPanel.SetActive(true);
            customizePanel.SetActive(false);
            BarbiePopupPanel.SetActive(true);

            SetupPool();
        }

        #region Input Methods

        public void Customize_Hat()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Hat);
        }
        public void Customize_Glasses()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Glasses);
        }
        public void Customize_Top()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Top);
        }
        public void Customize_Jacket()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Jacket);
        }
        public void Customize_Pants()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Bottom);
        }
        public void Customize_Shoes()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Shoes);
        }


        //Final Method
        void Customize_Item(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            if (BFDClothingHandler.Instance.isCustomizing) return;
            BFDClothingHandler.Instance.Customize_ItemFn(itemsEnum);
        }
        public void Customize_NextItem()
        {
            BFDClothingHandler.Instance.Customize_NextItem();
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

            //Setup Cloth Buttons
            if (itemsEnum == BFDConstants.CustomizableItemsEnum.Top || itemsEnum == BFDConstants.CustomizableItemsEnum.Bottom)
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

                for (int i = 0; i < clothBtn_List.Count; i++)
                {
                    if (i < cloths_SO.Length)
                    {
                        BFDWearableBaseSO crrClothSO = cloths_SO[i] as BFDWearableBaseSO;

                        clothBtn_List[i].gameObject.SetActive(true);
                        clothBtn_List[i].GetComponent<Image>().sprite = crrClothSO.thumbnail;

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

                        patterBtn_List[i].gameObject.SetActive(true);
                        patterBtn_List[i].GetComponent<Image>().sprite = crrPatternSO.thumbnail;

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
            BFDCharacter.Instance.GetBFDBarbieAnimation().CustomizationScreenOpened();//Will play the idle animation
        }

        public void SelectPattern(int id)
        {
            BFDClothingHandler.Instance.SelectPattern(id);
        }
        public void RemovePattern()
        {
            BFDClothingHandler.Instance.SelectPattern(-1);
        }


        public void SelectCloth(int id)
        {
            BFDClothingHandler.Instance.SelectCloth(id);
        }
        public void RemoveCloth()
        {
            BFDClothingHandler.Instance.SelectCloth(-1);
        }


        public void BackToCategory()
        {
            ShowCategoryPanel();

            BFDClothingHandler.Instance.BackToCategory();

            BFDCharacter.Instance.GetBFDBarbieAnimation().CustomizationScreenClosed(currentCustomizationItem);
        }
        public void ResetCustomization()
        {
            ShowCategoryPanel();
            BFDCameraScript.Instance.ResetCam(0.5f);

            //Reset the customization ...

        }

        public void RandomCostume()
        {
            BFDClothingHandler.Instance.WearRandomCloths();
        }

        public void Open_StudioMode()
        {
            //Show the studio mode panel...
            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_Studio, .7f));

        }
        public void BackToHome()
        {
            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, .7f));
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
            }
            else
            {
                ClothingButtonAnim.Play("Hide_ClothingButton");
            }
        }
        IEnumerator BlockScreenAndCloseCurtains()
        {
            BFDScreenBlocker.instance.ActivateScreenBlocker(true);
            yield return new WaitForSeconds(0.2f);//Button animation
            BFDCurtains.Instance.CloseCurtains();
        }

        IEnumerator LoadScene(string sceneName, float delay = 0)
        {
            yield return new WaitForSeconds(delay);
            SceneManager.LoadScene(sceneName);
        }


        #endregion
    }
}
