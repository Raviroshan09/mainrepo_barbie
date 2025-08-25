using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace BarbieFashionDesigner
{
    public class BFDCharacterSelection : MonoBehaviour
    {
        public static BFDCharacterSelection Instance { get; private set; }

        [SerializeField] private Animator[] barbieAnimators;
        [SerializeField] private float[] animChangeTime;
        [SerializeField] private int[] totalAnimations;
        public int[] barbieAnimIndex;

        [Space]
        [SerializeField] private float transitionTime = 0.2f;

        [Space]
        [SerializeField] private string selection_Animation = "FinalSelection";

        [Header("Testing Variables")]
        public bool isTestingOn = false;
        public BFDConstants.Ethnicity testEthnicity;
        public bool isStatic = false;

        private void Awake()
        {
#if UNITY_EDITOR
            if (isTestingOn)
            {
                BFDConstants.CURRENT_ETHNICITY = testEthnicity;
            }
#endif
            Application.targetFrameRate = 60;
            if (Instance == null)
            {
                Instance = this;
            }

            barbieAnimIndex = new int[barbieAnimators.Length];
        }

        void Start()
        {
            if (!isStatic)
            {
                for (int i = 0; i < barbieAnimators.Length; i++)
                    StartCoroutine(PlayBarbieAnimation(i));
            }

            Invoke(nameof(PopupBarbie_IntroDialogue), 0.5f);
        }

        void PopupBarbie_IntroDialogue()
        {
            BFDPopupBarbie.Instance.PlayAnimation_VO_Enum(VO_Enum.WhomeDoYouWantToStyleChooseOne, false);
            BFDVOManager.instance.Play_VoiceOver(VO_Enum.WhomeDoYouWantToStyleChooseOne);
        }

        public void LoadScene_Ethnicity()//Back to Ethnicity selection scene from body type selection
        {
            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, .7f));
        }

        //<---------------------------------------
        // Body Type Selection
        //<---------------------------------------
        public void SelectBodyType(int index)
        {
            BFDPopupBarbie.Instance.PlayAnimation_VO_Enum(VO_Enum.GoodJob, false);
            BFDVOManager.instance.Play_VoiceOver(VO_Enum.GoodJob);

            BFDConstants.CURRENT_BODY_TYPE = (BFDConstants.BodyType)index;

            BFDScreenBlocker.instance.ActivateScreenBlocker(true);
            StartCoroutine(BarbieClicked(index));
        }

        IEnumerator BarbieClicked(int barbieIndex)//Body type selection scene
        {
            canPlayAnimation = false;
            barbieAnimators[barbieIndex].CrossFadeInFixedTime(selection_Animation, 0.2f);

            yield return new WaitForSeconds(1.5f);//waiting for barbie animation to finish

            //Get animation length
            // float animLength = GetAnimLength(selection_Animation, barbieIndex);
            // print("Animation Length: " + barbieIndex + " || " + animLength);
            // yield return new WaitForSeconds(animLength);
            BFDCurtains.Instance.CloseCurtains();
            StartCoroutine(LoadScene(BFDConstants.Scene_GamePlayMain, .7f));
        }

        IEnumerator PlayBarbieAnimation(int index)
        {
            PlayAnimation(barbieAnimators[index], "Pose" + barbieAnimIndex[index]);

            //Get total number of animation in this animator
            //int totalAnimations = barbieAnimators[index].runtimeAnimatorController.animationClips.Length;

            print("Animation :" + barbieAnimIndex[index] + " || " + totalAnimations);

            IncreaseCounter(ref barbieAnimIndex[index], totalAnimations[index]);

            //yield return new WaitForSeconds(Random.Range(minTime, maxTime));
            yield return new WaitForSeconds(animChangeTime[index]);
            StartCoroutine(PlayBarbieAnimation(index));
        }



        #region Helper Functions

        float GetAnimLength(string clipName, int barbieIndex)
        {
            var animator = barbieAnimators[barbieIndex];
            var clips = animator.runtimeAnimatorController.animationClips;

            foreach (var clip in clips)
            {
                if (clip.name == clipName)
                {
                    return clip.length;
                }
            }

            Debug.LogWarning($"Animation clip '{clipName}' not found.");
            return 0f;
        }

        bool canPlayAnimation = true;
        public void PlayAnimation(Animator anim, string animName)
        {
            if (!canPlayAnimation)
                return;
            anim.CrossFadeInFixedTime(animName, transitionTime);
        }

        IEnumerator BlockScreenAndCloseCurtains()
        {
            BFDScreenBlocker.instance.ActivateScreenBlocker(true);
            yield return new WaitForSeconds(0.2f);//Button animation
            BFDCurtains.Instance.CloseCurtains();
        }

        IEnumerator LoadScene(string sceneName, float delay = 0)
        {
            yield return new WaitForSeconds(delay);
            SceneManager.LoadScene(sceneName);
        }

        public void ChangeAnimSequenceScene()
        {
            // This function is called when the user clicks on the "Change Animation Sequence" button
            // It loads the CharacterAnimatorSequence scene
            SceneManager.LoadScene("AnimationShowcase");
        }

        void IncreaseCounter(ref int counter, int maxValue)
        {
            counter++;
            if (counter >= maxValue)
            {
                counter = 0;
            }
        }

        #endregion

    }
}
