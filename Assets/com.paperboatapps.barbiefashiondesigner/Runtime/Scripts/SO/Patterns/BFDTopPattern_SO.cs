using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "TopPattern", menuName = "Barbie Fashion Designer/Patterns/TopPattern")]
    public class BFDTopPattern_SO : BFDWearableBaseSO
    {
        [SerializeField] private Texture patternTexture;

        [Space]
        [SerializeField] private Color baseColor;
        [SerializeField] private Color baseShadowColor;

        [Space]
        [SerializeField] private Color patternColor;

        [Space]
        [SerializeField] private Color comboColor;
        [SerializeField] private Color comboShadowColor;



        public Texture Get_PatternTexture()
        {
            return patternTexture;
        }


        public Color GetBaseColor()
        {
            return baseColor;
        }
        public Color GetBaseShadowColor()
        {
            return baseShadowColor;
        }



        public Color GetPatternColor()
        {
            return patternColor;
        }


        public Color GetComboColor()
        {
            return comboColor;
        }
        public Color GetComboShadowColor()
        {
            return comboShadowColor;
        }

        // [ContextMenu("Set Base shadow color opacity to 1")]
        // public void BaseShadowColorOpacity()
        // {
        //     Color clr = baseShadowColor;
        //     clr.a = 1f;
        //     baseShadowColor = clr;
        // }
    }
}
