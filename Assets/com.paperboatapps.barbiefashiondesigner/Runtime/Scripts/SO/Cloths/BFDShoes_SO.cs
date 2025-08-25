using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Shoes", menuName = "Barbie Fashion Desinger/Clothing/Shoes")]
    public class BFDShoes_SO : BFDWearableBaseSO
    {
        [SerializeField] private Sprite shoeSprite;
        public bool showLegs = true;

        public Sprite Get_ShoeSprite()
        {
            return shoeSprite;
        }

    }
}
