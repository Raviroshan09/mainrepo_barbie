using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BarbieFashionDesinger
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Panels")]

        [SerializeField] private GameObject categoryPanel;
        [SerializeField] private GameObject customizePanel;

        public Button[] patternBtn;
        public Button[] clothBtn;

        [SerializedDictionary("Enum", "Item")]
        public SerializedDictionary<Constants.CustomizableItemsEnum, Sprite[]> customizableItems;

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
        }

        public void Customize_Item_Hat()
        {
            Customize_Item(Constants.CustomizableItemsEnum.Hat);
        }
        public void Customize_Item_Glasses()
        {
            Customize_Item(Constants.CustomizableItemsEnum.Glasses);
        }
        public void Customize_Item_Top()
        {
            Customize_Item(Constants.CustomizableItemsEnum.Top);
        }
        public void Customize_Item_Jacket()
        {
            Customize_Item(Constants.CustomizableItemsEnum.Jacket);
        }
        public void Customize_Item_Pants()
        {
            Customize_Item(Constants.CustomizableItemsEnum.Pants);
        }
        public void Customize_Item_Shoes()
        {
            Customize_Item(Constants.CustomizableItemsEnum.Shoes);
        }


        void Customize_Item(Constants.CustomizableItemsEnum itemsEnum)
        {
            ClothingHandler.Instance.Customize_ItemFn(itemsEnum);
        }



        public void ShowCategoryPanel()
        {
            categoryPanel.SetActive(true);
            customizePanel.SetActive(false);
        }
        public void ShowCustomizePanel(Constants.CustomizableItemsEnum itemsEnum)
        {
            if (itemsEnum == Constants.CustomizableItemsEnum.Top || itemsEnum == Constants.CustomizableItemsEnum.Pants)
            {
                customizePanel.transform.GetChild(1).GetChild(0).gameObject.SetActive(true);
            }
            else
            {
                customizePanel.transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
            }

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
            CameraScript.Instance.ResetCam(0.5f);

            //Save the customization ...

        }

        public void ResetCustomization()
        {
            ShowCategoryPanel();
            CameraScript.Instance.ResetCam(0.5f);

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
            SceneManager.LoadScene(Constants.Scene_Studio);

        }
        public void BackToHome()
        {
            SceneManager.LoadScene(Constants.Scene_CharacterSelection);
        }

        public void ChangePattern(int id)
        {
            Character crrBarbie = Character.Instance;
            //crrBarbie.customizableItems[ClothingHandler.Instance.crrItemEnum].transform.GetChild(1).GetComponent<TextMeshPro>().text = "P " + (id + 1).ToString();
            crrBarbie.customizableItems[ClothingHandler.Instance.crrItemEnum].transform.GetChild(1).GetComponent<SpriteRenderer>().color = clr[id];

        }
        public void ChangeCloth(int id)
        {
            Character crrBarbie = Character.Instance;
            //crrBarbie.customizableItems[ClothingHandler.Instance.crrItemEnum].transform.GetChild(0).GetComponent<TextMeshPro>().text = (id + 1).ToString();

            Sprite s = customizableItems[ClothingHandler.Instance.crrItemEnum][id];
            crrBarbie.customizableItems[ClothingHandler.Instance.crrItemEnum].transform.GetComponent<SpriteRenderer>().sprite = s;
            crrBarbie.customizableItems[ClothingHandler.Instance.crrItemEnum].transform.GetComponent<SpriteMask>().sprite = s;

        }



    }
}
