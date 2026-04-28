using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;
using pblib;


namespace BarbieFashionDesigner
{
    public class BFDConstants
    {
        [System.Obsolete("FW-2: Use IBFDGameState.IsTestingMode via injection.")]
        public static bool isTestingMode = false;
        [System.Obsolete("FW-2: Use IBFDGameState.IsFreeUser via injection.")]
        public static bool isFreeUser = false;

        #region Variables

        public const string prefPrefix = "BarbieFashionDesigner_";//Prefix for all the player prefs, to avoid conflicts with other games
        public static string ScrapbookFolder = "BarbieFashionDesigner_Scrapbook";//Prefix for all the scrapbook images, to avoid conflicts with other games
        internal static readonly string BaseAppName = "BarbieFashionDesigner";

        [System.Obsolete("FW-2: Use IBFDGameState.CurrentEthnicity via injection.")]
        public static Ethnicity CURRENT_ETHNICITY;
        [System.Obsolete("FW-2: Use IBFDGameState.CurrentBodyType via injection.")]
        public static BodyType CURRENT_BODY_TYPE;

        private static ThemesEnum currentTheme = ThemesEnum.Default; // Default theme
        private static CustomLocale currentLocale = CustomLocale.English; // Default locale
        private static string currentLocaleCode = "en";


        public const string gameName = "BarbieFashionDesigner";

        /// <summary>
        /// Scene names constants
        /// </summary>
        public const string Scene_Home = "Home";
        public const string Scene_Splash = "BarbieFashionDesigner";
        public const string Scene_Ethnicity = "Ethnicity";
        public const string Scene_BodyType = "BodyType";
        public const string Scene_GamePlayMain = "GamePlayMain";
        public const string Scene_Studio = "Studio";
        public const string Scene_ScrapBook = "ScrapBook";

        #endregion

        #region Enums

        public enum Ethnicity
        {
            American,
            African,
            Indian,
            Asian
        }

        public enum BodyType
        {
            Curvy,
            Original,
            Tall,
            Petite
        }

        public enum CustomizableItemsEnum
        {
            Hat,
            Glasses,
            Top,
            Jacket,
            Bottom,
            Shoes
        }


        public enum SortingOrderEnum
        {
            None,
            Char_BackHair,
            Char_Legs,
            Char_Arm,
            Char_Torso,
            Dress_Shoes,
            Dress_Legs,
            Top_Arm,
            Jacket_Arm,
            Top_Torso,
            Jacket_Torso,
            Char_Face,
            Char_FrontHair,
            Glasses,
            Hat,
            Char_ForeArm,
            Top_ForeArm,
            Jacket_ForeArm,
            Palm,
            Hat_BG
        }
        public enum ThemesEnum
        {
            Default,
            Halloween,
            Christmas,
            Easter,
            Candy,
            Summer,
            USIndependance,
            BackToSchool
        }
        public enum CustomLocale
        {
            English,
            Chinese,
            German,
            French,
            Japanese,
            Spanish,
            Portuguese,
            Arabic
        }


        public enum BodyLayerType
        {
            None,
            arm_r,
            forearm_r,
            arm_l,
            forearm_l,
            torso,
            pants,
            frock
        }


        public enum SingleClickPref
        {
            Hat_SingleClick,
            Glasses_SingleClick,
            Top_SingleClick,
            Jacket_SingleClick,
            Bottom_SingleClick,
            Shoes_SingleClick
        }

        public enum ItemType
        {
            Free,
            Paid
        }

        #endregion

        [System.Obsolete("FW-2: Use IBFDGameState.SetCurrentLanguage() via injection.")]
        public static void SetCurrentLanguage(string languageCode)
        {
            currentLocaleCode = languageCode;
            switch (languageCode)
            {
                case "en":
                    currentLocale = CustomLocale.English;
                    break;
                case "de":
                    currentLocale = CustomLocale.German;
                    break;
                case "zh-Hans":
                    currentLocale = CustomLocale.Chinese;
                    break;
                case "ja":
                    currentLocale = CustomLocale.Japanese;
                    break;
                case "fr":
                    currentLocale = CustomLocale.French;
                    break;
                case "es":
                    currentLocale = CustomLocale.Spanish;
                    break;
                case "pt-BR":
                    currentLocale = CustomLocale.Portuguese;
                    break;
                case "ar":
                    currentLocale = CustomLocale.Arabic;
                    break;
                default:
                    currentLocale = CustomLocale.English;
                    break;
            }
        }
        [System.Obsolete("FW-2: Use IBFDGameState.CurrentLocale via injection.")]
        public static CustomLocale GetCurrentLanguage()
        {
            return currentLocale;
        }
        [System.Obsolete("FW-2: Use IBFDGameState.CurrentLocaleCode via injection.")]
        public static string GetCurrentLanguageCode()
        {
            return currentLocaleCode;
        }

        [System.Obsolete("FW-2: Use IBFDGameState.SetCurrentTheme() via injection.")]
        public static void SetCurrentTheme(string theme)
        {
            if (theme == "default")
                currentTheme = ThemesEnum.Default;
            else if (theme == "summer")
                currentTheme = ThemesEnum.Summer;
            else if (theme == "easter")
                currentTheme = ThemesEnum.Easter;
            else if (theme == "halloween")
                currentTheme = ThemesEnum.Halloween;
            else if (theme == "christmas")
                currentTheme = ThemesEnum.Christmas;
            else if (theme == "candy")
                currentTheme = ThemesEnum.Candy;
            else if (theme == "usindependence")
                currentTheme = ThemesEnum.USIndependance;
            else if (theme == "backtoschool")
                currentTheme = ThemesEnum.BackToSchool;
        }
        [System.Obsolete("FW-2: Use IBFDGameState.CurrentTheme via injection.")]
        public static ThemesEnum GetCurrentTheme()
        {
            return currentTheme;
        }

        // public static bool CanShowPaidContent()
        // {
        //     if (isFreeUser)
        //     {
        //         ShowLockPopup();
        //         return false;
        //     }
        //     else
        //         return true;
        // }
        public static void ShowLockPopup()
        {
            Debug.Log("Showing lock popup...");
            GameInfoPopup.GameInfoPopupConfig config = new GameInfoPopup.GameInfoPopupConfig();
            config.gameNameAnalytics = gameName;
            GameInfoPopup.Create(gameName.ToLower(), config, () => { });
        }

    }
}
