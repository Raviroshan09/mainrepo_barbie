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

        [Header("Glasses")]
        [SerializeField] private SpriteRenderer glasses_sr;

        [Header("Shoes")]
        [SerializeField] private SpriteRenderer shoes_sr_left;
        [SerializeField] private SpriteRenderer shoes_sr_right;

        [Header("Top, Bottom and Jacket (PSB)")]
        [SerializeField] private Transform rootBone_Char;

        [Space]
        [SerializeField] private Transform topsHolder;
        [SerializeField] private Transform bottomsHolder;
        [SerializeField] private Transform jacketsHolder; // Not used in this code, but can be added later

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

        void Start()
        {
            RemoveHat();
        }

        public Vector2 GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum itemEnum)
        {
            return customizableItems[itemEnum].transform.position;
        }


        public void WearCloths(BFDConstants.CustomizableItemsEnum itemEnum, ScriptableObject itemSO)
        {
            switch (itemEnum)
            {
                case BFDConstants.CustomizableItemsEnum.Hat:
                    WearHat(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Glasses:
                    WearGlasses(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Top:
                    WearTop(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Jacket:
                    WearJacket(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Pants:
                    WearBottom(itemSO);
                    break;
                case BFDConstants.CustomizableItemsEnum.Shoes:
                    WearShoes(itemSO);
                    break;
                default:
                    Debug.LogWarning("Unsupported item enum: " + itemEnum);
                    break;
            }
        }

        public void RemoveCloths(BFDConstants.CustomizableItemsEnum itemEnum)
        {
            switch (itemEnum)
            {
                case BFDConstants.CustomizableItemsEnum.Hat:
                    RemoveHat();
                    break;
                case BFDConstants.CustomizableItemsEnum.Glasses:
                    RemoveGlasses();
                    break;
                case BFDConstants.CustomizableItemsEnum.Top:
                    RemoveTop();
                    break;
                case BFDConstants.CustomizableItemsEnum.Jacket:
                    RemoveJacket();
                    break;
                case BFDConstants.CustomizableItemsEnum.Pants:
                    RemoveBottom();
                    break;
                case BFDConstants.CustomizableItemsEnum.Shoes:
                    RemoveShoes();
                    break;
                default:
                    Debug.LogWarning("Unsupported item enum: " + itemEnum);
                    break;
            }
        }


        #region Hat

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

        void RemoveHat()
        {
            hat_sr.sprite = null;
            hat_sr.enabled = false;
            hat_sr_back.sprite = null;
            hat_sr_back.enabled = false;
        }

        #endregion

        #region Glasses

        public void WearGlasses(ScriptableObject itemSO)
        {
            BFDGlasses_SO glassesSO = itemSO as BFDGlasses_SO;

            Sprite glassesSprite = glassesSO.Get_GlassesSprite();

            if (glassesSprite != null)
            {
                glasses_sr.sprite = glassesSprite;
                glasses_sr.enabled = true;
            }
            else
            {
                glasses_sr.enabled = false;
            }
        }

        public void RemoveGlasses()
        {
            glasses_sr.sprite = null;
            glasses_sr.enabled = false;
        }

        #endregion

        #region Shoes

        public void WearShoes(ScriptableObject itemSO)
        {
            BFDShoes_SO shoesSO = itemSO as BFDShoes_SO;

            Sprite leftShoeSprite = shoesSO.Get_LeftShoeSprite();
            Sprite rightShoeSprite = shoesSO.Get_RightShoeSprite();

            if (leftShoeSprite != null)
            {
                shoes_sr_left.sprite = leftShoeSprite;
                shoes_sr_left.enabled = true;
            }
            else
            {
                shoes_sr_left.enabled = false;
            }

            if (rightShoeSprite != null)
            {
                shoes_sr_right.sprite = rightShoeSprite;
                shoes_sr_right.enabled = true;
            }
            else
            {
                shoes_sr_right.enabled = false;
            }
        }

        public void RemoveShoes()
        {
            shoes_sr_left.sprite = null;
            shoes_sr_left.enabled = false;
            shoes_sr_right.sprite = null;
            shoes_sr_right.enabled = false;
        }

        #endregion

        #region Tops

        public void WearTop(ScriptableObject itemSO)
        {
            BFDTop_SO topSO = itemSO as BFDTop_SO;

            GameObject topPrefab = topSO.Get_TopPrefab();

            if (topPrefab != null)
            {
                RemoveTop();

                GameObject topInstance = Instantiate(topPrefab, topsHolder);

                topInstance.transform.localPosition = Vector3.zero;
                topInstance.transform.localRotation = Quaternion.identity;
                topInstance.transform.localScale = Vector3.one;

                topInstance.GetComponent<BFDCloth>().SetCloth(rootBone_Char);
            }
            else
            {
                Debug.LogWarning("Top prefab is null");
            }
        }

        public void RemoveTop()
        {
            foreach (Transform child in topsHolder)
            {
                Destroy(child.gameObject);
            }
        }

        #endregion

        #region Bottoms

        public void WearBottom(ScriptableObject itemSO)
        {
            BFDBottom_SO bottomSO = itemSO as BFDBottom_SO;

            GameObject bottomPrefab = bottomSO.Get_BottomPrefab();

            if (bottomPrefab != null)
            {
                RemoveBottom();

                GameObject bottomInstance = Instantiate(bottomPrefab, bottomsHolder);

                bottomInstance.transform.localPosition = Vector3.zero;
                bottomInstance.transform.localRotation = Quaternion.identity;
                bottomInstance.transform.localScale = Vector3.one;

                bottomInstance.GetComponent<BFDCloth>().SetCloth(rootBone_Char);
            }
            else
            {
                Debug.LogWarning("Bottom prefab is null");
            }

        }

        public void RemoveBottom()
        {
            foreach (Transform child in bottomsHolder)
            {
                Destroy(child.gameObject);
            }
        }

        #endregion

        #region Jackets

        public void WearJacket(ScriptableObject itemSO)
        {
            BFDJacket_SO jacketSO = itemSO as BFDJacket_SO;

            GameObject jacketPrefab = jacketSO.Get_JacketPrefab();

            if (jacketPrefab != null)
            {
                RemoveJacket();

                GameObject jacketInstance = Instantiate(jacketPrefab, jacketsHolder);

                jacketInstance.transform.localPosition = Vector3.zero;
                jacketInstance.transform.localRotation = Quaternion.identity;
                jacketInstance.transform.localScale = Vector3.one;

                jacketInstance.GetComponent<BFDCloth>().SetCloth(rootBone_Char);
            }
            else
            {
                Debug.LogWarning("Jacket prefab is null");
            }
        }

        public void RemoveJacket()
        {
            foreach (Transform child in jacketsHolder)
            {
                Destroy(child.gameObject);
            }
        }

        #endregion
    }
}
