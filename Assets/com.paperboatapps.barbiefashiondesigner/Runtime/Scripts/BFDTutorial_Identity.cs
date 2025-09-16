using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDTutorial_Identity : MonoBehaviour
    {
        public TutorialType tutType;
        public GameObject targetObj;
        public Vector2 offset;
        GameObject tutorialVisuals;
        GameObject tutorialHandUI;

        public bool isTutShowing = false;
        public bool isWorldSpace = false;

        public bool testPositionInEditor = false;



        void Start()
        {
            isWorldSpace = isTargetWorldSpace();
            tutorialVisuals = transform.GetChild(0).gameObject;
            tutorialHandUI = tutorialVisuals.transform.GetChild(0).gameObject;
            ShowTutorial(false);
        }

        void Update()
        {
            if (Input.GetMouseButtonDown(0) && isTutShowing)
            {
                ShowTutorial(false);
            }

#if UNITY_EDITOR
            if (testPositionInEditor)
            {
                SetTutorialHandPosition();
            }
#endif
        }

        public void ShowTutorial(bool status)
        {
            print("ShowTutorial: " + tutType + " Status: " + status);
            isTutShowing = status;
            if (status) SetTutorialHandPosition();
            tutorialVisuals.SetActive(status);

        }

        #region Helper function

        bool isTargetWorldSpace()
        {
            if (targetObj != null)
            {
                if (targetObj.GetComponent<RectTransform>() == null)
                {
                    return true;
                }
            }
            return false;
        }

        void SetTutorialHandPosition()
        {
            if (!isWorldSpace)
            {
                tutorialHandUI.transform.position = targetObj.transform.position + (Vector3)offset;
            }
            else
            {
                Vector3 screenPos = Camera.main.WorldToScreenPoint(targetObj.transform.position + (Vector3)offset);
                tutorialHandUI.transform.position = screenPos;
            }
        }
        public void SetTargetObject(GameObject _targetObj)
        {
            targetObj = _targetObj;
            isWorldSpace = isTargetWorldSpace();
        }


        #endregion
    }
}
