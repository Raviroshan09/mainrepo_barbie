using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDConstants
    {
        #region Variables

        public const string prefPrefix = "BarbieFashionDesinger_";//Prefix for all the player prefs, to avoid conflicts with other games

        public static int CURRENT_CHARACTER = 0;//Key to store the selected character (Barbie)

        public static string ScrapbookFolder = "BarbieFashionDesigner_Scrapbook";//Prefix for all the scrapbook images, to avoid conflicts with other games

        internal static readonly string BaseAppName = "BarbieFashionDesigner";

        //Scene names...
        public const string Scene_CharacterSelection = "Home";
        public const string Scene_GamePlayMain = "GamePlayMain";
        public const string Scene_Studio = "Studio";
        public const string Scene_ScrapBook = "ScrapBook";
        public const string Scene_Home = "Menu";


        #endregion

        #region Enums

        public enum Ethnicity
        {
            AfricanAmerican,
            European,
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

        #endregion

    }

}
