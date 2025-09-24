using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BarbieFashionDesigner
{
    public class BFDScrollBackAnimation : MonoBehaviour
    {
        private ScrollRect scrollRect;
        [SerializeField] private AnimationCurve animationCurve;
        [SerializeField] private float animationDuration = 0.5f;
        [SerializeField] private float normalizedPosition_OnStart = 0.5f;
        [SerializeField] private float startDelay = 0f;

        [Space]
        [SerializeField] private bool autoPlay = false;

        void Awake()
        {
            scrollRect = GetComponent<ScrollRect>();
        }

        void OnEnable()
        {
            if (autoPlay)
                AnimateScrollBar();
        }

#if UNITY_EDITOR

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                AnimateScrollBar();
            }
        }
#endif

        public void AnimateScrollBar()
        {
            if (gameObject.activeInHierarchy)
                StartCoroutine(ScrollBackAnim_IEnum());
        }

        IEnumerator ScrollBackAnim_IEnum()//<-------------------------------------------
        {
            if (startDelay > 0)
                yield return new WaitForSeconds(startDelay);//if some curtain animation is there!!!

            float ct = 0;
            float nt;
            float tot = animationDuration;
            float startNormalizedPos = normalizedPosition_OnStart;
            while (ct < tot)
            {
                ct += Time.deltaTime;
                nt = animationCurve.Evaluate(ct / tot);
                scrollRect.horizontalNormalizedPosition = Mathf.LerpUnclamped(startNormalizedPos, 0, nt);
                yield return null;
            }
            scrollRect.horizontalNormalizedPosition = 0;
        }
    }
}
