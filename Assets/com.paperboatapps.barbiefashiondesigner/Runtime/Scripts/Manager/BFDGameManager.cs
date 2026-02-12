using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace BarbieFashionDesigner
{
    public class BFDGameManager : MonoBehaviour
    {
        [System.Obsolete("Phase 6: Use [Inject] BFDGameManager via VContainer. Instance retained for dynamic prefab components (BFDCloth, BFDSpriteMask, BFDSortingLayer).")]
        public static BFDGameManager Instance { get; private set; }

        [Inject] private BFDPopupBarbie _popupBarbie;
        [Inject] private BFDTutorialManager _tutorialManager;
        [Inject] private IBFDGameState _gameState;
        [Inject] private IObjectResolver _resolver;
        [Inject] private BFDCharacterProvider _characterProvider;
#pragma warning disable CS0612 // Suppress obsolete warning for dual-access fallback
        [Inject] private IBFDVOService _voService;

        private IBFDVOService VOService => _voService ?? (IBFDVOService)BFDVOManager.instance;
        private BFDPopupBarbie PopupBarbie => _popupBarbie != null ? _popupBarbie : BFDPopupBarbie.Instance;
        private BFDTutorialManager TutorialManager => _tutorialManager != null ? _tutorialManager : BFDTutorialManager.Instance;
        private IBFDGameState GameState => _gameState ?? BFDGameState.Instance;
#pragma warning restore CS0612

        public BFDSortingOrderConfig sortingOrderConfig;
        public BFDGameDataSO gameDataSO;

        public Transform playerHolder;

        [Header("Testing Variables")]
        public BFDConstants.Ethnicity testEthnicity;// Turn on testing in BFDGameDataSO to use this
        public BFDConstants.BodyType testBodyType; // Turn on testing in BFDGameDataSO to use this


        [Header("Particle Effects")]
        public GameObject randomOutfitChangeEffect2;
        public ParticleSystem randomOutfitChangeEffect;
        public ParticleSystem objectRemoveEffect;
        [SerializedDictionary("item", "particle")]
        public SerializedDictionary<BFDConstants.CustomizableItemsEnum, ParticleSystem> customizationParticles;
        public Vector2 hatOffset;//For particle
        public GameObject reporter;

        void Awake()
        {
#pragma warning disable CS0612 // Awake runs before VContainer injection — direct BFDConstants access required
#if UNITY_EDITOR
            if (BFDConstants.isTestingMode)
            {
                BFDConstants.CURRENT_ETHNICITY = testEthnicity;
                BFDConstants.CURRENT_BODY_TYPE = testBodyType;
            }
#endif


#if KIDDOPIA
            if(reporter!=null)Destroy(reporter);
#elif !KIDDOPIA
            if (reporter != null) reporter.SetActive(BFDConstants.isTestingMode);
#endif
#pragma warning restore CS0612

#pragma warning disable CS0612 // Singleton self-assignment
            if (Instance == null)
            {
                Instance = this;

                // VFX event subscriptions (inside singleton guard to prevent duplicate subscription)
                BFDGameEvents.OnRandomOutfitVFXRequested += Play_RandomOutfitChangeEffect;
                BFDGameEvents.OnObjectPoofVFXRequested += Play_ObjectPoofEffect;
                BFDGameEvents.OnCustomizationCompleteVFXRequested += Play_CustomizationCompleteEffect;
            }
            else
            {
                Destroy(gameObject);
            }
#pragma warning restore CS0612
        }

        void OnDestroy()
        {
#pragma warning disable CS0612
            if (Instance == this)
            {
                BFDGameEvents.OnRandomOutfitVFXRequested -= Play_RandomOutfitChangeEffect;
                BFDGameEvents.OnObjectPoofVFXRequested -= Play_ObjectPoofEffect;
                BFDGameEvents.OnCustomizationCompleteVFXRequested -= Play_CustomizationCompleteEffect;
            }
#pragma warning restore CS0612
        }



        IEnumerator Start()
        {
            if (BFDPlayerPrefManager.GetLaunchCount() >= 2 && !BFDPlayerPrefManager.Get_IsTutorialShown(BFDPlayerPrefManager.pref_ClickOnRandomOutfit) && !GameState.IsFreeUser)
            {
                Invoke(nameof(ShowTutorial_ClickOnRandomOutfit), BFDGameConfig.Instance.Timing.tutorialShowDelay);
            }
            else
            {
                Invoke(nameof(PopupBarbie_IntroDialogue), BFDGameConfig.Instance.Timing.popupBarbieDelay);
                Invoke(nameof(ShowTutorial_ClickOnTop), BFDGameConfig.Instance.Timing.tutorialShowDelay * 2f);
            }



            //delete all child of player holder
            print("Deleting all child objects of player holder");
            _characterProvider?.ClearCharacter(); // Clear before destroy to prevent stale references
#pragma warning disable CS0612
            // Destroy existing DDO character if it survived from a previous session
            // (its parentHolder lives in DDO root, not under playerHolder)
            if (BFDCharacter.Instance != null)
            {
                BFDCharacter.Instance.DestroyCharacter();
            }
            BFDCharacter.Instance = null; // Clear static singleton before destroy to prevent stale access via fallback
#pragma warning restore CS0612
            foreach (Transform child in playerHolder)
            {
                Destroy(child.gameObject);
            }
            yield return null;


            GameObject player;
            if (GameState.CurrentBodyType == BFDConstants.BodyType.Curvy)
            {
                print("Spawning Curvy Barbie");
                player = Instantiate(gameDataSO.barbie_Curvy, playerHolder);
            }
            else
            {
                print("Spawning Original Barbie");
                player = Instantiate(gameDataSO.barbie_Original, playerHolder);
            }
            player.transform.localPosition = Vector3.zero;
            player.transform.localScale = Vector3.one;

            // Inject DI dependencies into the dynamically spawned character
            if (_resolver != null)
            {
                _resolver.InjectGameObject(player);
            }
            // BFDCharacter.Awake() has already run — call Initialize() to dress with initial clothing
            if (BFDCharacter.Instance != null)
            {
                BFDCharacter.Instance.Initialize();
                _characterProvider?.SetCharacter(BFDCharacter.Instance);
            }
        }

        void Update()
        {
#if UNITY_EDITOR

            if (Input.GetKeyDown(KeyCode.P))
            {
                Debug.Break();
            }
#endif

        }

        void PopupBarbie_IntroDialogue()
        {
            PopupBarbie.PlayPopupAnimation_WithAudio(VO_Enum.WowSoManyCuteOptionsTakeYourPick, false);
        }

        void ShowTutorial_ClickOnTop()
        {
            TutorialManager.ShowTutorial_ClickOnTops();
        }
        void ShowTutorial_ClickOnRandomOutfit()
        {
            StartCoroutine(ShowTutorial_ClickOnRandomOutfit_Ienum());
        }
        IEnumerator ShowTutorial_ClickOnRandomOutfit_Ienum()
        {
            TutorialManager.ShowTutorial_ClickOnRandomOutfit();
            float voLength = VOService.Get_VoiceOver_Length(VO_Enum.OooLetsTrySomethingFunTapTap, 0);

            string anim = "dialouge/lipsync";
            float animLen = PopupBarbie.GetAnimationLength(anim);
            PopupBarbie.PlayAnimation_String(anim, true);

            yield return new WaitForSeconds(voLength);
            PopupBarbie.PlayAnimation_String("HomeScreen/Idle", true);
        }


        private void Play_RandomOutfitChangeEffect()
        {
            GameObject eff2 = Instantiate(randomOutfitChangeEffect2);
            eff2.SetActive(true);
            Destroy(eff2, 3f);

            if (randomOutfitChangeEffect != null)
            {
                randomOutfitChangeEffect.Play();
                BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.randomButton);

            }
        }
        private void Play_ObjectPoofEffect(Vector3 position, BFDConstants.CustomizableItemsEnum item)
        {
            if (Time.timeSinceLevelLoad < BFDGameConfig.Instance.Timing.timeSinceLevelLoadGuard) return;
            if (BFDClothingHandler.wearingRandomOutfit) return;
            if (objectRemoveEffect != null)
            {
                position.z = -1;
                if (item == BFDConstants.CustomizableItemsEnum.Hat)
                {
                    position.y += hatOffset.y;
                }
                objectRemoveEffect.transform.position = position;


                objectRemoveEffect.Play();
                BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.puffAnimation);

            }
        }
        private void Play_CustomizationCompleteEffect(Vector3 position, BFDConstants.CustomizableItemsEnum item)
        {
            var character = _characterProvider?.Character ?? (IBFDCharacter)BFDCharacter.Instance;
            if (character == null || !character.IsNewItemEquipped(item)) return;

            if (customizationParticles.TryGetValue(item, out ParticleSystem customizationCompleteEffect))
            {
                if (customizationCompleteEffect != null)
                {
                    print("Playing customization complete effect at " + position);
                    position.z = -1;
                    customizationCompleteEffect.transform.position = position;
                    if (item == BFDConstants.CustomizableItemsEnum.Hat)
                    {
                        Vector3 offset = new Vector3(hatOffset.x, hatOffset.y, 0);
                        customizationCompleteEffect.transform.position += offset;
                    }

                    customizationCompleteEffect.Play();
                    BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.particleAnimation);
                }
            }

        }
    }
}
