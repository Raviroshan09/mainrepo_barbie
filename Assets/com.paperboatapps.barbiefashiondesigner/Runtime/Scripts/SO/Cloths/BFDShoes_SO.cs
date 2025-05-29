using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "Shoes", menuName = "Barbie Fashion Desinger/Clothing/Shoes")]
    public class BFDShoes_SO : BFDWearableBaseSO
    {
        [SerializeField] private Sprite leftShoeSprite;
        [SerializeField] private Sprite rightShoeSprite;

        public Sprite Get_LeftShoeSprite()
        {
            return leftShoeSprite;
        }
        public Sprite Get_RightShoeSprite()
        {
            return rightShoeSprite;
        }
    }
}
