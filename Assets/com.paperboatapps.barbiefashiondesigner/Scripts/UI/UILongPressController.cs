using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using System.ComponentModel;
using Codice.CM.Common.Replication;

namespace BarbieFashionDesinger
{
    public class UILongPressController : MonoBehaviour
    {
        /// <summary>
        /// This is the duration of the long press in seconds.
        /// The default value is 1 second.
        /// You can change this value to make the long press duration shorter or longer.
        /// </summary>
        public float longPressDuration = 1f;

        /// <summary>
        /// This is the distance  that the user must move their finger before the long press is cancelled.
        /// </summary>
        public float longPressThreshold = 0.1f;//Threshold distance to consider as long press

        /// <summary>
        /// This is used to keep track of the item that is currently being long pressed.
        /// </summary>
        public UILongPressItem currentLongPressItem;

        /// <summary>
        /// When any item is hold, this curve will be used to animate the item. (Scale down animation)
        /// </summary>
        public AnimationCurve longPressCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        /// <summary>
        /// Animation curve for the scale down animation.
        /// </summary>
        public float scaleDownValue = 0.8f;


        /// <summary>
        /// This is the UI element that will be used to delete the item.
        /// This is optional, Leave it empty if you don't want to use it.
        /// </summary>
        [Space]
        [Tooltip("This is the UI element that will be used to delete the item. This is optional, Leave it empty if you don't want to use it.")]
        public RectTransform deleteUI;
        public float deleteUIDistance = 300f;
        bool canDelete = false;




        private ScrollRect scrollRect;
        private LayoutGroup layoutGroup;
        private RectTransform content;

        private UILongPressItem[] uiElements;
        private Vector2[] uiElementsPosition;


        void Awake()
        {
#if UNITY_EDITOR
            Application.targetFrameRate = 60;
#endif
            scrollRect = GetComponent<ScrollRect>();
            layoutGroup = scrollRect.content.GetComponent<LayoutGroup>();
            content = scrollRect.content;


            //set up the ui elements
            SetupUIElementsFn();
        }


        /// <summary>
        /// This function will bascially setup the "uiElements" Array , in Begening of the game and when any element is deleted
        /// </summary>
        void SetupUIElementsFn()
        {
            uiElements = new UILongPressItem[content.childCount];
            for (int i = 0; i < content.childCount; i++)
            {
                //Add "UILongPressItem" if not already added
                if (content.GetChild(i).GetComponent<UILongPressItem>() == null)
                {
                    content.GetChild(i).gameObject.AddComponent<UILongPressItem>();
                }
                UILongPressItem longPressItem = content.GetChild(i).GetComponent<UILongPressItem>();
                longPressItem.SetupLongPressItemFn(this);
                uiElements[i] = longPressItem;
            }
        }

        bool isEditing = false;
        public void EnableEditingFn(RectTransform rect, int touchID)//rect is target object
        {
            if (isEditing) return;
            isEditing = true;
            print("enable editing");

            AlterEditing(true, rect, touchID);
        }

        void DisableEditingFn()
        {
            print("disable editing");
            isEditing = false;

            AlterEditing(false, null, -1);
        }

        void AlterEditing(bool status, RectTransform rect, int touchID)
        {
            scrollRect.enabled = !status;
            layoutGroup.enabled = !status;
            myTouchID = touchID;

            if (status)
            {
                //Get the RectTransform of the target object
                targetRect = rect;
                currentLongPressItem = targetRect.GetComponent<UILongPressItem>();

                //save all uiElementsPosition
                uiElementsPosition = new Vector2[uiElements.Length];
                for (int i = 0; i < uiElements.Length; i++)
                {
                    uiElementsPosition[i] = uiElements[i].rectTransform.position;
                }

                //Put "rect" to last position
                targetRect.SetAsLastSibling();

                //Start the Movement
                if (MoveToCursorCoroutine != null) StopCoroutine(MoveToCursorCoroutine);
                MoveToCursorCoroutine = MTCP();
                StartCoroutine(MoveToCursorCoroutine);
            }
        }

        //Move to cursor position
        RectTransform targetRect;
        IEnumerator MoveToCursorCoroutine;
        int myTouchID;
        IEnumerator MTCP()
        {
            while (isEditing)
            {
                //print("Tracking image to cursor ");
                Vector2 pos = Input.touches[myTouchID].position;
                targetRect.position = Vector2.Lerp(targetRect.position, pos, Time.deltaTime * 20f);

                //Check distance from deleteUI
                if (deleteUI != null)
                {
                    float dis = Vector2.Distance(targetRect.position, deleteUI.position);
                    //print("dis: " + dis);
                    if (dis < deleteUIDistance)
                        OnItemReadyToDelete(true);
                    else
                        OnItemReadyToDelete(false);
                }

                //Check if the touch is released
                foreach (Touch touch in Input.touches)
                {
                    if (touch.fingerId == myTouchID && touch.phase == TouchPhase.Ended)
                    {
                        isEditing = false;

                        if (canDelete)
                            DeleteTheItem();
                        else
                            ResetPosition();
                    }
                }
                yield return null;
            }
        }
        /// <summary>
        /// This function will be used to delete the item from the list.
        /// </summary>
        void DeleteTheItem()
        {
            isEditing = false;
            canDelete = false;

            //move all items except last one
            for (int i = 0; i < uiElements.Length - 1; i++)
            {
                ///print("moving all item" + uiElements[i].rectTransform.position + "||" + uiElementsPosition[i]);
                content.GetChild(i).GetComponent<RectTransform>().DOMove(uiElementsPosition[i], .25f).SetEase(Ease.OutBack);
            }


            deleteUI.DOScale(Vector2.one, 0.5f).SetEase(Ease.OutCubic);
            targetRect.DOScale(Vector2.zero, 0.5f).SetEase(Ease.OutCubic);
            targetRect.DOMove(deleteUI.position, 0.5f).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                StartCoroutine(DelteCourotine());

            });

        }
        IEnumerator DelteCourotine()
        {
            Destroy(targetRect.gameObject);
            yield return null;

            SetupUIElementsFn();

            DisableEditingFn();
        }
        /// <summary>
        /// This function will be used to reset the UI positon , back to orignal
        /// </summary>
        void ResetPosition()
        {
            int ogIndex = currentLongPressItem.myIndex;
            Vector2 ogPosition = uiElementsPosition[ogIndex];

            targetRect.DOMove(ogPosition, .25f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                targetRect.SetSiblingIndex(currentLongPressItem.myIndex);
                DisableEditingFn();
            });
        }

        /// <summary>
        /// This function will be called when the user is holding the image on top of the deleteUI, or moved away from it.
        /// It will change the color of the uiElement to red and bring down the scale
        /// </summary>
        void OnItemReadyToDelete(bool status)
        {
            canDelete = status;
            if (status)
            {
                targetRect.DOScale(Vector2.one * 0.5f, 0.5f).SetEase(Ease.OutCubic);
                deleteUI.DOScale(Vector2.one * 2f, 0.5f).SetEase(Ease.OutCubic);
            }
            else
            {
                targetRect.DOScale(Vector2.one, 0.5f).SetEase(Ease.OutCubic);
                deleteUI.DOScale(Vector2.one, 0.5f).SetEase(Ease.OutCubic);

            }

        }
    }
}
