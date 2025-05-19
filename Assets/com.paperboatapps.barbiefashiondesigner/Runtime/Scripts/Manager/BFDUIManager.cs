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

        [Space]
        [SerializeField] private GameObject BarbiePopupPanel;

        [Space]
        public Button[] patternBtn;
        public Button[] clothBtn;

        [SerializedDictionary("Enum", "Item")]
        public SerializedDictionary<BFDConstants.CustomizableItemsEnum, Sprite[]> customizableItems;

        public Color[] clr;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            //subscribe pattern button
            for (int i = 0; i < patternBtn.Length; i++)
            {
                int id = i;
                patternBtn[i].onClick.AddListener(() => ChangePattern(id));
            }
            //subscribe cloth button    
            for (int i = 0; i < clothBtn.Length; i++)
            {
                int id = i;
                clothBtn[i].onClick.AddListener(() => ChangeCloth(id));
            }
            categoryPanel.SetActive(true);
            customizePanel.SetActive(false);
            BarbiePopupPanel.SetActive(true);
        }

        public void Customize_Item_Hat()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Hat);
        }
        public void Customize_Item_Glasses()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Glasses);
        }
        public void Customize_Item_Top()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Top);
        }
        public void Customize_Item_Jacket()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Jacket);
        }
        public void Customize_Item_Pants()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Pants);
        }
        public void Customize_Item_Shoes()
        {
            Customize_Item(BFDConstants.CustomizableItemsEnum.Shoes);
        }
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
        public void ShowCustomizePanel(BFDConstants.CustomizableItemsEnum itemsEnum, bool havePattern)
        {
            BarbiePopupPanel.SetActive(false);

            GameObject patternUI = customizePanel.transform.GetChild(1).GetChild(0).gameObject;
            patternUI.SetActive(havePattern);


            categoryPanel.SetActive(false);
            customizePanel.SetActive(true);

            //update customize button images
            for (int i = 0; i < clothBtn.Length; i++)
            {
                clothBtn[i].GetComponent<Image>().sprite = customizableItems[itemsEnum][i];
            }

            //set colors to the patterns button

            for (int i = 0; i < patternBtn.Length; i++)
            {
                patternBtn[i].GetComponent<Image>().color = clr[i];
            }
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

        public void ChangePattern(int id)
        {
            BFDCharacter crrBarbie = BFDCharacter.Instance;
            //crrBarbie.customizableItems[ClothingHandler.Instance.crrItemEnum].transform.GetChild(1).GetComponent<TextMeshPro>().text = "P " + (id + 1).ToString();
            crrBarbie.customizableItems[BFDClothingHandler.Instance.crrItemEnum].transform.GetChild(1).GetComponent<SpriteRenderer>().color = clr[id];

        }
        public void ChangeCloth(int id)
        {
            BFDCharacter crrBarbie = BFDCharacter.Instance;
            //crrBarbie.customizableItems[ClothingHandler.Instance.crrItemEnum].transform.GetChild(0).GetComponent<TextMeshPro>().text = (id + 1).ToString();

            Sprite s = customizableItems[BFDClothingHandler.Instance.crrItemEnum][id];
            crrBarbie.customizableItems[BFDClothingHandler.Instance.crrItemEnum].transform.GetComponent<SpriteRenderer>().sprite = s;
            crrBarbie.customizableItems[BFDClothingHandler.Instance.crrItemEnum].transform.GetComponent<SpriteMask>().sprite = s;

        }



    }
}
