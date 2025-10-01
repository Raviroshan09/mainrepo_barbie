using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BarbieFashionDesigner
{
    public class BFDStickers : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [HideInInspector] public BFDStickersHandle stickerHandle;


        RectTransform mRect;

        public float ogDis = 0;
        public float minDis, maxDis;
        public float lastDis = 0;


        void Start()
        {
            mRect = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            //stickerHandle.OnEditingStart_Already(rectTransform, eventData);//Sticker already exists
            mRect.SetAsLastSibling();
            BFDStickersManager.Instance.PointerDown(mRect, eventData);//Sticker doesn't exist
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            BFDStickersManager.Instance.PointerUp(mRect, eventData);
            CheckIfIsInFrame();
        }
        public void CheckIfIsInFrame()
        {
            if (IsInFrame())
            {
                if (BFDStickersManager.Instance.GetStickersHandle().sticker == this)
                {
                    BFDStickersManager.Instance.GetStickersHandle().AlterHandleMasking(true);
                    BFDStickersManager.Instance.GetStickersHandle().HandleDisable_AfterCooldown();
                }
            }
            else
            {
                DestorySticker();
            }
        }

        public bool IsInFrame()
        {
            RectTransform polaroidRect = BFDStickersManager.Instance.GetPictureContainer();
            if (BFDStickersManager.Instance.IsCenterPointInside(mRect, polaroidRect))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        void DestorySticker()
        {
            BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.stickerDelete);

            GameObject smoke = Instantiate(BFDStickersManager.Instance.smokePuff, transform.position, Quaternion.identity, BFDStickersManager.Instance.smokePuff.transform.parent);
            smoke.SetActive(true);
            Destroy(smoke, 2f);

            if (BFDStickersManager.Instance.GetStickersHandle().sticker == this)
            {
                BFDStickersManager.Instance.GetStickersHandle().DisableEditingInstant();
            }
            Destroy(gameObject);
        }
    }
}
