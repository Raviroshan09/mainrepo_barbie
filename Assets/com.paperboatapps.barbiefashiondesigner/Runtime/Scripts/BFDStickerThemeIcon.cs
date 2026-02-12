using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEngine;
using DG.Tweening;

namespace BarbieFashionDesigner
{
    public class BFDStickerThemeIcon : MonoBehaviour
    {
        public BFDConstants.SingleClickPref singleClickItem;

        [Space]
        public bool isCategoryItem = false;
        public BFDConstants.CustomizableItemsEnum categoryItem;

        GameObject icon;
        SpriteRenderer iconSpriteRenderer;

        void Awake()
        {
            icon = transform.GetChild(0).gameObject;
            iconSpriteRenderer = icon.GetComponent<SpriteRenderer>();

            icon.gameObject.SetActive(false);

            if (BFDConstants.GetCurrentTheme() != BFDConstants.ThemesEnum.Default)
            {
#pragma warning disable CS0612 // clothingDataSO not on IBFDClothingHandler — direct Instance access required
                Sprite crrThemeSprite = BFDClothingHandler.Instance.clothingDataSO.GetThemeSticker(BFDConstants.GetCurrentTheme());
#pragma warning restore CS0612

                //if (BFDPlayerPrefManager.GetInt(singleClickItem.ToString(), 0) == 0) return;//Not Clicked yet
                if (!haveEnoughCategoryItems()) return;//No items in this category for this theme

                iconSpriteRenderer.sprite = crrThemeSprite;
                icon.SetActive(true);
            }
        }

        public void ItemClicked()
        {
            if (icon.activeSelf)
            {
                //icon.SetActive(false);
                BFDPlayerPrefManager.SetInt(singleClickItem.ToString(), 0);
                BFDPlayerPrefManager.FlushToDisk(); // Checkpoint: icon dismissal
            }
        }

        bool haveEnoughCategoryItems()
        {
            if (!isCategoryItem)
                return true;
            else
            {
                int themeIndex = (int)BFDConstants.GetCurrentTheme();
                //Get the clothing data where theme is matched
#pragma warning disable CS0612 // clothingDataSO not on IBFDClothingHandler — direct Instance access required
                ClothingData themeData = BFDClothingHandler.Instance.clothingDataSO.clothingData.Where(x => x.theme == BFDConstants.GetCurrentTheme()).FirstOrDefault();
#pragma warning restore CS0612

                int itemCount = themeData.items[categoryItem].Length;
                return itemCount > 0;
            }
            //return BFDClothingHandler.Instance.clothingDataSO.clothingData[BFDConstants]
        }

        public void SetThemeIconTempVisiblity(bool x)
        {
            if (x)
            {
                iconSpriteRenderer.DOFade(1f, .5f);
            }
            else
            {
                iconSpriteRenderer.DOFade(0f, .5f);
            }
        }
    }
}
