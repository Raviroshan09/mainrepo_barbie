using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// This script is used to update the look of UI items 
    /// You have to provide everyting and it will just plat with that....
    /// </summary>
    public class BFDItemLockManager : MonoBehaviour
    {

        /// <summary>
        /// CUSTOMIZATION PANEL <--
        /// These function are used to update the look of locked/unlocked items in UI
        /// The state of the item can be changed using respective SO of that item
        /// </summary>

        public static void ToggleLock_Cloths(GameObject clothBtn, bool isLocked)
        {
            GameObject lockIcon = clothBtn.transform.GetChild(1).gameObject;
            lockIcon.SetActive(isLocked);

            Button outfitButton = clothBtn.GetComponent<Button>();
            GameObject themeIcon = clothBtn.transform.GetChild(0).gameObject;
            BFDUIButton bfdBtn = clothBtn.GetComponent<BFDUIButton>();

            if (isLocked)
            {
                outfitButton.interactable = false;
                //themeIcon.GetComponent<Image>().color = Color.grey;
                bfdBtn.showLockPopupOnClick = true;

            }
            else
            {
                outfitButton.interactable = true;
                //themeIcon.GetComponent<Image>().color = Color.white;
                bfdBtn.showLockPopupOnClick = false;

            }
        }
        public static void ToggleLock_Patterns(GameObject patternBtn, bool isLocked)
        {
            GameObject lockIcon = patternBtn.transform.GetChild(1).gameObject;
            lockIcon.SetActive(isLocked);

            Button outfitButton = patternBtn.GetComponent<Button>();
            GameObject themeIcon = patternBtn.transform.GetChild(0).gameObject;
            BFDUIButton bfdBtn = patternBtn.GetComponent<BFDUIButton>();

            if (isLocked)
            {
                outfitButton.interactable = false;
                //themeIcon.GetComponent<Image>().color = Color.grey;
                bfdBtn.showLockPopupOnClick = true;
            }
            else
            {
                outfitButton.interactable = true;
                //themeIcon.GetComponent<Image>().color = Color.white;
                bfdBtn.showLockPopupOnClick = false;
            }
        }


        /// <summary>
        /// RANDOM OUTFIT BUTTON <--
        /// Random Outfit Button Lock & unlock
        /// For free users this button will be locked
        /// </summary>


        public static void ToggleLock_RandomOutfit(GameObject randomOutfitBtn, bool isLocked)
        {
            print("ToggleLock_RandomOutfit: " + isLocked);
            GameObject lockIcon = randomOutfitBtn.transform.GetChild(0).gameObject;
            lockIcon.SetActive(isLocked);

            Button outfitButton = randomOutfitBtn.GetComponent<Button>();
            BFDUIButton bfdBtn = randomOutfitBtn.GetComponent<BFDUIButton>();
            if (isLocked)
            {
                outfitButton.interactable = false;
                bfdBtn.Set_CanAnimate(false);
                bfdBtn.showLockPopupOnClick = true;
            }
            else
            {
                outfitButton.interactable = true;
                bfdBtn.Set_CanAnimate(true);
                bfdBtn.showLockPopupOnClick = false;
            }
        }
        public static void ToggleLock_RandomOutfit_Category(GameObject randomOutfitBtn, bool isLocked)
        {
            GameObject lockIcon = randomOutfitBtn.transform.GetChild(0).gameObject;
            lockIcon.SetActive(isLocked);

            Button outfitButton = randomOutfitBtn.GetComponent<Button>();
            BFDUIButton bfdBtn = randomOutfitBtn.GetComponent<BFDUIButton>();
            if (isLocked)
            {
                outfitButton.interactable = false;

                bfdBtn.Set_CanAnimate(false);
                bfdBtn.Set_CanPlayClickSound(false);
                bfdBtn.showLockPopupOnClick = true;

            }
            else
            {
                outfitButton.interactable = true;

                bfdBtn.Set_CanAnimate(true);
                bfdBtn.Set_CanPlayClickSound(true);
                bfdBtn.showLockPopupOnClick = false;

            }
        }

        /// <summary>
        /// STICKERS <--
        /// These function are used to update the look of locked/unlocked stickers in UI
        /// The state of the sticker can be changed from BFDStickersManager -> freeStickerCount variable
        /// </summary>

        public static void ToggleLock_Stickers(GameObject stickerBtn, bool isLocked)
        {
            GameObject lockIcon = stickerBtn.transform.GetChild(0).gameObject;
            lockIcon.SetActive(isLocked);

            Button outfitButton = stickerBtn.GetComponent<Button>();
            BFDUIButton bfdBtn = stickerBtn.GetComponent<BFDUIButton>();

            if (isLocked)
            {
                outfitButton.interactable = false;
                bfdBtn.showLockPopupOnClick = true;

            }
            else
            {
                outfitButton.interactable = true;
                bfdBtn.showLockPopupOnClick = false;

            }
        }


        /// <summary>
        /// CHANGE BG in Studio<--
        /// For free users this button will be locked
        /// </summary>
        public static void ToggleLock_ChangeBG(GameObject changeBGBtn, bool isLocked)
        {
            GameObject lockIcon = changeBGBtn.transform.GetChild(0).gameObject;
            lockIcon.SetActive(isLocked);

            Button outfitButton = changeBGBtn.GetComponent<Button>();
            BFDUIButton bfdBtn = changeBGBtn.GetComponent<BFDUIButton>();

            if (isLocked)
            {
                outfitButton.interactable = false;
                bfdBtn.Set_CanAnimate(false);
                bfdBtn.showLockPopupOnClick = true;
            }
            else
            {
                outfitButton.interactable = true;
                bfdBtn.Set_CanAnimate(true);
                bfdBtn.showLockPopupOnClick = false;
            }
        }
    }
}
