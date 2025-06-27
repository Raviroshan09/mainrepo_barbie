using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using pblib;
using UnityEngine.UI;

namespace BarbieFashionDesinger
{
    public class BFDCustomScreenLayout : MonoBehaviour
    {
        public bool isMobile = false;

        [Header("Change Scale")]
        public bool isChangeScale = false;
        public float scale_iPad = 1.0f;
        public float scale_iPhone = 1.0f;

        [Header("Body Type Scene")]
        public bool isBodyTypeScene = false;
        public float bodyTypeCameraSize_iPad = 21f;
        public float bodyTypeCameraSize_iPhone = 35f;

        private void OnEnable()
        {
            isMobile = DeviceInfo.IsPhone;

            if (isChangeScale)
            {
                ChangeScale();
            }
            else if (isBodyTypeScene)
            {
                SetupCamera_InBodyType();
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

        void SetupCamera_InBodyType()
        {
            Camera cam = GetComponent<Camera>();
            if (isMobile)
            {
                cam.orthographicSize = bodyTypeCameraSize_iPhone; // Adjust for mobile
            }
            else
            {
                cam.orthographicSize = bodyTypeCameraSize_iPad; // Adjust for iPad or larger screens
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
    }
}
