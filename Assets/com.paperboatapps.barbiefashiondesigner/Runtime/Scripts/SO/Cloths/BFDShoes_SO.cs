using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Shoes", menuName = "Barbie Fashion Designer/Clothing/Shoes")]
    public class BFDShoes_SO : BFDWearableBaseSO
    {

        [SerializeField] private Sprite shoeSprite;
        [SerializeField] private bool showLegs = true;//In some shoes we can hide the foot
        [SerializeField] private float yOffset = 0;//For some some we have to bring down the character a little


        public Sprite Get_ShoeSprite()
        {
            return shoeSprite;
        }
        public bool CanShowLegs()
        {
            return showLegs;
        }
        public float Get_YOffset()
        {
            return yOffset;
        }

    }
}
