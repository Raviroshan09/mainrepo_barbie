using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class Character : MonoBehaviour
    {
        public static Character Instance { get; private set; }

        [SerializedDictionary("Enum", "Item")]
        public SerializedDictionary<Constants.CustomizableItemsEnum, GameObject> customizableItems;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }


        public Vector2? GetItems_PivotPosition(Constants.CustomizableItemsEnum itemEnum)
        {
            return customizableItems[itemEnum].transform.position;
            // switch (itemEnum)
            // {
            //     case Constants.CustomizableItemsEnum.Hat:
            //         return hat.transform.position;
            //     case Constants.CustomizableItemsEnum.Glasses:
            //         return glasses.transform.position;
            //     case Constants.CustomizableItemsEnum.Top:
            //         return top.transform.position;
            //     case Constants.CustomizableItemsEnum.Jacket:
            //         return jacket.transform.position;
            //     case Constants.CustomizableItemsEnum.Pants:
            //         return pants.transform.position;
            //     case Constants.CustomizableItemsEnum.Shoes:
            //         return shoes.transform.position;
            //     default:
            //         return null;
            // }
        }
    }
}
