using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDBarbieAnimation : MonoBehaviour
    {

        [Serializable]
        public class AnimationClipData
        {
            public string name;
            public float duration;
        }


        Animator anim;
        public string idleAnimation = "original_idle";
        public string lookingHatAnimation = "original_looking_up";
        public bool introAnimSequence_loop = true;

        public List<AnimationClipData> introAnimSequenceData = new List<AnimationClipData>();

        public List<string> barbirTapAnimation = new List<string>();
        public int lastIndex_barbirTapAnimation = -1;

        public List<string> barbirFeedbackAnimation = new List<string>();
        public int lastIndex_barbieFeedbackAnimation = -1;

        public List<string> barbiePhotoStudioPoseAnimation = new List<string>();
        public int lastIndex_barbiePhotoStudioPoseAnimation = -1;
        // [SerializedDictionary("Name", "Duration")]//same name 2 times it will not take
        // public SerializedDictionary<string, float> barbieIntroAnimations;

        void Awake()
        {
            anim = GetComponentInChildren<Animator>();
        }

        void Start()
        {
            //StartGameplayAnimation();
        }

        void Update()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.B))
            {
                GetComponent<CharacterAnimatorSequence>().PlayNextAnimation();

            }
#endif
        }

        public void StartGameplayAnimation()
        {
            if (StartAnimationSequence != null)
            {
                StopCoroutine(StartAnimationSequence);
            }
            StartAnimationSequence = AnimSequence();
            StartCoroutine(StartAnimationSequence);
        }

        IEnumerator StartAnimationSequence;
        IEnumerator AnimSequence()
        {
            yield return new WaitForSeconds(.3f);

            for (int i = 0; i < introAnimSequenceData.Count; i++)
            {
                PlayCrossFadeAnimaion(introAnimSequenceData[i].name, 0.2f);
                yield return new WaitForSeconds(introAnimSequenceData[i].duration);
            }

            if (introAnimSequence_loop)
            {
                StartAnimationSequence = AnimSequence();
                StartCoroutine(StartAnimationSequence);
            }
        }

        public void BarbieClicked()
        {
            print(" Barbie Clicked ");
            if (isOnCustomizationScreen) return;
            // if (BarbieClickCoroutine != null)
            // {
            //     StopCoroutine(BarbieClickCoroutine);
            // }
            //StopCoroutines("BarbieClicked");
            StopAllCoroutines();
            CancelInvoke();

            BarbieClickCoroutine = BCCoroutine();
            StartCoroutine(BarbieClickCoroutine);
        }

        IEnumerator BarbieClickCoroutine;
        IEnumerator BCCoroutine()
        {

            int randomIndex = GetRandomIndex(barbirTapAnimation.Count, ref lastIndex_barbirTapAnimation);
            PlayCrossFadeAnimaion(barbirTapAnimation[randomIndex], 0.2f);

            yield return new WaitForSeconds(.1f);

            float length = GetAnimationClipLength(anim, barbirTapAnimation[randomIndex]);
            yield return new WaitForSeconds(length);

            PlayCrossFadeAnimaion(idleAnimation, 0.2f);

            yield return new WaitForSeconds(2f);
            StartAnimationSequence = AnimSequence();
            StartCoroutine(StartAnimationSequence);
        }



        bool isOnCustomizationScreen = false;
        public void CustomizationScreenOpened()
        {
            isOnCustomizationScreen = true;
            StopCoroutines("CustomizationScreenOpened");
            PlayCrossFadeAnimaion(idleAnimation, 0.2f);
        }


        public void CustomizationScreenClosed(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            isOnCustomizationScreen = false;
            StopCoroutines("CustomizationScreenClosed");

            StartCoroutine(CustomizationScreenClosedCoroutine(itemsEnum));
        }
        IEnumerator CustomizationScreenClosedCoroutine(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            yield return new WaitForSeconds(0.2f);

            if (itemsEnum == BFDConstants.CustomizableItemsEnum.Hat && UnityEngine.Random.value > .5f)
            {
                PlayCrossFadeAnimaion(lookingHatAnimation, 0.2f);

                float animLength = GetAnimationClipLength(anim, lookingHatAnimation);
                yield return new WaitForSeconds(animLength);
            }
            else
            {
                int randomIndex = GetRandomIndex(barbirFeedbackAnimation.Count, ref lastIndex_barbieFeedbackAnimation);
                PlayCrossFadeAnimaion(barbirFeedbackAnimation[randomIndex], 0.2f);

                float length = GetAnimationClipLength(anim, barbirFeedbackAnimation[randomIndex]);
                yield return new WaitForSeconds(length);
            }



            PlayCrossFadeAnimaion(idleAnimation, 0.2f);

            yield return new WaitForSeconds(2f);
            StartAnimationSequence = AnimSequence();
            StartCoroutine(StartAnimationSequence);
        }

        public void RandomDressEquipped()
        {
            CustomizationScreenOpened();
            CustomizationScreenClosed(BFDConstants.CustomizableItemsEnum.Top);
        }

        int GetRandomIndex(int totalCount, ref int lastIndex)
        {
            List<int> availableIndex = new List<int>();
            for (int i = 0; i < totalCount; i++)
            {
                if (i != lastIndex)
                {
                    availableIndex.Add(i);
                }
            }
            int randomIndex = UnityEngine.Random.Range(0, availableIndex.Count);
            lastIndex = availableIndex[randomIndex];
            return availableIndex[randomIndex];
        }



        public void StartPhotoStudioPoseAnimation()
        {
            StopCoroutines("StartPhotoStudioPoseAnimation");

            PhotoStudioPoseAnimationCoroutine = PSPAnimationCoroutine();
            StartCoroutine(PhotoStudioPoseAnimationCoroutine);
        }

        IEnumerator PhotoStudioPoseAnimationCoroutine;
        IEnumerator PSPAnimationCoroutine()
        {
            while (true)
            {
                int randomIndex = GetRandomIndex(barbiePhotoStudioPoseAnimation.Count, ref lastIndex_barbiePhotoStudioPoseAnimation);
                PlayCrossFadeAnimaion(barbiePhotoStudioPoseAnimation[randomIndex], 0.2f);
                float waitTime = UnityEngine.Random.Range(4f, 8f);
                yield return new WaitForSeconds(waitTime);
            }
        }

        void PlayCrossFadeAnimaion(string animName, float transitionTime)
        {
            anim.CrossFadeInFixedTime(animName, transitionTime);
        }
        void StopCoroutines(string id)
        {
            print("not hatStopping coroutines for: " + id);
            StopAllCoroutines();
        }

        public static float GetAnimationClipLength(Animator animator, string clipName)
        {
            if (animator == null || animator.runtimeAnimatorController == null)
                return 0.5f;

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == clipName)
                {
                    return clip.length;
                }
            }

            Debug.LogWarning($"Clip '{clipName}' not found in Animator '{animator.name}'.");
            return -1f;
        }




    }
}
