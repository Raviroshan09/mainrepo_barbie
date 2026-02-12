using System.Collections;
using System.Collections.Generic;
using pblib;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;

namespace BarbieFashionDesigner
{
    public class BFDEthnicitySelection : MonoBehaviour
    {
        public static BFDEthnicitySelection Instance { get; private set; }

        [Inject] private BFDScreenBlocker _screenBlocker;
        [Inject] private BFDCurtains _curtains;
        [Inject] private BFDPopupBarbie _popupBarbie;
        [Inject] private BFDCharacterProvider _characterProvider;

        private BFDScreenBlocker ScreenBlocker => _screenBlocker != null ? _screenBlocker : BFDScreenBlocker.instance;
        private BFDCurtains Curtains => _curtains != null ? _curtains : BFDCurtains.Instance;
        private BFDPopupBarbie PopupBarbie => _popupBarbie != null ? _popupBarbie : BFDPopupBarbie.Instance;

        [SerializeField] private Animator[] barbiesAnim;
        [SerializeField] private GameObject[] selection_Particles;

        void Awake()
        {
#if UNITY_EDITOR
            Application.targetFrameRate = 60;
#endif
            if (Instance == null)
            {
                Instance = this;
            }
            Event_GameSelected();

            if (callSubGameExitEvent)
            {
                callSubGameExitEvent = false;
                Event_SubGameExited(BFDConstants.CURRENT_ETHNICITY.ToString());
            }
        }

        void Start()
        {
#pragma warning disable CS0612 // Cleanup character via both DI provider and Instance fallback
            if (BFDCharacter.Instance != null)
            {
                BFDCharacter.Instance.DestroyCharacter();
                BFDCharacter.Instance = null;
            }
            _characterProvider?.ClearCharacter();
#pragma warning restore CS0612
            Invoke(nameof(PlayIdleAnimationWithOffset), BFDGameConfig.Instance.Timing.idleAnimOffset);
            Invoke(nameof(PopupBarbieWelcome), BFDGameConfig.Instance.Timing.popupBarbieDelay);
        }
        void PopupBarbieWelcome()
        {
            PopupBarbie.PlayPopupAnimation_WithAudio(VO_Enum.WelcomeToBFDPickYourFavorite, false);
        }
        void PlayIdleAnimationWithOffset()
        {
            for (int i = 0; i < barbiesAnim.Length; i++)
            {
                print("Playing Idle with offset");
                barbiesAnim[i].Play("Idle", 0, Random.Range(0f, .9f));
            }
        }

        //<---------------------------------------
        // Ethnicity Selection
        //<---------------------------------------
        public void SelectEthnicity(int index)
        {
            BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.barbieTileClick);

            selection_Particles[index].SetActive(true);
            StartCoroutine(SelectEthnicity_IEnum(index));
        }

        IEnumerator SelectEthnicity_IEnum(int index)
        {
            ScreenBlocker.ActivateScreenBlocker(true);

            PopupBarbie.PlayPopupAnimation_WithAudio(VO_Enum.GreatChoice, false);

            BFDConstants.CURRENT_ETHNICITY = (BFDConstants.Ethnicity)index;

            Event_SubGameSelected(BFDConstants.CURRENT_ETHNICITY.ToString());

            yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.ethnicitySelectWait);//Button animation
            Curtains.CloseCurtains();

