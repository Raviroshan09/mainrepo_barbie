using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class Character : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer hat;
        [SerializeField] private SpriteRenderer glasses;
        [SerializeField] private SpriteRenderer top;
        [SerializeField] private SpriteRenderer jacket;
        [SerializeField] private SpriteRenderer pants;
        [SerializeField] private SpriteRenderer shoes;


        public Vector2? GetItems_PivotPosition(Constants.CustomizableItemsEnum itemEnum)
        {
            switch (itemEnum)
            {
                case Constants.CustomizableItemsEnum.Hat:
                    return hat.transform.position;
                case Constants.CustomizableItemsEnum.Glasses:
                    return glasses.transform.position;
                case Constants.CustomizableItemsEnum.Top:
                    return top.transform.position;
                case Constants.CustomizableItemsEnum.Jacket:
                    return jacket.transform.position;
                case Constants.CustomizableItemsEnum.Pants:
                    return pants.transform.position;
                case Constants.CustomizableItemsEnum.Shoes:
                    return shoes.transform.position;
                default:
                    return null;
            }
        }
    }
}
