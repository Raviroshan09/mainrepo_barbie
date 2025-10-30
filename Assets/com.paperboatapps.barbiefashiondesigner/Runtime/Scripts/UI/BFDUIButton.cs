using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BarbieFashionDesigner
{
    public class BFDUIButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        Button mButton;
        public BFDUIButtonSO buttonSO;
        [SerializeField] private bool canAnimate = true;
        [SerializeField] private bool canPlayClickSound = true;
        public bool showLockPopupOnClick = false;

        void Start()
        {
            mButton = GetComponent<Button>();
            if (mButton == null)
            {
                Debug.LogError("BFDUIButton requires a Button component.");
            }

            //Setup
            ColorBlock colors = mButton.colors;
            colors.pressedColor = Color.white;
            mButton.colors = colors;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (canPlayClickSound) BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.buttonClick);
            if (canAnimate) AnimateScale(buttonSO.pointerUpScale, buttonSO.pointerDownScale, buttonSO.pointerDownDuration, buttonSO.pointerDownCurve);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (canAnimate) AnimateScale(transform.localScale.x, buttonSO.pointerUpScale, buttonSO.pointerUpDuration, buttonSO.pointerUpCurve);
        }


        public void AnimateScale(float startScale, float targetScale, float duration, AnimationCurve curve)
        {
            if (ScaleAnimationEnum != null)
                StopCoroutine(ScaleAnimationEnum);

            ScaleAnimationEnum = ScaleAnimation(startScale, targetScale, duration, curve);
            StartCoroutine(ScaleAnimationEnum);
        }


        private IEnumerator ScaleAnimationEnum;
        private IEnumerator ScaleAnimation(float startScale, float targetScale, float duration, AnimationCurve curve)
        {
            float ct = 0;

            while (ct < duration)
            {
                float t = ct / duration;
                ct += Time.deltaTime;
                float eval = curve.Evaluate(t);
                transform.localScale = Vector3.LerpUnclamped(Vector3.one * startScale, Vector3.one * targetScale, eval);
                yield return null;
            }

            transform.localScale = Vector3.one * targetScale;
        }

        public void Set_CanAnimate(bool canAnimate)
        {
            this.canAnimate = canAnimate;
        }
        public void Set_CanPlayClickSound(bool canPlayClickSound)
        {
            this.canPlayClickSound = canPlayClickSound;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (showLockPopupOnClick)
            {
                BFDConstants.ShowLockPopup();
            }
        }
    }

}
