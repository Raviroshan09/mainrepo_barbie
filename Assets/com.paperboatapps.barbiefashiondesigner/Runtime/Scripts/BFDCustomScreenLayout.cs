using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using pblib;
using Codice.Client.BaseCommands.Merge.IncomingChanges;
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


        private void OnEnable()
        {
            isMobile = DeviceInfo.IsPhone;

            if (isChangeScale)
            {
                ChangeScale();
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
    }
}
