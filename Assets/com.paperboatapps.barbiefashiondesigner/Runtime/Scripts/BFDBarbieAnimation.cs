using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.SceneManagement;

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
        public string hatWearAnimation = "original_outfit_bounce";
        public string shoeBounceAnimation = "shoes_bounce";
        public bool introAnimSequence_loop = true;

        public List<AnimationClipData> introAnimSequenceData = new List<AnimationClipData>();

        public List<string> barbirTapAnimation = new List<string>();
        public int lastIndex_barbirTapAnimation = -1;

        public List<string> barbirFeedbackAnimation = new List<string>();
        public int lastIndex_barbieFeedbackAnimation = -1;

        public List<string> barbiePhotoStudioPoseAnimation = new List<string>();
        public List<string> barbiePhotoStudioPoseAnimation_Actual = new List<string>();//will create this on runtime, as long frocks will not have some poses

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

        void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }



        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void Update()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.B))
            {
                //GetComponent<CharacterAnimatorSequence>().PlayNextAnimation();
                PlayBounceTest();
            }
            if (Input.GetKeyDown(KeyCode.A))
            {
                //ChangePoseSequence();
                PlayFeedbackAnim_Sequence();
            }
#endif
        }

        public void StartGameplayAnimation()
        {
            //print("Animation: StartGameplayAnimation >>-------------------------");
            GetComponent<BFDCharacter>().GetBFDBarbieAppearance().SetShadowOpcity(1f);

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
            //print("Animation:Starting");
            yield return new WaitForSeconds(.3f);
            //print("Animation:Starting2");

            for (int i = 0; i < introAnimSequenceData.Count; i++)
            {
                //print("Animation: Intro Animation Sequence >> " + introAnimSequenceData[i].name);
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
            //print("Animation: Barbie Clicked ");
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
            StopCoroutines("Animation:CustomizationScreenOpened");
            PlayCrossFadeAnimaion(idleAnimation, 0.2f);
        }


        public void CustomizationScreenClosed(BFDConstants.CustomizableItemsEnum itemsEnum)
        {
            isOnCustomizationScreen = false;
            StopCoroutines("Animation:CustomizationScreenClosed");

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
            //print("Animation: RandomDressEquipped >>-------------------------");
            CustomizationScreenOpened();
            CustomizationScreenClosed(BFDConstants.CustomizableItemsEnum.Top);
        }

        int GetRandomIndex(int totalCount, ref int lastIndex)
        {
            if (totalCount <= 0) return -1;
            if (totalCount == 1) { lastIndex = 0; return 0; }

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
            GetComponent<BFDCharacter>().GetBFDBarbieAppearance().SetShadowOpcity(0.5f);
            StopCoroutines("Animation:StartPhotoStudioPoseAnimation>>-------------------------");

            PhotoStudioPoseAnimationCoroutine = PSPAnimationCoroutine();
            StartCoroutine(PhotoStudioPoseAnimationCoroutine);
        }

        IEnumerator PhotoStudioPoseAnimationCoroutine;
        IEnumerator PSPAnimationCoroutine()
        {
            if (barbiePhotoStudioPoseAnimation_Actual.Count == 0)
            {
                for (int i = 0; i < barbiePhotoStudioPoseAnimation.Count; i++)
                {
                    if (GetComponentInParent<BFDCharacter>()?.isLongFrock == true)
                    {
                        String animName = barbiePhotoStudioPoseAnimation[i];
                        if (!animName.Contains("original_pose0") && !animName.Contains("curvy_pose0") && !animName.Contains("curvy_pose1"))
                        {
                            barbiePhotoStudioPoseAnimation_Actual.Add(barbiePhotoStudioPoseAnimation[i]);
                        }
                    }
                    else
                    {
                        barbiePhotoStudioPoseAnimation_Actual.Add(barbiePhotoStudioPoseAnimation[i]);
                    }
                }
            }

            if (barbiePhotoStudioPoseAnimation_Actual.Count == 0) yield break;

            while (true)
            {
                int randomIndex = GetRandomIndex(barbiePhotoStudioPoseAnimation_Actual.Count, ref lastIndex_barbiePhotoStudioPoseAnimation);
                PlayCrossFadeAnimaion(barbiePhotoStudioPoseAnimation_Actual[randomIndex], 0.2f);
                float waitTime = UnityEngine.Random.Range(4f, 8f);
                yield return new WaitForSeconds(waitTime);
            }
        }
        //Testing
        int poseIndex = 0;
        void ChangePoseSequence()
        {
            StopCoroutine(PhotoStudioPoseAnimationCoroutine);
            PlayCrossFadeAnimaion(barbiePhotoStudioPoseAnimation_Actual[poseIndex], 0.2f);
            poseIndex++;
            if (poseIndex >= barbiePhotoStudioPoseAnimation_Actual.Count) poseIndex = 0;
        }

        void PlayCrossFadeAnimaion(string animName, float transitionTime)
        {
            anim.CrossFadeInFixedTime(animName, transitionTime);
        }
        void StopCoroutines(string id)
        {
            //print("Animation: Stopping coroutines for: " + id);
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


        private void OnSceneLoaded(Scene arg0, LoadSceneMode arg1)
        {
            barbiePhotoStudioPoseAnimation_Actual.Clear();
        }

        public void PlayTopBounceAnimation() { PlayBounceAnimation(hatWearAnimation); }
        public void PlayShoeBounceAnimation() { PlayBounceAnimation(shoeBounceAnimation, 0); }


        void PlayBounceAnimation(string animName, float transitionTime = 0.1f)
        {
            if (Time.timeSinceLevelLoad < .5f) return;
            //print("Animation: PlayBounceAnimation >>-------------------------");
            //if (isOnCustomizationScreen) return;
            StopAllCoroutines();
            CancelInvoke();
            PlayCrossFadeAnimaion(animName, transitionTime);
            // float animLength = GetAnimationClipLength(anim, hatWearAnimation);
            // Invoke(nameof(StartGameplayAnimation), animLength + 0.1f);

        }
        void PlayBounceTest()
        {
            // StopAllCoroutines();
            // CancelInvoke();
            // print("Animation: PlayBounceTest >>-------------------------");
            // anim.CrossFadeInFixedTime("bounceTest", 0);

        }

        public int testIndex = 0;
        void PlayFeedbackAnim_Sequence()
        {
            PlayCrossFadeAnimaion(barbirFeedbackAnimation[testIndex], 0f);
        }
    }
}
