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
            BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.curtainOpen);

            curtainsSkeleton.AnimationState.SetAnimation(0, "open", false);
        }
        public void CloseCurtains()
        {
            BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.curtainClose);
            curtainsSkeleton.AnimationState.SetAnimation(0, "close", false);
        }
    }
}
