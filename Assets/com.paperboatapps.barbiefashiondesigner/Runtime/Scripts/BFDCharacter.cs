using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDCharacter : MonoBehaviour
    {
        public static BFDCharacter Instance { get; private set; }

        [SerializedDictionary("Enum", "Item")]
        public SerializedDictionary<BFDConstants.CustomizableItemsEnum, GameObject> customizableItems;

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

        public Vector2 GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum itemEnum)
        {
            return customizableItems[itemEnum].transform.position;
        }
    }
}
