using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDCameraScript : MonoBehaviour
    {
        [System.Obsolete("Phase 6: Use [Inject] BFDCameraScript via VContainer. Instance retained for fallback only.")]
        public static BFDCameraScript Instance { get; private set; }

        private Camera mCam;

        private Vector3 ogPosition;
        private float ogSize;

#pragma warning disable CS0612 // Singleton self-assignment
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            mCam = GetComponent<Camera>();
            SetOG_Values();
        }
#pragma warning restore CS0612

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
