using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BarbieFashionDesigner
{
    public class BFDStickersManager : MonoBehaviour
    {
        public static BFDStickersManager Instance;

        [SerializeField] private Sprite[] stickers;
        private int freeStickerCount = 2; //<<-- Change this value to set how many stickers are free

        [SerializeField] private BFDStickersHandle stickerHandle;
        RectTransform stickerRectTransform;
        public Vector2 randomStickerPositionArea = Vector2.zero;

        [Header("Bottom Panel")]
        [SerializeField] private GameObject sticker_BottomPanel;
        [SerializeField] private Transform StickerHolder_BottomPanel;

        [Header("Frame")]
        [SerializeField] private RectTransform pictureContainer;
        [SerializeField] private GameObject polaroidFrame;



        [Header("Sticker UI")]
        [SerializeField] private GameObject sticker_Polaroid;
        [SerializeField] private Transform StickerHolder_Polaroid;

        public GameObject smokePuff;



        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        void Start()
        {
            freeStickerCount = BFDGameConfig.Instance.Gameplay.stickers.freeCount;
            stickerRectTransform = stickerHandle.GetComponent<RectTransform>();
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

                bool isStickerLocked = i >= freeStickerCount;
                if (!BFDConstants.isFreeUser) isStickerLocked = false;
                BFDItemLockManager.ToggleLock_Stickers(sticker, isStickerLocked);

                int num = i;
                sticker.GetComponent<Button>().onClick.AddListener(() => AddSticker_OnPolaroid(stickers[num]));
            }
        }
        public void AddSticker_OnPolaroid(Sprite sprite)
        {
            BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.stickerClick);

            BFDGameEvents.RaiseEncouragementVO();

            if (MovementEnum != null) StopCoroutine(MovementEnum);

            GameObject sticker = Instantiate(sticker_Polaroid, StickerHolder_Polaroid);
            sticker.GetComponent<Image>().sprite = sprite;

            sticker.GetComponent<BFDStickers>().stickerHandle = stickerHandle;

            RectTransform rectTransform = sticker.GetComponent<RectTransform>();
            rectTransform.localPosition = new Vector2(Random.Range(-randomStickerPositionArea.x, randomStickerPositionArea.x), Random.Range(-randomStickerPositionArea.y, randomStickerPositionArea.y));
            rectTransform.localRotation = Quaternion.identity;
            rectTransform.localScale = Vector3.one * stickerHandle.GetMinScale();

            sticker.SetActive(true);
            //stickerHandle.OnEditingStart(sticker.GetComponent<RectTransform>());//Adding sticker for the first time

            stickerHandle.SetStickerHandle(sticker.GetComponent<RectTransform>());
            stickerHandle.HandleDisable_AfterCooldown();
        }

        public void DisableStickerHandle()
        {
            print(">> DisableStickerHandle");
            if (MovementEnum != null) StopCoroutine(MovementEnum);
            MovementEnum = null;
            stickerHandle.DisableEditing();

            BFDStickers[] stickers = StickerHolder_Polaroid.GetComponentsInChildren<BFDStickers>();
            foreach (BFDStickers sticker in stickers)
            {
                sticker.GetComponent<BFDStickers>().CheckIfIsInFrame();
            }
        }

        public void PictureClickSetup()
        {
            stickerHandle.DisableEditingInstant();
            //polaroidFrame.SetActive(false);
        }

        public RectTransform GetPictureContainer()
        {
            return pictureContainer;
        }

        #region stickers

        Vector2 offset = Vector2.zero;

        public void PointerDown(RectTransform _rect, PointerEventData _event)
        {
            stickerHandle.Cancle_HandleDisable();
            stickerHandle.SetStickerHandle(_rect);

            if (MovementEnum != null) StopCoroutine(MovementEnum);

            Vector2 pos = Input.touches[_event.pointerId].position;
            offset = (Vector2)_rect.position - pos;

            MovementEnum = MoveEnum(_rect, _event.pointerId);
            StartCoroutine(MovementEnum);

        }

        public void PointerUp(RectTransform _rect, PointerEventData _event)
        {
            if (stickerHandle.sticker == _rect.GetComponent<BFDStickers>())
            {
                if (MovementEnum != null) StopCoroutine(MovementEnum);
                MovementEnum = null;

                stickerHandle.HandleDisable_AfterCooldown();
            }
        }

        IEnumerator MovementEnum;
        IEnumerator MoveEnum(RectTransform _rect, int _fingerId)
        {
            while (true)
            {
                foreach (Touch touch in Input.touches)
                {
                    if (touch.fingerId == _fingerId)
                    {
                        Vector2 pos = touch.position + offset;
                        _rect.position = pos;

                        stickerRectTransform.position = pos;
                        //print("Moving");
                    }
                }
                yield return null;
            }
        }
        #endregion

        public BFDStickersHandle GetStickersHandle()
        {
            return stickerHandle;
        }
        public bool IsCenterPointInside(RectTransform uiRect, RectTransform containerRect)
        {
            // Get the center point of element A in world space
            Vector3 centerOfA = uiRect.position;

            // Check if this point is inside element B using RectTransformUtility
            Vector2 localPoint;
            bool isInside = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                containerRect,                         // Target rectangle
                RectTransformUtility.WorldToScreenPoint(Camera.main, centerOfA),  // Screen point
                Camera.main,                      // Camera
                out localPoint                    // Local point inside elementB's space
            );

            if (isInside)
            {
                // Check if the local point is within elementB's bounds
                Vector2 halfSize = containerRect.rect.size * 0.5f;
                return (localPoint.x >= -halfSize.x && localPoint.x <= halfSize.x &&
                        localPoint.y >= -halfSize.y && localPoint.y <= halfSize.y);
            }

            return false;
        }
    }
}
