using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDCameraScript : MonoBehaviour
    {
        public static BFDCameraScript Instance { get; private set; }

        private Camera camera;

        private Vector3 ogPosition;
        private float ogSize;
        public Vector2 offset;


        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            camera = GetComponent<Camera>();
            SetOG_Values();
        }

        void SetOG_Values()
        {
            ogPosition = transform.position;
            ogSize = camera.orthographicSize;
        }


        public void ZoomCamera(Vector2 position, float zoomValue, float duration)
        {
            Vector3 finalPosition = position + offset;
            finalPosition.z = ogPosition.z;

            transform.DOMove(finalPosition, duration).SetEase(Ease.OutQuart);
            camera.DOOrthoSize(zoomValue, duration).SetEase(Ease.OutQuart);
        }


        public void ResetCam(float duration)
        {
            transform.DOMove(ogPosition, duration).SetEase(Ease.OutQuart);
            camera.DOOrthoSize(ogSize, duration).SetEase(Ease.OutQuart);
        }
    }
}
