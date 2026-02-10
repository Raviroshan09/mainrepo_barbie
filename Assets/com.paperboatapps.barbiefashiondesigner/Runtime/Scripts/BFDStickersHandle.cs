using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using VContainer;

namespace BarbieFashionDesigner
{
    public class BFDStickersHandle : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Inject] private BFDStickersManager _stickersManager;

        private BFDStickersManager StickersManager => _stickersManager != null ? _stickersManager : BFDStickersManager.Instance;

        public BFDStickers sticker;//<<-- Reference to the active sticker
        PointerEventData stickerEventData;

        [Space]
        [SerializeField] private RectTransform[] handlesActual;//Actual thing to detect Pointer up/down
        [SerializeField] private RectTransform[] handlesUI;//Manage scaling of the UI

        [SerializeField] private float minScale = 1f;
        [SerializeField] private float maxScale = 2f;

        [SerializeField] private Image stickerSR;

        [SerializeField] private float handleDeactivate_Cooldown = 3f;

        Vector2 offset = Vector2.zero;
        [SerializeField] private RectTransform mRect;

        void Start()
        {
            mRect = GetComponent<RectTransform>();

            mRect.localScale = new Vector3(minScale, minScale, 1f);
            if (sticker) sticker.transform.localScale = mRect.localScale;

            AlterVisiblity(false);

        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!isVisible) return;
            Cancle_HandleDisable();
            print("OnPointerDown << sticker handle");
            if (RotateEnum != null) StopCoroutine(RotateEnum);
            RotateEnum = RotEnum(eventData.pointerId);
            StartCoroutine(RotateEnum);

            if (ScaleEnum != null) StopCoroutine(ScaleEnum);
            ScaleEnum = SEnum(eventData.pointerId);
            StartCoroutine(ScaleEnum);

            AlterHandleMasking(false);

            //PointerDownFn(eventData);
        }
        void PointerDownFn(PointerEventData eventData)
        {
            return;
            Cancle_HandleDisable();

            stickerEventData = eventData;
            int pointerDownID = eventData.pointerId;
            AlterHandleMasking(false);

            if (IsHandlePressed(eventData))
            {
                if (RotateEnum != null)
                {
                    StopCoroutine(RotateEnum);
                }
                RotateEnum = RotEnum(pointerDownID);
                StartCoroutine(RotateEnum);

                // if (ScaleEnum != null)
                // {
                //     StopCoroutine(ScaleEnum);
                // }
                // ScaleEnum = SEnum(pointerDownID);
                // StartCoroutine(ScaleEnum);
            }
            // else
            // {
            //     if (MovementEnum != null)
            //     {
            //         print("stopping movement");
            //         StopCoroutine(MovementEnum);
            //     }

            //     Vector2 pos = Input.touches[pointerDownID].position;
            //     offset = (Vector2)mRect.position - pos;

            //     MovementEnum = MoveEnum(pointerDownID);
            //     StartCoroutine(MovementEnum);
            // }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!isVisible) return;

            print("OnPointerUp << sticker handle");
            if (RotateEnum != null) StopCoroutine(RotateEnum);
            if (ScaleEnum != null) StopCoroutine(ScaleEnum);


            AlterHandleMasking(true);
            HandleDisable_AfterCooldown();

            return;

            print(">> " + eventData.pointerId + " || " + stickerEventData.pointerId);
            if (eventData.pointerId == stickerEventData.pointerId)
            {
                // if (MovementEnum != null)
                // {
                //     print("stopping movement2");
                //     StopCoroutine(MovementEnum);
                // }
                if (RotateEnum != null)
                {
                    StopCoroutine(RotateEnum);
                }
                if (ScaleEnum != null)
                {
                    StopCoroutine(ScaleEnum);
                }

                if (IsHandleInFrame())
                {
                    AlterHandleMasking(true);
                    HandleDisable_AfterCooldown();
                }
                else
                {
                    DisableEditingInstant();
                    Destroy(sticker.gameObject);
                }
            }
        }

        #region  Movement

        // IEnumerator MovementEnum;
        // IEnumerator MoveEnum(int pointerDownID)
        // {
        //     while (isEditing)
        //     {
        //         print("Movement Enum" + stickerEventData.pointerId);

        //         foreach (Touch touch in Input.touches)
        //         {
        //             if (touch.fingerId == stickerEventData.pointerId)
        //             {
        //                 Vector2 pos = touch.position + offset;
        //                 mRect.position = pos;
        //                 print("Moving");
        //             }
        //         }

        //         yield return null;
        //     }
        // }
        #endregion

        #region Rotation

        IEnumerator RotateEnum;
        IEnumerator RotEnum(int pointerDownID)
        {
            Vector3 centerPosition = transform.position;

            float ogRot = transform.eulerAngles.z;

            float zRotation = GetMouseTouchAngle(centerPosition, pointerDownID);
            float offset = ogRot - zRotation;

            while (true)
            {
                zRotation = GetMouseTouchAngle(centerPosition, pointerDownID);
                transform.eulerAngles = new Vector3(0, 0, zRotation + offset);
                sticker.transform.eulerAngles = transform.eulerAngles;//<<-- Apply to sticker
                yield return null;
            }
        }

        #endregion

        #region Scale

        float currentDis;
        float touchOffset;
        float scaleOffset = 0;

        IEnumerator ScaleEnum;
        IEnumerator SEnum(int pointerDownID)
        {
            Touch? touch = GetTouch(pointerDownID).Value;
            if (!touch.HasValue) yield break;

            if (sticker.ogDis == 0)
            {
                sticker.ogDis = Vector2.Distance(touch.Value.position, mRect.position);
                sticker.minDis = sticker.ogDis * minScale;
                sticker.maxDis = sticker.ogDis * maxScale;
            }

            if (sticker.lastDis != 0)
            {
                Vector2 touchPos = touch.Value.position;
                touchOffset = sticker.lastDis - Vector2.Distance(touchPos, mRect.position);
            }

            while (true)
            {
                touch = GetTouch(pointerDownID).Value;

                Vector2 touchPos = touch.Value.position;
                currentDis = Vector2.Distance(touchPos, mRect.position);
                currentDis += touchOffset;
                currentDis = Mathf.Clamp(currentDis, sticker.minDis, sticker.maxDis);

                float diff = currentDis / sticker.ogDis;
                diff = Mathf.Clamp(diff, minScale, maxScale);
                mRect.localScale = new Vector3(diff, diff, 1f);
                sticker.transform.localScale = mRect.localScale;//<<-- Apply to sticker

                SetHandleScale();

                sticker.lastDis = currentDis;

                yield return null;
            }
        }
        void SetHandleScale()
        {
            float handleScale = Remap(transform.localScale.x, minScale, maxScale, 1, 0.5f);
            for (int i = 0; i < handlesUI.Length; i++)
            {
                handlesUI[i].localScale = Vector2.one * handleScale;
            }

        }

        float Remap(float value, float inputMin, float inputMax, float outputMin, float outputMax)
        {
            return outputMin + (value - inputMin) * (outputMax - outputMin) / (inputMax - inputMin);
        }


        #endregion

        #region Editing

        bool isEditing = false;
        public void OnEditingStart(RectTransform rect)
        {
            return;
            isEditing = true;
            sticker = rect.GetComponent<BFDStickers>();

            mRect.position = rect.position;
            mRect.eulerAngles = rect.eulerAngles;
            mRect.localScale = rect.localScale;

            SetHandleScale();//depends on it's local scale
            //AlterVisiblity(true);
            AlterHandleMasking(true);

            if (EditingEnum != null)
            {
                StopCoroutine(EditingEnum);
            }
            EditingEnum = EditEnum(rect);
            StartCoroutine(EditingEnum);

            HandleDisable_AfterCooldown();
        }

        public void SetStickerHandle(RectTransform rect)//New sticker is Assigned
        {
            sticker = rect.GetComponent<BFDStickers>();

            mRect.position = rect.position;//when adding a new sticker
            mRect.eulerAngles = rect.eulerAngles;
            mRect.localScale = rect.localScale;
            SetHandleScale();

            AlterVisiblity(true);
            AlterHandleMasking(false);


        }

        public void OnEditingStart_Already(RectTransform rect, PointerEventData eventData)
        {
            OnEditingStart(rect);
            PointerDownFn(eventData);
        }

        IEnumerator EditingEnum;
        IEnumerator EditEnum(RectTransform rect)
        {

            while (isEditing)
            {
                rect.transform.position = mRect.position;
                rect.transform.eulerAngles = mRect.eulerAngles;
                rect.transform.localScale = mRect.localScale;
                yield return null;
            }
        }

        #endregion

        #region Utility

        float GetMouseTouchAngle(Vector3 centerPosition, int pointerDownID)//Reference
        {
            Touch? touch = GetTouch(pointerDownID).Value;
            if (touch.HasValue)
            {
                Vector2 mousePos = Input.touches[pointerDownID].position;

                float x = mousePos.x - centerPosition.x;
                float y = mousePos.y - centerPosition.y;
                float zRotation = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
                return zRotation;
            }
            else
                return 0;
        }

        Touch? GetTouch(int pointerDownID)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.fingerId == pointerDownID)
                {
                    return touch;
                }
            }
            return null;
        }

        bool IsHandlePressed(PointerEventData eventData)
        {
            for (int i = 0; i < handlesActual.Length; i++)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(handlesActual[i], eventData.position, eventData.pressEventCamera))
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsHandleInFrame()
        {
            RectTransform polaroidRect = StickersManager.GetPictureContainer();
            if (StickersManager.IsCenterPointInside(mRect, polaroidRect))
            {
                return true;
            }
            else
            {
                return false;
            }
        }



        bool isVisible = false;
        void AlterVisiblity(bool status)
        {
            isVisible = status;
            float alpha = status ? 1 : 0f;
            float fadeTime = alpha == 1 ? 0f : 0.2f;
            //canvasGroup.DOFade(alpha, fadeTime);

            for (int i = 0; i < handlesUI.Length; i++)
            {
                handlesUI[i].GetComponentInChildren<Image>().DOFade(alpha, fadeTime);
            }

            //canvasGroup.blocksRaycasts = status;
        }

        public void AlterHandleMasking(bool status)
        {
            if (sticker) sticker.GetComponent<Image>().maskable = status;
            for (int i = 0; i < handlesUI.Length; i++)
            {
                handlesUI[i].GetComponentInChildren<Image>().maskable = status;
            }
        }

        public void HandleDisable_AfterCooldown()
        {
            Cancle_HandleDisable();
            DisableEditingCorutine = DEnum();
            StartCoroutine(DisableEditingCorutine);
        }
        public void Cancle_HandleDisable()
        {
            if (DisableEditingCorutine != null)
            {
                StopCoroutine(DisableEditingCorutine);
            }
        }

        IEnumerator DisableEditingCorutine;
        IEnumerator DEnum()
        {
            yield return new WaitForSeconds(handleDeactivate_Cooldown);
            print(">>DisableEditingCorutine");
            DisableEditing();
        }

        public void DisableEditing()
        {
            AlterVisiblity(false);
            AlterHandleMasking(true);

            return;
            if (!isEditing) return;

            print(">>DisableEditing");
            Cancle_HandleDisable();
            isEditing = false;
            AlterHandleMasking(true);

        }

        public void DisableEditingInstant()
        {
            print(">>DisableEditingInstant");
            DisableEditing();
            for (int i = 0; i < handlesUI.Length; i++)
            {
                handlesUI[i].GetComponentInChildren<Image>().DOKill();
                handlesUI[i].GetComponentInChildren<Image>().DOFade(0, 0f);
            }
        }
        public float GetMinScale()
        {
            return minScale;
        }

        #endregion
    }
}