            StartCoroutine(LoadScene(BFDConstants.Scene_BodyType, BFDGameConfig.Instance.Timing.curtainCloseDelay));

        }


        //Scrapbook 
        public void LoadScene_Scrapbook()
        {
            StartCoroutine(LoadScene_ScrapbookCoroutine());
        }
        IEnumerator LoadScene_ScrapbookCoroutine()
        {
            ScreenBlocker.ActivateScreenBlocker(true);
            yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.screenBlockerWait);//Button animation
            Curtains.CloseCurtains();
            StartCoroutine(LoadScene(BFDConstants.Scene_ScrapBook, BFDGameConfig.Instance.Timing.exitGameCurtainWait));//wait for curtains to close
        }



        public void LoadScene_BackToHome()
        {
#if !KIDDOPIA
            //StartCoroutine(LoadScene(BFDConstants.Scene_Home, .5f));
#elif KIDDOPIA

            Event_GameExited();

            ScreenBlocker.ActivateScreenBlocker(true);

            Curtains.CloseCurtains();

#pragma warning disable CS0612 // Kiddopia exit cleanup — must access Instance directly
            if (BFDVOManager.instance != null)
            {
                Destroy(BFDVOManager.instance.gameObject);
                BFDVOManager.instance = null;
            }

            if (BFDSoundManager.Instance != null)
            {
                Destroy(BFDSoundManager.Instance.gameObject);
                BFDSoundManager.Instance = null;

            }
            if (BFDImageProvider.Instance != null)
            {
                Destroy(BFDImageProvider.Instance.gameObject);
                BFDImageProvider.Instance = null;

            }
#pragma warning restore CS0612

            StartCoroutine(ExitGame_Main());
#endif
        }


        IEnumerator ExitGame_Main()
        {
            yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.exitGameCurtainWait);//close curtains

            PBAssetBundleManager._Instance.UnloadAllBundlesForGame("BarbieFashionDesigner");
            PBSceneManager.Instance.PopSceneWithTransition();

            Resources.UnloadUnusedAssets();
        }




        IEnumerator LoadScene(string sceneName, float delay = 0)
        {
            yield return new WaitForSeconds(delay);
            SceneManager.LoadScene(sceneName);
        }


        static bool isGameSelectedEventCalled = false;
        void Event_GameSelected()
        {
            if (PBAnalytics.Instance == null)
            {
                print("PBAnalytics Instance is null. ");
                return;
            }

            if (!isGameSelectedEventCalled)
            {
                isGameSelectedEventCalled = true;

                print("Analytic Event : Game Selected - BarbieFashionDesigner");
                PBAnalytics.Instance.TrackEventWithProps(PBAnalytics.GAME_SELECTED_EVENT, new Dictionary<string, string> { { PBAnalytics.GAME_PROP_KEY, "BarbieFashionDesigner" } });
            }
        }
        void Event_GameExited()
        {
            if (PBAnalytics.Instance == null)
            {
                print("PBAnalytics Instance is null. ");
                return;
            }

            print("Analytic Event : Game Exited - BarbieFashionDesigner");
            PBAnalytics.Instance.TrackEventWithProps(PBAnalytics.GAME_EXITED_EVENT, new Dictionary<string, string> { { PBAnalytics.GAME_PROP_KEY, "BarbieFashionDesigner" } });
        }

        void Event_SubGameSelected(string subGameName)
        {
            if (PBAnalytics.Instance == null)
            {
                print("PBAnalytics Instance is null. ");
                return;
            }

            print("Analytic Event : Sub Game Selected - " + subGameName);
            PBAnalytics.Instance.TrackEventWithProps(PBAnalytics.SUB_GAME_SELECTED_EVENT, new Dictionary<string, string> { { PBAnalytics.SUB_GAME_PROP_KEY, subGameName }, { PBAnalytics.GAME_PROP_KEY, "BarbieFashionDesigner" } });
        }

        public static bool callSubGameExitEvent = false;

        void Event_SubGameExited(string subGameName)
        {
            if (PBAnalytics.Instance == null)
            {
                print("PBAnalytics Instance is null. ");
                return;
            }

            print("Analytic Event : Sub Game Exited - " + subGameName);
            PBAnalytics.Instance.TrackEventWithProps(PBAnalytics.SUB_GAME_EXITED_EVENT, new Dictionary<string, string> { { PBAnalytics.SUB_GAME_PROP_KEY, subGameName }, { PBAnalytics.GAME_PROP_KEY, "BarbieFashionDesigner" } });
        }
    }
}
