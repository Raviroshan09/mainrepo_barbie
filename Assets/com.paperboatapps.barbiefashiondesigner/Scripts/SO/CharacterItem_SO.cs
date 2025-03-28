using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public abstract class CharacterItem_SO : ScriptableObject
    {
        public int id;
        public Sprite thumbnail;
        public Constants.ThemesEnum theme;
        public bool isLocked;


    }

}
