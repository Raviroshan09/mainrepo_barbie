using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDCharacter : MonoBehaviour
    {
        public static BFDCharacter Instance { get; private set; }

        [SerializedDictionary("Enum", "Item Pivot")]
        public SerializedDictionary<BFDConstants.CustomizableItemsEnum, GameObject> customizableItems;

        [Header("Hats")]
        [SerializeField] private SpriteRenderer hat_sr;
        [SerializeField] private SpriteRenderer hat_sr_back;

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


        public void ChangeCloths(BFDConstants.CustomizableItemsEnum itemEnum, ScriptableObject itemSO)
        {
            switch (itemEnum)
            {
                case BFDConstants.CustomizableItemsEnum.Hat:
                    WearHat(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Glasses:
                    // Handle face change logic
                    break;
                case BFDConstants.CustomizableItemsEnum.Top:
                    // Handle body change logic
                    break;
                case BFDConstants.CustomizableItemsEnum.Jacket:
                    // Handle clothes change logic
                    break;
                case BFDConstants.CustomizableItemsEnum.Pants:
                    // Handle shoes change logic
                    break;
                case BFDConstants.CustomizableItemsEnum.Shoes:
                    // Handle accessories change logic
                    break;
                default:
                    Debug.LogWarning("Unsupported item enum: " + itemEnum);
                    break;
            }
        }

        void WearHat(ScriptableObject itemSO)
        {
            BFDHat_SO hatSO = itemSO as BFDHat_SO;

            Sprite hatSprite = hatSO.Get_HatSprite();
            Sprite hatSpriteBack = hatSO.Get_HatSprite_Back();

            if (hatSprite != null)
            {
                hat_sr.sprite = hatSprite;
                hat_sr.enabled = true;
            }
            else
            {
                hat_sr.enabled = false;
            }

            if (hatSpriteBack != null)
            {
                hat_sr_back.sprite = hatSpriteBack;
                hat_sr_back.enabled = true;
            }
            else
            {
                hat_sr_back.enabled = false;
            }

        }
    }
}
