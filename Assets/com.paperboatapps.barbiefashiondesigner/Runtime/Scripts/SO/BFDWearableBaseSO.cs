using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [System.Serializable]
    public class ClothLayerData
    {
        public string layerName;
        public BFDConstants.BodyLayerType layerType;
        public bool isPrimaryLayer = true;
        public bool isSecondaryLayer = false;
        public bool isMask = false;
        [Space]

        //Highlight
        public Texture highlightTexture;
        public Color highlightColor;
        //public Vector2 highlightOffset;
        [Space]

        //Shadow
        public Texture shadowTexture;
        public Color shadowColor;
        //public Vector2 shadowOffset;
        [Space]

        //Base Pattern
        public Texture basePatternTexture;
        public Color basePatternColor;
        //public Vector2 basePatternOffset;
        [Space]

        //Base shape
        public Texture baseShapeTexture;
        public Color baseShapeColor;
        //public Vector2 baseShapeOffset;
    }



    public abstract class BFDWearableBaseSO : ScriptableObject
    {
        public int id;
        public Sprite thumbnail;
        public BFDConstants.ThemesEnum theme;
        public bool isLocked;


        //For Tops, Bottoms and jacket only
        [HideInInspector] public bool createMissingEntries = false; // toggle in inspector

    }
}
