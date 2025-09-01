using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDCameraScript : MonoBehaviour
    {
        public static BFDCameraScript Instance { get; private set; }

        private Camera mCam;

        private Vector3 ogPosition;
        private float ogSize;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            mCam = GetComponent<Camera>();
            SetOG_Values();
        }

        public void SetOG_Values()
        {
            ogPosition = transform.position;
            ogSize = mCam.orthographicSize;
        }

        public void ZoomCamera(Vector2 position, float zoomValue, float duration)
        {
            Vector3 finalPosition = position;
            finalPosition.z = ogPosition.z;

            finalPosition.x = ogPosition.x;

            transform.DOMove(finalPosition, duration).SetEase(Ease.OutQuart);
            mCam.DOOrthoSize(zoomValue, duration).SetEase(Ease.OutQuart);
        }


        public void ResetCam(float duration)
        {
            transform.DOMove(ogPosition, duration).SetEase(Ease.OutQuart);
            mCam.DOOrthoSize(ogSize, duration).SetEase(Ease.OutQuart);
        }


        public void SetZoom_Instant(float zoomValue)
        {
            mCam.orthographicSize = zoomValue;
        }
    }
}
