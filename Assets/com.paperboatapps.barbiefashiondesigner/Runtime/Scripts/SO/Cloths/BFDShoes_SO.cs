using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "Shoes", menuName = "Barbie Fashion Desinger/Clothing/Shoes")]
    public class BFDShoes_SO : BFDWearableBaseSO
    {
        [SerializeField] private Sprite shoeSprite_l;

        public Sprite Get_LeftShoeSprite()
        {
            return shoeSprite_l;
        }

    }
}
