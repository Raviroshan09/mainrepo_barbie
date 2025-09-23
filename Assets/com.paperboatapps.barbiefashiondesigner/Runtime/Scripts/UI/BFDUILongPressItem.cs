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

        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void SetupLongPressItemFn(BFDUILongPressController longPressController)
        {
            myIndex = transform.GetSiblingIndex();
            this.longPressController = longPressController;
        }



        public void OnPointerDown(PointerEventData eventData)
        {
            pointerDownID = eventData.pointerId;
            longPressController.PointerDown(pointerDownID, Input.touches[pointerDownID].position, rectTransform);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            // longPressController.PointerUp();
        }
    }
}