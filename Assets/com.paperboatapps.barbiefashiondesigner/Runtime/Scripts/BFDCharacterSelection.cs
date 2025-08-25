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

        //[Space]
        // [SerializeField] private float minTime = 0.5f;//To chnage the animation
        // [SerializeField] private float maxTime = 1.5f;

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
            if (BFDCharacter.Instance != null)
            {
                Destroy(BFDCharacter.Instance.gameObject);
                BFDCharacter.Instance = null;
            }

            if (!isStatic)
            {
                for (int i = 0; i < barbieAnimators.Length; i++)
                    StartCoroutine(PlayBarbieAnimation(i));
            }
        }

        #region Scene 1 : Select Ethnicity

        //Ethnicity 
        public void SelectEthnicity(int index)
        {
            BFDConstants.CURRENT_ETHNICITY = (BFDConstants.Ethnicity)index;
            StartCoroutine(BlockScreenAndCloseCurtains());
            BFDPopupBarbie.Instance.EthnicitySelected();//Popup barbie animation
            StartCoroutine(LoadScene(BFDConstants.Scene_BodyType, .7f));
        }

        //Scrapbook 
        public void LoadScene_Scrapbook()
        {
            StartCoroutine(LoadScene_ScrapbookCoroutine());
        }
        IEnumerator LoadScene_ScrapbookCoroutine()
        {
            BFDScreenBlocker.instance.ActivateScreenBlocker(true);
            yield return new WaitForSeconds(0.2f);//Button animation
            BFDCurtains.Instance.CloseCurtains();
            StartCoroutine(LoadScene(BFDConstants.Scene_ScrapBook, .5f));//.5sec for curtains to close
        }


        public void LoadScene_BackToHome()
        {
            //StartCoroutine(LoadScene(BFDConstants.Scene_Home, .25f));
        }

        #endregion


        #region Scene 2 : Select Body Type

        public void LoadScene_Ethnicity()//Back to Ethnicity selection scene from body type selection
        {
            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, .7f));
        }

        public void SelectBodyType(int index)
        {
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

        #endregion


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
