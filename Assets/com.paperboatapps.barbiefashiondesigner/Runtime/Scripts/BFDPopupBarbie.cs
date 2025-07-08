using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDPopupBarbie : MonoBehaviour
    {
        public static BFDPopupBarbie Instance { get; private set; }

        public SkeletonGraphic skeleton;

        public string animName = "Idle";

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }


        void Update()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.Space))
            {
                PlayAnimation(animName, true);
            }
# endif
        }


        public void EthnicitySelected()
        {
            PlayAnimation("HomeScreen/ThumbsUp_OneHand_white", false);
        }

        void PlayAnimation(string animName, bool loop)
        {
            if (skeleton != null)
            {
                skeleton.AnimationState.SetAnimation(0, animName, loop);
            }
        }
    }
}
