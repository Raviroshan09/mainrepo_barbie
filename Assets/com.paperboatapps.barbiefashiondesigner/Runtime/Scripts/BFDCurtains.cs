using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;


namespace BarbieFashionDesigner
{
    public class BFDCurtains : MonoBehaviour
    {
        public static BFDCurtains Instance { get; private set; }
        public SkeletonGraphic curtainsSkeleton;

        void Awake()
        {
            if (Instance == null) Instance = this;
        }

        void OnEnable()
        {
            curtainsSkeleton.gameObject.SetActive(true);
            Invoke(nameof(OpenCurtains), 0.2f);
        }

        public void OpenCurtains()
        {
            curtainsSkeleton.AnimationState.SetAnimation(0, "open", false);
        }
        public void CloseCurtains()
        {
            curtainsSkeleton.AnimationState.SetAnimation(0, "close", false);
        }
    }
}
