using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;

namespace BarbieFashionDesigner
{
    public enum TutorialType
    {
        none,
        ClickOnTop,
        ClickOnColorPellet,
        ClickOnPattern,
        ClickOnChangeBGInStudio,
        DontForgotToSave_Studio,
        ClickOnRandomOutfit,//Second launch
    }


    public class BFDTutorialManager : MonoBehaviour
    {
        [System.Obsolete("Phase 6: Use [Inject] BFDTutorialManager via VContainer. Instance retained for fallback only.")]
        public static BFDTutorialManager Instance { get; private set; }

        private BFDStudioManager _studioManager; // No [Inject]: BFDStudioManager only in StudioScope, TutorialManager is cross-scope
        [Inject] private IBFDGameState _gameState;

#pragma warning disable CS0612 // Suppress obsolete warning for dual-access fallback
        private BFDStudioManager StudioManager => _studioManager != null ? _studioManager : BFDStudioManager.Instance;
        private IBFDGameState GameState => _gameState ?? BFDGameState.Instance;
#pragma warning restore CS0612

        [SerializedDictionary("Tut Enum", "Tut Obj")]
        public SerializedDictionary<TutorialType, BFDTutorial_Identity> tutorialDictionary;

        //Tutorial static variables
        public static int colorPelletTutorialIndex = 2;
        public static int patternPelletTutorialIndex = 4;


#pragma warning disable CS0612 // Singleton self-assignment
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
#pragma warning restore CS0612

            // Gameplay event subscriptions for tutorial triggers
            BFDGameEvents.OnCustomizationOpened += HandleCustomizationOpened;
            BFDGameEvents.OnStudioEntered += HandleStudioEntered;
            BFDGameEvents.OnRandomOutfitUsed += HandleRandomOutfitUsed;
        }

        void OnDestroy()
        {
            BFDGameEvents.OnCustomizationOpened -= HandleCustomizationOpened;
            BFDGameEvents.OnStudioEntered -= HandleStudioEntered;
            BFDGameEvents.OnRandomOutfitUsed -= HandleRandomOutfitUsed;
        }

        // Called via event when customization panel opens for an item
        void HandleCustomizationOpened(BFDConstants.CustomizableItemsEnum item)
        {
            // Tutorial logic is still driven by BFDUIManager via ShowCustomizePanel
            // which calls ShowColorPelleteTutorial/ShowPatternPelleteTutorial directly.
            // This handler is for future use / extensibility.
        }

        void HandleStudioEntered()
        {
            // Studio tutorial is driven by BFDStudioManager.Start() via Invoke chains.
            // This handler is for future use / extensibility.
        }

        void HandleRandomOutfitUsed()
        {
            // Random outfit tutorial is driven by BFDGameManager.Start() via Invoke chains.
            // This handler is for future use / extensibility.
        }

        void Start()
        {
            //Invoke(nameof(ShowTutorial_ClickOnTop), 2f);
        }

        //Tutorial 1
        public void ShowTutorial_ClickOnTops()
        {
            if (GameState.IsFreeUser) return;

            bool isShown = BFDPlayerPrefManager.Get_IsTutorialShown(BFDPlayerPrefManager.pref_ClickOnTop);
            if (!isShown)
            {
                BFDPlayerPrefManager.Set_IsTutorialShown_True(BFDPlayerPrefManager.pref_ClickOnTop);
                ShowTutorial(TutorialType.ClickOnTop);
            }
        }

        //Tutorial 2
        public void ShowTutorial_ClickOnColorPellet(RectTransform targetUI)
        {
            if (GameState.IsFreeUser) return;

            bool isShown = BFDPlayerPrefManager.Get_IsTutorialShown(BFDPlayerPrefManager.pref_ClickOnColorPellet);
            if (!isShown)
            {
                BFDPlayerPrefManager.Set_IsTutorialShown_True(BFDPlayerPrefManager.pref_ClickOnColorPellet);

                //Set target object for tutorial, as it is dynamic
                BFDTutorial_Identity tutorial_Identity = GetTutorialVisuals(TutorialType.ClickOnColorPellet);
                tutorial_Identity.SetTargetObject(targetUI.gameObject);

                ShowTutorial(TutorialType.ClickOnColorPellet);
                BFDGameEvents.RaiseVO(VO_Enum.NowPickTheColorYouLikeMost);
            }
        }

        //Tutorial 3
        public void ShowTutorial_ClickOnPattern(RectTransform targetUI)
        {
            if (GameState.IsFreeUser) return;

            bool isShown = BFDPlayerPrefManager.Get_IsTutorialShown(BFDPlayerPrefManager.pref_ClickOnPattern);
            if (!isShown)
            {
                BFDPlayerPrefManager.Set_IsTutorialShown_True(BFDPlayerPrefManager.pref_ClickOnPattern);

                //Set target object for tutorial, as it is dynamic
                BFDTutorial_Identity tutorial_Identity = GetTutorialVisuals(TutorialType.ClickOnPattern);
                tutorial_Identity.SetTargetObject(targetUI.gameObject);

                ShowTutorial(TutorialType.ClickOnPattern);
                BFDGameEvents.RaiseVO(VO_Enum.PlayWithPatternsPickTheCutest);
            }
        }


        //Tutorial 4
        public void ShowTutorial_ChangeBG()
        {
            if (GameState.IsFreeUser) return;

            bool isShown = BFDPlayerPrefManager.Get_IsTutorialShown(BFDPlayerPrefManager.pref_ClickOnChangeBGInStudio);
            if (!isShown)
            {
                BFDPlayerPrefManager.Set_IsTutorialShown_True(BFDPlayerPrefManager.pref_ClickOnChangeBGInStudio);

                StudioManager.bgSwapButtonAnim.Play();

                ShowTutorial(TutorialType.ClickOnChangeBGInStudio);
                BFDGameEvents.RaiseVO(VO_Enum.HmmLetsChangeTheBGPickNewOne);
            }
        }

        //Tutorial 5 is in studio manager

        //Tutorial 6
        public void ShowTutorial_ClickOnRandomOutfit()
        {
            if (GameState.IsFreeUser) return;

            if (BFDPlayerPrefManager.GetLaunchCount() < 2)
            {
                return;
            }
            bool isShown = BFDPlayerPrefManager.Get_IsTutorialShown(BFDPlayerPrefManager.pref_ClickOnRandomOutfit);
            if (!isShown)
            {
                BFDPlayerPrefManager.Set_IsTutorialShown_True(BFDPlayerPrefManager.pref_ClickOnRandomOutfit);
                ShowTutorial(TutorialType.ClickOnRandomOutfit);
                BFDGameEvents.RaiseVO(VO_Enum.OooLetsTrySomethingFunTapTap);
            }
        }

        #region  Helper function

        void ShowTutorial(TutorialType _tutType)
        {
            BFDTutorial_Identity tutObj = GetTutorialVisuals(_tutType);

            if (tutObj != null)
            {
                tutObj.ShowTutorial(true);
            }
            else
            {
                Debug.LogError("Tutorial Type: " + _tutType + " not found in dictionary");
            }
        }

        BFDTutorial_Identity GetTutorialVisuals(TutorialType _tutType)
        {
            if (tutorialDictionary.TryGetValue(_tutType, out BFDTutorial_Identity tutObj))
            {
                return tutObj;
            }
            return null;
        }
        public void ClearPlayerPrefsAndRelaunchScene()
        {
            BFDPlayerPrefManager.DeleteAll();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        #endregion
    }
}

