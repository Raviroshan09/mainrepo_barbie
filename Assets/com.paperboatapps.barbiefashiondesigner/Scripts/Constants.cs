using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class Constants
    {
        #region Player Prefs
        public const string prefPrefix = "BarbieFashionDesinger_";//Prefix for all the player prefs, to avoid conflicts with other games

        public const string SELECTED_CHARACTER = "SelectedCharacter";//Key to store the selected character (Barbie)

        #endregion

        public enum CustomizableItemsEnum
        {
            Hat,
            Glasses,
            Top,
            Jacket,
            Pants,
            Shoes
        }


    }
}
