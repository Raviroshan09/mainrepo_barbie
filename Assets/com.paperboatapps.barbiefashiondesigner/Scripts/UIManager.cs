using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BarbieFashionDesinger
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Panels")]

        [SerializeField] private GameObject categoryPanel;
        [SerializeField] private GameObject customizePanel;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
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
        public void ShowCustomizePanel()
        {
            categoryPanel.SetActive(false);
            customizePanel.SetActive(true);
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

    }
}
