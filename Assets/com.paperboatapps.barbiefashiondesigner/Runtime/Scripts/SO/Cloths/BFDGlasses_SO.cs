using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Glasses", menuName = "Barbie Fashion Desinger/Clothing/Glasses")]
    public class BFDGlasses_SO : BFDWearableBaseSO
    {
        [SerializeField] private Sprite glassSprite;

        public Sprite Get_GlassesSprite()
        {
            return glassSprite;
        }
    }


}
