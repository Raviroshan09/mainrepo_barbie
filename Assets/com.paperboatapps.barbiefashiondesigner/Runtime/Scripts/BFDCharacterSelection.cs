using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace BarbieFashionDesinger
{
    public class BFDCharacterSelection : MonoBehaviour
    {
        public static BFDCharacterSelection Instance { get; private set; }

        [SerializeField] private Animator[] barbieAnimators;
        [SerializeField] private float[] animChangeTime;

        //[Space]
        // [SerializeField] private float minTime = 0.5f;//To chnage the animation
        // [SerializeField] private float maxTime = 1.5f;

        [Space]
        [SerializeField] private float transitionTime = 0.2f;


        public int[] barbieAnimIndex;

        [Space]
        [SerializeField] private string selection_Animation = "FinalSelection";


        [Header("Testing Variables")]
        public BFDConstants.Ethnicity testEthnicity;
        public bool isStatic = false;



        //[SerializeField] private CharacterSO[] characterSO;

        private void Awake()
        {
#if UNITY_EDITOR
            BFDConstants.CURRENT_ETHNICITY = testEthnicity;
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

        public void SelectEthnicity(int index)
        {
            BFDScreenBlocker.instance.ActivateScreenBlocker(true);
            BFDConstants.CURRENT_ETHNICITY = (BFDConstants.Ethnicity)index;

            BFDPopupBarbie.Instance.EthnicitySelected();

            Invoke(nameof(LoadScene_BodyType), 1f);
        }


        public void SelectBodyType(int index)
        {
            BFDScreenBlocker.instance.ActivateScreenBlocker(true);

            BFDConstants.CURRENT_BODY_TYPE = (BFDConstants.BodyType)index;
            StartCoroutine(BarbieClicked(index));
        }

        IEnumerator BarbieClicked(int barbieIndex)//Body type selection scene
        {
            canPlayAnimation = false;
            barbieAnimators[barbieIndex].CrossFadeInFixedTime(selection_Animation, 0.2f);

            yield return new WaitForSeconds(1.5f);

            //Get animation length
            // float animLength = GetAnimLength(selection_Animation, barbieIndex);
            // print("Animation Length: " + barbieIndex + " || " + animLength);
            // yield return new WaitForSeconds(animLength);

            LoadScene_GamePlay();
        }





        bool canPlayAnimation = true;
        public void PlayAnimation(Animator anim, string animName)
        {
            if (!canPlayAnimation)
                return;
            anim.CrossFadeInFixedTime(animName, transitionTime);
        }

        public void LoadScene_Ethnicity()
        {
            BFDScreenBlocker.instance.ActivateScreenBlocker(true);
            StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, .5f));
        }
        void LoadScene_BodyType()
        {
            BFDScreenBlocker.instance.ActivateScreenBlocker(true);
            StartCoroutine(LoadScene(BFDConstants.Scene_BodyType, .5f));
        }
        void LoadScene_GamePlay()
        {
            BFDScreenBlocker.instance.ActivateScreenBlocker(true);
            StartCoroutine(LoadScene(BFDConstants.Scene_GamePlayMain, .5f));
        }

        public void LoadScene_Scrapbook()
        {
            BFDScreenBlocker.instance.ActivateScreenBlocker(true);
            StartCoroutine(LoadScene(BFDConstants.Scene_ScrapBook, .5f));
        }

        public void LoadScene_BackToHome()
        {
            BFDScreenBlocker.instance.ActivateScreenBlocker(true);
            SceneManager.LoadScene(BFDConstants.Scene_Home);
        }


        //Generic function to increase counter 
        void IncreaseCounter(ref int counter, int maxValue)
        {
            counter++;
            if (counter > maxValue)
            {
                counter = 0;
            }
        }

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

        IEnumerator PlayBarbieAnimation(int index)
        {
            PlayAnimation(barbieAnimators[index], "Pose" + barbieAnimIndex[index]);

            //Get total number of animation in this animator
            int totalAnimations = barbieAnimators[index].runtimeAnimatorController.animationClips.Length;

            print("Animation :" + barbieAnimIndex[index] + " || " + totalAnimations);

            IncreaseCounter(ref barbieAnimIndex[index], totalAnimations - 2);

            //yield return new WaitForSeconds(Random.Range(minTime, maxTime));
            yield return new WaitForSeconds(animChangeTime[index]);
            StartCoroutine(PlayBarbieAnimation(index));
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
            UnityEngine.SceneManagement.SceneManager.LoadScene("AnimationShowcase");
        }

    }
}
