using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using pblib;
using UnityEngine.UI;

namespace BarbieFashionDesigner
{
    public class BFDCustomScreenLayout : MonoBehaviour
    {
        public bool isMobile = false;

        [Header("Change Scale")]
        public bool isChangeScale = false;
        public float scale_iPad = 1.0f;
        public float scale_iPhone = 1.0f;

        [Header("Change Child obj")]
        public bool canChangeChildObj = false;
        public GameObject obj_iPad;
        public GameObject obj_iPhone;

        [Header("Body Type Scene")]
        public bool isBodyTypeScene = false;
        public Transform pointA, pointB;
        public Camera cam;
        public float padding = 0f;

        private void OnEnable()
        {
            isMobile = DeviceInfo.IsPhone;

            if (isChangeScale)
            {
                ChangeScale();
            }
            else if (isBodyTypeScene)
            {
                SetCameraFOV_orthographic();
            }
            if (canChangeChildObj)
            {
                ChangeChildObject();
            }
        }

        void ChangeChildObject()
        {
            if (isMobile)
            {
                if (obj_iPhone != null && obj_iPad != null)
                {
                    obj_iPad.SetActive(false);
                    obj_iPhone.SetActive(true);
                }
            }
            else
            {
                if (obj_iPhone != null && obj_iPad != null)
                {
                    obj_iPad.SetActive(true);
                    obj_iPhone.SetActive(false);
                }
            }
        }

        void ChangeScale()
        {
            if (isMobile)
            {
                transform.localScale = Vector3.one * scale_iPhone;
            }
            else
            {
                transform.localScale = Vector3.one * scale_iPad;
            }
        }



        void SetEthnicityPanel_GridLayout()
        {
            if (isMobile)
            {
                GridLayoutGroup gridLayoutGroup = GetComponent<GridLayoutGroup>();
                if (gridLayoutGroup != null)
                {
                    gridLayoutGroup.padding = new RectOffset(0, 0, 0, 100);
                    gridLayoutGroup.spacing = new Vector2(100, 135);
                }

            }
        }
        void SetCameraFOV_orthographic()
        {
            if (!cam || !pointA || !pointB || !cam.orthographic)
                return;

            // Get the horizontal distance between points
            float width = Mathf.Abs(pointA.position.x - pointB.position.x);

            // Compute the required orthographic size to fit horizontally
            float orthoSize = (width * 0.5f) / cam.aspect;

            // Add optional padding
            orthoSize += padding;

            cam.orthographicSize = orthoSize;
        }
        void SetCameraFOV_perspective()
        {
            if (!cam || !pointA || !pointB) return;

            // Average z position of both points (assumes both are in front of camera)
            float z = (pointA.position.z + pointB.position.z) * 0.5f;
            float cameraZ = cam.transform.position.z;
            float d = z - cameraZ; // depth in front of camera

            // Horizontal span between points
            float halfWidth = Mathf.Abs(pointA.position.x - pointB.position.x) * 0.5f;

            // Horizontal FOV (radians)
            float fovH = Mathf.Atan(halfWidth / d) * 2f;

            // Convert to vertical FOV for Unity
            float aspect = cam.aspect;
            float fovV = Mathf.Atan(Mathf.Tan(fovH / 2f) / aspect) * 2f;

            cam.fieldOfView = fovV * Mathf.Rad2Deg;
        }
    }
}
