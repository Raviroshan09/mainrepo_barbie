using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BarbieFashionDesinger
{
    public class BFDStickers : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [HideInInspector] public BFDStickersHandle stickerHandle;

        RectTransform rectTransform;

        public float ogDis = 0;
        public float minDis, maxDis;
        public float lastDis = 0;



        void Start()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            print("OnPointerDown");
            stickerHandle.OnEditingStart(rectTransform);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            stickerHandle.HandleDisable_AfterCooldown();
        }
    }
}
