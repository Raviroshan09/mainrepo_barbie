using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using System.ComponentModel;
using System;

namespace BarbieFashionDesigner
{
    public class BFDUILongPressController : MonoBehaviour
    {
        public enum LongPressState
        {
            None,
            Selecting,//Ui element is pressed, but have to wait to get selected
            Holding //Ui element is selected
        }
        public LongPressState longPressState = LongPressState.None;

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
        public BFDUILongPressItem currentLongPressItem;

        /// <summary>
        /// When any item is hold, this curve will be used to animate the item. (Scale down animation)
        /// </summary>
        public AnimationCurve longPressCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        /// <summary>
        /// Animation curve for the scale down animation.
        /// </summary>
        public float scaleDownValue = 0.8f;


        /// <summary>
        /// On Holding down the item, the offset will be preserved.
        /// </summary>
        public bool preserveOffset = true;
        Vector2 offset = Vector2.zero;


        /// <summary>
        /// This is the UI element that will be used to delete the item.
        /// This is optional, Leave it empty if you don't want to use it.
        /// </summary>
        [Space]
        [Tooltip("This is the UI element that will be used to delete the item. This is optional, Leave it empty if you don't want to use it.")]
        public RectTransform deleteUI;
        public float deleteUIDistance = 300f;
        bool canDelete = false;

        /// <summary>
        /// This is the function that will be called when the item is deleted.
        /// String is FileName
        /// </summary>
        public static event Action<string> onItemDeleted;


        private ScrollRect scrollRect;
        private LayoutGroup layoutGroup;
        private RectTransform content;

        public BFDUILongPressItem[] uiElements;
        public Vector2[] uiElementsPosition;


        void Awake()
        {
#if UNITY_EDITOR
            Application.targetFrameRate = 60;
#endif
            scrollRect = GetComponent<ScrollRect>();
            layoutGroup = scrollRect.content.GetComponent<LayoutGroup>();
            content = scrollRect.content;

            //set up the ui elements, also call this function when any element is deleted/changed externally, by any other script
            //SetupUIElementsFn();
        }


        /// <summary>
        /// This function will bascially setup the "uiElements" Array , in Begening of the game and when any element is Deleted/Changed
        /// </summary>
        public void SetupUIElementsFn()
        {
            StartCoroutine(SetupUiElementsIenum());
        }
        IEnumerator SetupUiElementsIenum()
        {
            yield return null;
            uiElements = new BFDUILongPressItem[content.childCount];
            print("SetupUIElementsFn: " + content.childCount);
            for (int i = 0; i < content.childCount; i++)
            {
                //Add "UILongPressItem" if not already added
                if (content.GetChild(i).GetComponent<BFDUILongPressItem>() == null)
                {
                    content.GetChild(i).gameObject.AddComponent<BFDUILongPressItem>();
                }
                BFDUILongPressItem longPressItem = content.GetChild(i).GetComponent<BFDUILongPressItem>();
                longPressItem.SetupLongPressItemFn(this);
                uiElements[i] = longPressItem;
            }
        }


        //Step 1: Select element to work with
        public void PointerDown(int pointerDownID, Vector2 pointerDownPosition, RectTransform rect)
        {
            if (longPressState == LongPressState.None)
            {
                longPressState = LongPressState.Selecting;

                if (PosCheckerEnum != null) StopCoroutine(PosCheckerEnum);
                PosCheckerEnum = PCEnum(pointerDownID, pointerDownPosition, rect);
                StartCoroutine(PosCheckerEnum);
            }
        }
        public void PointerUp()
        {
            if (longPressState == LongPressState.Selecting)
            {
                longPressState = LongPressState.None;
                if (PosCheckerEnum != null) StopCoroutine(PosCheckerEnum);
            }
        }

