using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;


namespace BarbieFashionDesigner
{
    public class BFDCharacterSelection : MonoBehaviour
    {
        public static BFDCharacterSelection Instance { get; private set; }

        [Inject] private BFDScreenBlocker _screenBlocker;
        [Inject] private BFDCurtains _curtains;
        [Inject] private BFDPopupBarbie _popupBarbie;

        private BFDScreenBlocker ScreenBlocker => _screenBlocker != null ? _screenBlocker : BFDScreenBlocker.instance;
        private BFDCurtains Curtains => _curtains != null ? _curtains : BFDCurtains.Instance;
        private BFDPopupBarbie PopupBarbie => _popupBarbie != null ? _popupBarbie : BFDPopupBarbie.Instance;

        [SerializeField] private Animator[] barbieAnimators;
        [SerializeField] private float[] animChangeTime;
        [SerializeField] private int[] totalAnimations;
        public int[] barbieAnimIndex;

        [Space]
        [SerializeField] private float transitionTime = 0.2f;

        [Space]
        [SerializeField] private string selection_Animation = "FinalSelection";
        [SerializeField] private ParticleSystem selection_Particles;

        [Header("Testing Variables")]
        public BFDConstants.Ethnicity testEthnicity;//Turn on testing in BFDGameDataSO to use this
        public bool isStatic = false;

        private void Awake()
        {
#if UNITY_EDITOR
            if (BFDConstants.isTestingMode)
            {
                BFDConstants.CURRENT_ETHNICITY = testEthnicity;
            }
            Application.targetFrameRate = 60;
#endif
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

            Invoke(nameof(PopupBarbie_IntroDialogue), BFDGameConfig.Instance.Timing.popupBarbieDelay);
        }

        void PopupBarbie_IntroDialogue()
        {
            PopupBarbie.PlayPopupAnimation_WithAudio(VO_Enum.WhomeDoYouWantToStyleChooseOne, false);
        }

        public void LoadScene_Ethnicity()//Back to Ethnicity selection scene from body type selection
        {
            BFDEthnicitySelection.callSubGameExitEvent = true;
            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, BFDGameConfig.Instance.Timing.curtainCloseDelay));
        }

        //<---------------------------------------
        // Body Type Selection
        //<---------------------------------------
        public void SelectBodyType(int index)
        {

            PlaySelectionParticles(index);
            BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.bodyTypeSelected);
            PopupBarbie.PlayPopupAnimation_WithAudio(VO_Enum.GoodJob, false);

            BFDConstants.CURRENT_BODY_TYPE = (BFDConstants.BodyType)index;

            ScreenBlocker.ActivateScreenBlocker(true);
            StartCoroutine(BarbieClicked(index));
        }

        IEnumerator BarbieClicked(int barbieIndex)//Body type selection scene
        {
            canPlayAnimation = false;
            barbieAnimators[barbieIndex].CrossFadeInFixedTime(selection_Animation, 0.2f);

            yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.bodyTypeSelectAnimWait);//waiting for barbie animation to finish

            //Get animation length
            // float animLength = GetAnimLength(selection_Animation, barbieIndex);
            // print("Animation Length: " + barbieIndex + " || " + animLength);
            // yield return new WaitForSeconds(animLength);
            Curtains.CloseCurtains();
            StartCoroutine(LoadScene(BFDConstants.Scene_GamePlayMain, BFDGameConfig.Instance.Timing.curtainCloseDelay));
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

        void PlaySelectionParticles(int index)
        {
            if (selection_Particles != null)
            {
                float x = barbieAnimators[index].transform.position.x;
                Vector3 myPos = selection_Particles.transform.position;
                myPos.x = x;
                selection_Particles.transform.position = myPos;
                selection_Particles.Play();
            }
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
            ScreenBlocker.ActivateScreenBlocker(true);
            yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.screenBlockerWait);//Button animation
            Curtains.CloseCurtains();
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
