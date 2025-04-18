using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BarbieFashionDesinger
{
    public class BFDStickersManager : MonoBehaviour
    {
        public static BFDStickersManager Instance;

        [SerializeField] private Sprite[] stickers;
        [SerializeField] private BFDStickersHandle stickerHandle;

        [Header("Bottom Panel")]
        [SerializeField] private GameObject sticker_BottomPanel;
        [SerializeField] private Transform StickerHolder_BottomPanel;


        [Header("Sticker UI")]
        [SerializeField] private GameObject sticker_Polaroid;
        [SerializeField] private Transform StickerHolder_Polaroid;


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        void Start()
        {
            SetupStickers_BottomPanel();
        }

        void SetupStickers_BottomPanel()
        {
            //Remove all children of Content
            foreach (Transform child in StickerHolder_BottomPanel)
            {
                Destroy(child.gameObject);
            }

            //Instantiate all stickers
            for (int i = 0; i < stickers.Length; i++)
            {
                GameObject sticker = Instantiate(sticker_BottomPanel, StickerHolder_BottomPanel);
                sticker.GetComponent<Image>().sprite = stickers[i];
                sticker.SetActive(true);

                int num = i;
                sticker.GetComponent<Button>().onClick.AddListener(() => AddSticker_OnPolaroid(stickers[num]));
            }
        }

        public void AddSticker_OnPolaroid(Sprite sprite)
        {
            GameObject sticker = Instantiate(sticker_Polaroid, StickerHolder_Polaroid);
            sticker.GetComponent<Image>().sprite = sprite;

            sticker.GetComponent<BFDStickers>().stickerHandle = stickerHandle;

            RectTransform rectTransform = sticker.GetComponent<RectTransform>();
            rectTransform.localPosition = Vector2.zero;
            rectTransform.localRotation = Quaternion.identity;
            rectTransform.localScale = Vector3.one;

            sticker.SetActive(true);
            stickerHandle.OnEditingStart(sticker.GetComponent<RectTransform>());
        }

        public void DisableStickerHandle()
        {
            print(" DisableStickerHandle");
            stickerHandle.DisableEditing();
        }

        public void PictureClickSetup()
        {
            stickerHandle.DisableEditingInstant();
        }
    }
}
