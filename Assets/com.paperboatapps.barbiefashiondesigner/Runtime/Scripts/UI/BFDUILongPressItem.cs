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
        public GameObject deleteBtn;


        void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            ShowDeleteIcon(false);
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
        public void ShowDeleteIcon(bool show)
        {
            if (deleteBtn != null)
            {
                if (show)
                {
                    deleteBtn.transform.localScale = Vector3.zero;
                    deleteBtn.transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);
                    deleteBtn.SetActive(show);
                }
                else
                {
                    deleteBtn.transform.localScale = Vector3.one;
                    deleteBtn.transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack).onComplete = () =>
                    {
                        deleteBtn.SetActive(show);
                    };
                }
            }
        }

        public void DeleteBtnClicked()
        {
            longPressController.DeleteTheItem_DirectClick(this);
        }
    }
}