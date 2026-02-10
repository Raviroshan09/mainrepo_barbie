using System;
using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using Spine.Unity;
using UnityEngine;
using VContainer;

namespace BarbieFashionDesigner
{
    public class BFDPopupBarbie : MonoBehaviour
    {
        public static BFDPopupBarbie Instance { get; private set; }

#pragma warning disable CS0612 // Suppress obsolete warning for fallback
        [Inject] private IBFDVOService _voService;

        private IBFDVOService VOService => _voService ?? (IBFDVOService)BFDVOManager.instance;
#pragma warning restore CS0612

        public SkeletonGraphic skeleton;

        [Space]
        [SerializedDictionary("Enum", "Anim Name")]
        public SerializedDictionary<VO_Enum, string> animEnumDict;


        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        #region Main functions 

        public void PlayPopupAnimation(VO_Enum voEnum, bool loop)//Only Animation
        {
            if (skeleton != null)
            {
                if (animEnumDict.ContainsKey(voEnum))
                {
                    string animClipName = animEnumDict[voEnum];
                    skeleton.AnimationState.SetAnimation(0, animClipName, loop).Complete += (trackEntry) =>
                    {
                        skeleton.AnimationState.SetAnimation(0, "HomeScreen/Idle", true);
                    };
                }
            }
        }

        public void PlayPopupAnimation_WithAudio(VO_Enum voEnum, bool loop)//Animation with Audio
        {
            int randomVOIndex = VOService.Get_Random_VoiceOver_Index(voEnum);//Every voEnum have multiple audio variations
            float voLength = VOService.Get_VoiceOver_Length(voEnum, randomVOIndex);
            BFDGameEvents.RaiseVO(voEnum, randomVOIndex);

            string animClipName = animEnumDict[voEnum];
            float animLength = GetAnimationLength(animClipName);

            if (voLength < animLength)//cut the animation when VO ends
            {
                skeleton.AnimationState.SetAnimation(0, animClipName, loop);
                Invoke(nameof(PlayIdleAnimation), voLength);
            }
            else
            {
                float diff = voLength - animLength;
                skeleton.AnimationState.SetAnimation(0, animClipName, loop).Complete += (trackEntry) =>
                {
                    skeleton.AnimationState.SetAnimation(0, "dialouge/lipsync", true);
                    Invoke(nameof(PlayIdleAnimation), diff);
                };
            }
        }

        void PlayIdleAnimation()
        {
            //Stop current animation and play idle
            skeleton.AnimationState.SetAnimation(0, "HomeScreen/Idle", true);
        }


        public void PlayAnimation_String(string animName, bool loop)
        {
            if (skeleton != null)
            {
                skeleton.AnimationState.SetAnimation(0, animName, loop);
            }
        }

        public float GetAnimationLength(string animName)
        {
            Spine.Animation anim = skeleton.Skeleton.Data.FindAnimation(animName);
            float length = anim.Duration;

            return length;
        }


        #endregion


        #region  Game calls 

        public void PopupBarbie_CustomizationScreenClosed(BFDConstants.CustomizableItemsEnum itemsEnum)//item not needed but still, for future use...
        {
            PlayEncouragementVO();
        }




        public void PlayEncouragementVO()
        {
            VO_Enum encouragement = VOService.Get_Random_Encouragement_VO();
            PlayPopupAnimation_WithAudio(encouragement, false);

        }

        #endregion
    }
}
