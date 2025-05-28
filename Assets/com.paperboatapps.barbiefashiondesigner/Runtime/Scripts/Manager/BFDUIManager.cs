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


        [Header("Pattern Pool")]

        [SerializeField] private Button patternBtn_Prefab;
        [SerializeField] private Transform patternBtn_Parent;
        [SerializeField] private int patternPoolSize = 10;
        [SerializeField] private List<Button> patterBtn_List = new List<Button>();


        [Header("Cloths Pool")]
        [SerializeField] private Button clothBtn_Prefab;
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
            Customize_Item(BFDConstants.CustomizableItemsEnum.Pants);
        }
        public void Customize_Shoes()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Shoes);
        }

        #endregion

        void Customize_Item(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            BFDClothingHandler.Instance.Customize_ItemFn(itemsEnum);
        }

        public void ShowCategoryPanel()
        {
            BarbiePopupPanel.SetActive(true);

            categoryPanel.SetActive(true);
            customizePanel.SetActive(false);
        }
        // public void ShowCustomizePanel(BFDConstants.CustomizableItemsEnum itemsEnum, bool havePattern)
        // {
        //     BarbiePopupPanel.SetActive(false);

        //     GameObject patternUI = customizePanel.transform.GetChild(1).GetChild(0).gameObject;
        //     patternUI.SetActive(havePattern);


        //     categoryPanel.SetActive(false);
        //     customizePanel.SetActive(true);

        //     //update customize button images
        //     for (int i = 0; i < clothBtn.Length; i++)
        //     {
        //         clothBtn[i].GetComponent<Image>().sprite = customizableItems[itemsEnum][i];
        //     }

        //     //set colors to the patterns button

        //     for (int i = 0; i < patternBtn.Length; i++)
        //     {
        //         patternBtn[i].GetComponent<Image>().color = clr[i];
        //     }
        // }
        public void ShowCustomizePanel(Sprite[] cloths_thumbnails, Sprite[] patterns_thumbnails)
        {
            BarbiePopupPanel.SetActive(false);

            categoryPanel.SetActive(false);
            customizePanel.SetActive(true);

            bool havePattern = patterns_thumbnails != null && patterns_thumbnails.Length > 0;
            patternScrollView.SetActive(havePattern);

            //Setup Cloth Buttons
            bool isSufficientClothBtn = clothBtn_List.Count >= cloths_thumbnails.Length;
            if (!isSufficientClothBtn)
            {
                //Increase the pool size
                int additionalCount = cloths_thumbnails.Length - clothBtn_List.Count;
                for (int i = 0; i < additionalCount; i++)
                {
                    AddButtonToPool(clothBtn_List, clothBtn_Prefab, clothBtn_Parent);
                }
            }

            for (int i = 0; i < clothBtn_List.Count; i++)
            {
                if (i < cloths_thumbnails.Length)
                {
                    clothBtn_List[i].gameObject.SetActive(true);
                    clothBtn_List[i].GetComponent<Image>().sprite = cloths_thumbnails[i];

                    int index = i; // Capture the current index for the listener
                    clothBtn_List[i].onClick.RemoveAllListeners();
                    clothBtn_List[i].onClick.AddListener(() => SelectCloth(index));
                }
                else
                {
                    clothBtn_List[i].gameObject.SetActive(false);
                }
            }

            //Setup Pattern Buttons
            bool isSufficientPatternBtn = patterBtn_List.Count >= patterns_thumbnails.Length;
            if (!isSufficientPatternBtn)
            {
                //Increase the pool size
                int additionalCount = patterns_thumbnails.Length - patterBtn_List.Count;
                for (int i = 0; i < additionalCount; i++)
                {
                    AddButtonToPool(patterBtn_List, patternBtn_Prefab, patternBtn_Parent);
                }
            }
            for (int i = 0; i < patterBtn_List.Count; i++)
            {
                if (i < patterns_thumbnails.Length)
                {
                    patterBtn_List[i].gameObject.SetActive(true);
                    patterBtn_List[i].GetComponent<Image>().sprite = patterns_thumbnails[i];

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

        public void SelectPattern(int id)
        {
            BFDClothingHandler.Instance.SelectPattern(id);
            // BFDCharacter crrBarbie = BFDCharacter.Instance;
            // //crrBarbie.customizableItems[ClothingHandler.Instance.crrItemEnum].transform.GetChild(1).GetComponent<TextMeshPro>().text = "P " + (id + 1).ToString();
            // crrBarbie.customizableItems[BFDClothingHandler.Instance.crrItemEnum].transform.GetChild(1).GetComponent<SpriteRenderer>().color = clr[id];

        }
        public void SelectCloth(int id)
        {
            BFDClothingHandler.Instance.SelectCloth(id);
            // BFDCharacter crrBarbie = BFDCharacter.Instance;
            // //crrBarbie.customizableItems[ClothingHandler.Instance.crrItemEnum].transform.GetChild(0).GetComponent<TextMeshPro>().text = (id + 1).ToString();

            // Sprite s = customizableItems[BFDClothingHandler.Instance.crrItemEnum][id];
            // crrBarbie.customizableItems[BFDClothingHandler.Instance.crrItemEnum].transform.GetComponent<SpriteRenderer>().sprite = s;
            // crrBarbie.customizableItems[BFDClothingHandler.Instance.crrItemEnum].transform.GetComponent<SpriteMask>().sprite = s;

        }

        public void SaveCustomization()
        {
            ShowCategoryPanel();
            BFDCameraScript.Instance.ResetCam(0.5f);

            //Save the customization ...
        }

        public void ResetCustomization()
        {
            ShowCategoryPanel();
            BFDCameraScript.Instance.ResetCam(0.5f);

            //Reset the customization ...

        }

        public void RandomCostume()
        {
            //Randomize the costume...
            print("Random Costume");
        }

        public void Open_StudioMode()
        {
            //Show the studio mode panel...
            SceneManager.LoadScene(BFDConstants.Scene_Studio);

        }
        public void BackToHome()
        {
            SceneManager.LoadScene(BFDConstants.Scene_Ethnicity);
        }




        #region Helper Methods

        void AddButtonToPool(List<Button> buttonList, Button buttonPrefab, Transform parent)
        {
            Button btn = Instantiate(buttonPrefab, parent);
            btn.gameObject.SetActive(false);
            buttonList.Add(btn);
        }
        #endregion
    }
}
