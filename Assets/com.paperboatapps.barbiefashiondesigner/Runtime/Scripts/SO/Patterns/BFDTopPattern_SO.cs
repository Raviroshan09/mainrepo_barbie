using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "TopPattern", menuName = "Barbie Fashion Designer/Patterns/TopPattern")]
    public class BFDTopPattern_SO : BFDWearableBaseSO
    {
        [SerializeField] private Texture patternTexture;

        [SerializeField] private Color baseColor;
        [SerializeField] private Color patternColor;

        public Texture Get_PatternTexture()
        {
            return patternTexture;
        }
        public Color Get_PatternColor()
        {
            return patternColor;
        }
        public Color Get_BaseColor()
        {
            return baseColor;
        }
    }
}
