using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;



namespace BarbieFashionDesigner
{
    public class BFDUILongPressItem : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public int myIndex;
        public int pointerDownID;

        private BFDUILongPressController longPressController;
        public RectTransform rectTransform;


        private Vector2 pointerDownPosition;


        public void SetupLongPressItemFn(BFDUILongPressController longPressController)
        {
            myIndex = transform.GetSiblingIndex();
            rectTransform = GetComponent<RectTransform>();
            this.longPressController = longPressController;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            print("pointer down");
            pointerDownID = eventData.pointerId;

            //Only works in simulator 
            longPressController.PointerDown(eventData.pointerId, Input.touches[pointerDownID].position, rectTransform);
        }

        public void FingerReleased()
        {
            transform.DOScale(Vector2.one, 0.2f).SetEase(Ease.OutCubic);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            longPressController.PointerUp();
            FingerReleased();
        }

    }
}