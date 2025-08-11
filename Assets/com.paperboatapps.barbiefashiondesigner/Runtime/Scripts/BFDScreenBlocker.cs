using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BarbieFashionDesinger
{
    public class BFDScreenBlocker : MonoBehaviour
    {
        public static BFDScreenBlocker instance;
        Image blockerImage;
        bool isActive = false;

        void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }

            blockerImage = GetComponent<Image>();
            blockerImage.color = new Color(0, 0, 0, 0);
            blockerImage.enabled = false;
        }

        public void ActivateScreenBlocker(bool status)
        {
            blockerImage.enabled = status;
            isActive = status;
        }
        public bool IsScreenBlockerActive()
        {
            return isActive;
        }


    }
}
