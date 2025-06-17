using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "PantsPattern", menuName = "Barbie Fashion Desinger/Patterns/PantsPattern")]
    public class BFDPantsPattern_SO : BFDWearableBaseSO
    {
        [SerializeField] private Texture patternTexture;
        [SerializeField] private Color patternColor = Color.red;


        public Texture Get_PatternTexture()
        {
            return patternTexture;
        }
        public Color Get_PatternColor()
        {
            return patternColor;
        }
    }
}
