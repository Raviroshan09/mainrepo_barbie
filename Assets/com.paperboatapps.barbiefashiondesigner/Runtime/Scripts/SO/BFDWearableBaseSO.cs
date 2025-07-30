using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [System.Serializable]
    public class ClothLayerData
    {
        public string layerName;
        public int sortingOffset;
        [Space]

        //Highlight
        public Texture highlightTexture;
        public Color highlightColor;
        public Vector2 highlightOffset;
        [Space]

        //Shadow
        public Texture shadowTexture;
        public Color shadowColor;
        public Vector2 shadowOffset;
        [Space]

        //Base shape
        public Texture baseShapeTexture;
        public Color baseShapeColor;
        public Vector2 baseShapeOffset;
    }

    public abstract class BFDWearableBaseSO : ScriptableObject
    {
        public int id;
        public Sprite thumbnail;
        public BFDConstants.ThemesEnum theme;
        public bool isLocked;
    }
}
