using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.UI;
using VContainer;

namespace BarbieFashionDesigner
{
    public class BFDUILongPressItem : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Inject] private IBFDImageService _imageService;

        private IBFDImageService ImageService => _imageService ?? (IBFDImageService)BFDImageProvider.Instance;

        public int myIndex;
        public int pointerDownID;
        public string myPath;

        private BFDUILongPressController longPressController;
        public RectTransform rectTransform;
        public GameObject deleteBtn;

        public bool isImageLoaded = false;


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

        public void LoadImage()
        {
            if (!isImageLoaded)
            {
                Sprite sprite = ImageService.GetSprite_FromPath(myPath); //GetSprite_FromPath(imagePaths[i]);
                if (sprite != null)
                {
                    transform.GetComponent<Image>().sprite = sprite;
                    transform.GetChild(0).GetComponent<Image>().sprite = sprite;//actaull sprite is inside ,had to add some offset
                    transform.name = sprite.name;
                    isImageLoaded = true;
                }
            }
        }


    }
}