        IEnumerator PosCheckerEnum;
        float currentTime;
        IEnumerator PCEnum(int pointerDownID, Vector2 pointerDownPosition, RectTransform rect)
        {
            bool isStaticFinger = true;

            currentTime = 0f;

            while (currentTime < longPressDuration)
            {
                currentTime += Time.deltaTime;
                //print("dis: " + Vector2.Distance(pointerDownPosition, Input.touches[pointerDownID].position));

                //Animate the button
                float normalizedTime = currentTime / longPressDuration;
                normalizedTime = longPressCurve.Evaluate(normalizedTime);
                rect.localScale = Vector2.LerpUnclamped(Vector2.one, Vector2.one * scaleDownValue, normalizedTime);

                //Checking if the finger is still in the region
                if (Vector2.Distance(pointerDownPosition, Input.touches[pointerDownID].position) > longPressThreshold)
                {
                    //do scale to original
                    rect.gameObject.GetComponent<BFDUILongPressItem>().FingerReleased();
                    isStaticFinger = false;
                    break;
                }
                yield return null;
            }

            if (isStaticFinger)
            {
                print("success");
                //int rectId = transform.GetSiblingIndex();
                transform.DOScale(Vector2.one, 0.2f).SetEase(Ease.OutBack);
                EnableEditingFn(rect, pointerDownID);//Main logic to enable editing
            }
        }

        public void EnableEditingFn(RectTransform rect, int touchID)//rect is target object
        {
            if (longPressState == LongPressState.Holding) return;
            longPressState = LongPressState.Holding;

            AlterEditing(true, rect, touchID);
        }

        void DisableEditingFn()
        {
            longPressState = LongPressState.None;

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
                currentLongPressItem = targetRect.GetComponent<BFDUILongPressItem>();

                //save all uiElementsPosition
                uiElementsPosition = new Vector2[uiElements.Length];
                for (int i = 0; i < uiElements.Length; i++)
                {
                    uiElementsPosition[i] = uiElements[i].rectTransform.position;
                }

                //Put "rect" to last position
                targetRect.SetAsLastSibling();

                //Get the offset
                if (preserveOffset)
                {
                    Vector2 pos = Input.touches[myTouchID].position;
                    offset = (Vector2)targetRect.position - pos;
                }
                else
                    offset = Vector2.zero;


                //turn off masking
                targetRect.GetComponent<Image>().maskable = false;
                targetRect.transform.GetChild(0).GetComponent<Image>().maskable = false;


                //Start the Movement
                if (MoveToCursorCoroutine != null) StopCoroutine(MoveToCursorCoroutine);
                MoveToCursorCoroutine = MTCP();
                StartCoroutine(MoveToCursorCoroutine);
            }
        }

        //Move to cursor position
        RectTransform targetRect;
        int myTouchID;
        IEnumerator MoveToCursorCoroutine;
        IEnumerator MTCP()
        {
            currentImageName = targetRect.name;

            while (longPressState == LongPressState.Holding)
            {
                //print("Tracking image to cursor ");
                Vector2 pos = Input.touches[myTouchID].position + offset;
                //targetRect.position = Vector2.Lerp(targetRect.position, pos, Time.deltaTime * 20f);
                targetRect.position = pos;

                //Check distance from deleteUI
                if (deleteUI != null)
                {
                    float dis = Vector2.Distance(targetRect.position, deleteUI.position);
                    //print("dis: " + dis);
                    if (dis < deleteUIDistance)//Scale Inc/Dec animation
                        OnItemReadyToDelete(true);
                    else
                        OnItemReadyToDelete(false);
                }

                //Check if the touch is released
                foreach (Touch touch in Input.touches)
                {
                    if (touch.fingerId == myTouchID && touch.phase == TouchPhase.Ended)
                    {
                        longPressState = LongPressState.None;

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
            longPressState = LongPressState.None;

            canDelete = false;

            //move all items except last one
            BFDScrapbook.Instance.SetInnerChildOffset(.25f);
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
        string currentImageName;
        IEnumerator DelteCourotine()
        {
            onItemDeleted?.Invoke(currentImageName);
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
                targetRect.GetComponent<Image>().maskable = true;
                targetRect.transform.GetChild(0).GetComponent<Image>().maskable = true;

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
                deleteUI.DOScale(Vector2.one * 1.5f, 0.5f).SetEase(Ease.OutCubic);
            }
            else
            {
                targetRect.DOScale(Vector2.one, 0.5f).SetEase(Ease.OutCubic);
                deleteUI.DOScale(Vector2.one, 0.5f).SetEase(Ease.OutCubic);

            }
        }
    }
}
