using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;



namespace BarbieFashionDesinger
{
    public class UILongPressItem : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public int myIndex;
        public int pointerDownID;

        private UILongPressController longPressController;
        [HideInInspector] public RectTransform rectTransform;


        private Vector2 pointerDownPosition;


        public void SetupLongPressItemFn(UILongPressController longPressController)
        {
            myIndex = transform.GetSiblingIndex();
            rectTransform = GetComponent<RectTransform>();
            this.longPressController = longPressController;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            print("pointer down");
            // pointerDownID = eventData.pointerId;
            // pointerDownPosition = Input.touches[pointerDownID].position;

            // if (PosCheckerEnum != null) StopCoroutine(PosCheckerEnum);
            // PosCheckerEnum = LPCoroutine();
            // StartCoroutine(PosCheckerEnum);
            longPressController.PointerDown(eventData.pointerId, Input.touches[pointerDownID].position, rectTransform);
        }



        // IEnumerator PosCheckerEnum;
        // float currentTime;
        // IEnumerator LPCoroutine()
        // {
        //     bool isStaticFinger = true;

        //     currentTime = 0f;

        //     while (currentTime < longPressController.longPressDuration)
        //     {
        //         currentTime += Time.deltaTime;
        //         //print("dis: " + Vector2.Distance(pointerDownPosition, Input.touches[pointerDownID].position));

        //         //Animate the button
        //         float normalizedTime = currentTime / longPressController.longPressDuration;
        //         normalizedTime = longPressController.longPressCurve.Evaluate(normalizedTime);
        //         transform.localScale = Vector2.LerpUnclamped(Vector2.one, Vector2.one * longPressController.scaleDownValue, normalizedTime);

        //         //Checking if the finger is still in the region
        //         if (Vector2.Distance(pointerDownPosition, Input.touches[pointerDownID].position) > longPressController.longPressThreshold)
        //         {
        //             //do scale to original
        //             FingerReleased();
        //             isStaticFinger = false;
        //             break;
        //         }
        //         yield return null;
        //     }

        //     if (isStaticFinger)
        //     {
        //         print("success");
        //         //int rectId = transform.GetSiblingIndex();
        //         transform.DOScale(Vector2.one, 0.2f).SetEase(Ease.OutBack);
        //         longPressController.EnableEditingFn(GetComponent<RectTransform>(), pointerDownID);//Main logic to enable editing
        //     }
        // }

        public void FingerReleased()
        {
            transform.DOScale(Vector2.one, 0.2f).SetEase(Ease.OutCubic);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            // if (PosCheckerEnum != null) StopCoroutine(PosCheckerEnum);
            longPressController.PointerUp();
            FingerReleased();
        }

    }
}