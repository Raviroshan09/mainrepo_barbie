using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

namespace BarbieFashionDesinger
{
    public class BFDStickersHandle : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private BFDStickers sticker;//<<-- Reference to the active sticker

        [Space]
        [SerializeField] private RectTransform[] handlesActual;//Actual thing to detect Pointer up/down
        [SerializeField] private RectTransform[] handlesUI;//Manage scaling of the UI

        [SerializeField] private float minScale = 1f;
        [SerializeField] private float maxScale = 2f;

        [SerializeField] private Image stickerSR;

        [SerializeField] private float handleDeactivate_Cooldown = 3f;

        CanvasGroup canvasGroup;
        Vector2 offset = Vector2.zero;
        RectTransform mRect;




        void Start()
        {
            Application.targetFrameRate = 60;
            mRect = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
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

                if (ScaleEnum != null)
                {
                    StopCoroutine(ScaleEnum);
                }
                ScaleEnum = SEnum(pointerDownID);
                StartCoroutine(ScaleEnum);
            }
            else
            {
                if (MovementEnum != null)
                {
                    StopCoroutine(MovementEnum);
                }

                Vector2 pos = Input.touches[pointerDownID].position;
                offset = (Vector2)mRect.position - pos;

                MovementEnum = MoveEnum(pointerDownID);
                StartCoroutine(MovementEnum);
            }

            Cancle_HandleDisable();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            //print("Pointer Up" + gameObject.name);
            if (MovementEnum != null)
            {
                StopCoroutine(MovementEnum);
            }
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
                print("Sticker out of frame");
                DisableEditingInstant();
                Destroy(sticker.gameObject);
            }

        }

        #region  Movement

        IEnumerator MovementEnum;
        IEnumerator MoveEnum(int pointerDownID)
        {
            while (true)
            {
                Vector2 pos = Input.touches[pointerDownID].position + offset;
                mRect.position = pos;

                yield return null;
            }
        }
        #endregion

        #region Rotation

        IEnumerator RotateEnum;
        IEnumerator RotEnum(int pointerDownID)
        {
            //Rotation
            Vector3 centerPosition = transform.position;

            float ogRot = transform.eulerAngles.z;

            float zRotation = GetMouseTouchAngle(centerPosition, pointerDownID);
            float offset = ogRot - zRotation;

            while (true)
            {
                zRotation = GetMouseTouchAngle(centerPosition, pointerDownID);

                transform.eulerAngles = new Vector3(0, 0, zRotation + offset);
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
            if (sticker.ogDis == 0)
            {
                sticker.ogDis = Vector2.Distance(Input.touches[pointerDownID].position, mRect.position);
                sticker.minDis = sticker.ogDis * minScale;
                sticker.maxDis = sticker.ogDis * maxScale;
            }

            if (sticker.lastDis != 0)
            {
                Vector2 touchPos = Input.touches[pointerDownID].position;
                touchOffset = sticker.lastDis - Vector2.Distance(touchPos, mRect.position);
            }


            while (true)
            {
                Vector2 touchPos = Input.touches[pointerDownID].position;
                currentDis = Vector2.Distance(touchPos, mRect.position);
                currentDis += touchOffset;

                currentDis = Mathf.Clamp(currentDis, sticker.minDis, sticker.maxDis);

                float diff = currentDis / sticker.ogDis;
                diff = Mathf.Clamp(diff, minScale, maxScale);
                mRect.localScale = new Vector3(diff, diff, 1f);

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
            isEditing = true;

            if (DisableEditingCorutine != null)
            {
                StopCoroutine(DisableEditingCorutine);
            }

            sticker = rect.GetComponent<BFDStickers>();

            mRect.position = rect.position;
            mRect.eulerAngles = rect.eulerAngles;
            mRect.localScale = rect.localScale;

            SetHandleScale();

            AlterVisiblity(true);
            AlterHandleMasking(true);

            if (EditingEnum != null)
            {
                StopCoroutine(EditingEnum);
            }
            EditingEnum = EditEnum(rect);
            StartCoroutine(EditingEnum);

            HandleDisable_AfterCooldown();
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
            Vector2 mousePos = Input.touches[pointerDownID].position;

            float x = mousePos.x - centerPosition.x;
            float y = mousePos.y - centerPosition.y;
            float zRotation = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
            return zRotation;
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

        bool IsHandleInFrame()
        {
            RectTransform polaroidRect = BFDStickersManager.Instance.GetPolaroidRect();
            if (IsCenterPointInside(mRect, polaroidRect))
            {
                return true;
            }
            else
            {
                return false;
            }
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


        void AlterVisiblity(bool status)
        {
            float alpha = status ? 1 : 0;
            float fadeTime = alpha == 1 ? 0f : 0.2f;
            canvasGroup.DOFade(alpha, fadeTime);

            canvasGroup.blocksRaycasts = status;
        }

        void AlterHandleMasking(bool status)
        {
            sticker.GetComponent<Image>().maskable = status;
            for (int i = 0; i < handlesUI.Length; i++)
            {
                handlesUI[i].GetComponent<Image>().maskable = status;
            }
        }

        public void HandleDisable_AfterCooldown()
        {
            if (DisableEditingCorutine != null)
            {
                StopCoroutine(DisableEditingCorutine);
            }
            DisableEditingCorutine = DEnum();
            StartCoroutine(DisableEditingCorutine);
        }
        void Cancle_HandleDisable()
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
            DisableEditing();
        }

        public void DisableEditing()
        {
            Cancle_HandleDisable();
            isEditing = false;
            AlterVisiblity(false);
            AlterHandleMasking(true);
        }

        public void DisableEditingInstant()
        {
            DisableEditing();
            canvasGroup.DOKill();
            canvasGroup.alpha = 0;
        }

        #endregion
    }
}
