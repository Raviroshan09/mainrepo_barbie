using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [System.Serializable]
    public class ClothLayerData
    {
        public string layerName;
        public BFDConstants.BodyLayerType layerType;
        [Space]

        //Highlight
        public Texture highlightTexture;
        public Color highlightColor;
        public Vector2 highlightTiling;
        public Vector2 highlightOffset;
        [Space]

        //Shadow
        public Texture shadowTexture;
        public Color shadowColor;
        public Vector2 shadowTiling;
        public Vector2 shadowOffset;
        [Space]

        //Base Pattern
        public Texture basePatternTexture;
        public Color basePatternColor;
        public Vector2 basePatternTiling;
        public Vector2 basePatternOffset;
        [Space]

        //Base shape
        public Texture baseShapeTexture;
        public Color baseShapeColor;
        public Vector2 baseShapeTiling;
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
