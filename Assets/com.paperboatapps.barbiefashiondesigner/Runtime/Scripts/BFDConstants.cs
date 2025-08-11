using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDConstants
    {
        #region Variables

        public const string prefPrefix = "BarbieFashionDesinger_";//Prefix for all the player prefs, to avoid conflicts with other games
        public static string ScrapbookFolder = "BarbieFashionDesigner_Scrapbook";//Prefix for all the scrapbook images, to avoid conflicts with other games
        internal static readonly string BaseAppName = "BarbieFashionDesigner";

        public static Ethnicity CURRENT_ETHNICITY;
        public static BodyType CURRENT_BODY_TYPE;


        public static CustomLocale currentLocale = CustomLocale.English; // Default locale
        public static ThemesEnum currentTheme = ThemesEnum.Default; // Default theme

        public static string gameName = "BarbieFashionDesigner";

        /// <summary>
        /// Scene names constants
        /// </summary>
        public const string Scene_Home = "Home";
        public const string Scene_Ethnicity = "BarbieFashionDesigner";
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
            Pants,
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
            Spanish
        }


        // public enum BodyParts
        // {
        //     None,
        //     arm_r,
        //     forearm_r,
        //     arm_l,
        //     forearm_l,
        //     torso,
        //     bottom
        // }

        #endregion

    }

}
