using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public abstract class WearableBaseSO : ScriptableObject
    {
        public int id;
        public Sprite thumbnail;
        public Constants.ThemesEnum theme;
        public bool isLocked;
    }
}
