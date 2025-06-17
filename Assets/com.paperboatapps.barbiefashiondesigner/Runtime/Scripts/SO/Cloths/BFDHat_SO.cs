using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "Hat", menuName = "Barbie Fashion Desinger/Clothing/Hat")]
    public class BFDHat_SO : BFDWearableBaseSO
    {
        [SerializeField] private Sprite hatSprite;
        [SerializeField] private Sprite hatSprite_back;


        public Sprite Get_HatSprite()
        {
            return hatSprite;
        }
        public Sprite Get_HatSprite_Back()
        {
            return hatSprite_back;
        }
    }
}
