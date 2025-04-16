using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public abstract class BFDWearableBaseSO : ScriptableObject
    {
        public int id;
        public Sprite thumbnail;
        public BFDConstants.ThemesEnum theme;
        public bool isLocked;
    }
}
