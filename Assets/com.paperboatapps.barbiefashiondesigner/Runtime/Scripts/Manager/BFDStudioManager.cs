using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VContainer;

namespace BarbieFashionDesigner
{
    public class BFDStudioManager : MonoBehaviour
    {
        [System.Obsolete("Phase 6: Use [Inject] BFDStudioManager via VContainer. Instance retained for fallback only.")]
        public static BFDStudioManager Instance { get; private set; }

        [Inject] private BFDScreenBlocker _screenBlocker;
        [Inject] private BFDCurtains _curtains;
        [Inject] private IBFDImageService _imageService;
        [Inject] private BFDStickersManager _stickersManager;
        [Inject] private BFDTutorialManager _tutorialManager;
        [Inject] private IBFDGameState _gameState;
        [Inject] private BFDCharacterProvider _characterProvider;

        private BFDScreenBlocker ScreenBlocker => _screenBlocker != null ? _screenBlocker : BFDScreenBlocker.instance;
        private BFDCurtains Curtains => _curtains != null ? _curtains : BFDCurtains.Instance;
        private IBFDImageService ImageService => _imageService ?? (IBFDImageService)BFDImageProvider.Instance;
        private BFDStickersManager StickersManager => _stickersManager != null ? _stickersManager : BFDStickersManager.Instance;
#pragma warning disable CS0612 // Suppress obsolete warning for dual-access fallback
        private BFDTutorialManager TutorialManager => _tutorialManager != null ? _tutorialManager : BFDTutorialManager.Instance;
        private IBFDGameState GameState => _gameState ?? BFDGameState.Instance;
        private IBFDCharacter Character => _characterProvider?.Character ?? (IBFDCharacter)BFDCharacter.Instance;
#pragma warning restore CS0612

        public SpriteRenderer background;
        public Sprite[] backgroundSprites;

        [Header("Panels")]
        [SerializeField] private GameObject clickPicturePanel;
        [SerializeField] private GameObject addStickerPanel;


        [SerializeField] private Animation flashAnim;
        [SerializeField] private Animation saveButtonAnim;
        public Animation bgSwapButtonAnim;


        [Header("Image Saving")]
        [SerializeField] private RectTransform saveAreaRect;

        [SerializeField] private RectTransform uiTarget;
        [SerializeField] private Canvas canvas;

        public static bool isStickerModeOn = false;

#pragma warning disable CS0612 // Singleton self-assignment
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
#pragma warning restore CS0612

        void Start()
        {
            clickPicturePanel.SetActive(true);
            addStickerPanel.SetActive(false);

            BFDItemLockManager.ToggleLock_ChangeBG(bgSwapButtonAnim.gameObject, GameState.IsFreeUser);


            var character = Character;
            if (character != null) character.GetBFDBarbieAnimation().StartPhotoStudioPoseAnimation();

            //Check tutorial 
            if (BFDPlayerPrefManager.Get_IsTutorialShown(BFDPlayerPrefManager.pref_ClickOnChangeBGInStudio) == false && !GameState.IsFreeUser)
            {
                Invoke(nameof(ShowTutorial_ChangeBG), BFDGameConfig.Instance.Timing.tutorialShowDelay);
            }
            else
            {
                Invoke(nameof(PopupBarbie_IntroDialogue), BFDGameConfig.Instance.Timing.popupBarbieDelay);
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                CaptureUI();
            }
        }

        void ShowTutorial_ChangeBG()
        {
            TutorialManager.ShowTutorial_ChangeBG();
            StartCoroutine(PlayClickClickClick(BFDGameConfig.Instance.Timing.playClickAfterWait));
        }
        IEnumerator PlayClickClickClick(float waitTime)
        {
            float ct = 0;
            while (!isStickerModeOn && ct < waitTime + 1)
            {
                ct += Time.deltaTime;
                if (ct > waitTime)
                {
                    BFDGameEvents.RaiseVO(VO_Enum.AndClickClickClick);
                    yield break;
                }
                yield return null;
            }
        }



        void PopupBarbie_IntroDialogue()
        {
            //BFDPopupBarbie.Instance.PlayPopupAnimation(VO_Enum.AndClickClickClick, false);//no popup barbie in the scene
            BFDGameEvents.RaiseVO(VO_Enum.AndClickClickClick);
        }



        public void BackToEditing()
        {
            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_GamePlayMain, BFDGameConfig.Instance.Timing.curtainCloseDelay));
        }

        int backgroundIndex = 0;
        public void ChangeBackground()
        {
            BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.bgSwitch);

            backgroundIndex = (backgroundIndex + 1) % backgroundSprites.Length;
            background.sprite = backgroundSprites[backgroundIndex];
        }

        public void ClickPicture()
        {
            if (Time.timeSinceLevelLoad < BFDGameConfig.Instance.Timing.clickPictureMinTime) return;//Curtain animation time

            BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.cameraShutter);

            isStickerModeOn = true;
            BFDGameEvents.RaiseVO(VO_Enum.TimeToAddStickers);
            StartCoroutine(ClickPictureCoroutine());


            //Tutorial 5
            if (BFDPlayerPrefManager.Get_IsTutorialShown(BFDPlayerPrefManager.pref_DontForgotToSave_Studio) == false)
            {
                //Don't forget to save picture
                if (WaitAndShow_DontForgotToSaveIEnum != null)
                {
                    StopCoroutine(WaitAndShow_DontForgotToSaveIEnum);
                }
                WaitAndShow_DontForgotToSaveIEnum = WaitAndShow_DontForgotToSave();
                StartCoroutine(WaitAndShow_DontForgotToSaveIEnum);
            }

        }

        IEnumerator WaitAndShow_DontForgotToSaveIEnum;
        IEnumerator WaitAndShow_DontForgotToSave()
        {
            float waitTime = BFDGameConfig.Instance.Timing.dontForgetSaveWait;
            float ct = 0;
            while (ct < waitTime + 1 && isStickerModeOn)
            {
                ct += Time.deltaTime;
                if (ct > waitTime)
                {
                    BFDPlayerPrefManager.Set_IsTutorialShown_True(BFDPlayerPrefManager.pref_DontForgotToSave_Studio);
                    BFDGameEvents.RaiseVO(VO_Enum.DontForgetToSaveYourNewLook);
                    saveButtonAnim.Play();
                    yield break;
                }
                yield return null;
            }
        }

        IEnumerator ClickPictureCoroutine()
        {

            var character = Character;
            if (character != null) character.PauseCharacterAnimation(true);
            flashAnim.Play();
            yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.flashWait);

            clickPicturePanel.SetActive(false);
            addStickerPanel.SetActive(true);
        }

        public void ClickPictureAgain()
        {
            isStickerModeOn = false;
            Character?.PauseCharacterAnimation(false);

            clickPicturePanel.SetActive(true);
            addStickerPanel.SetActive(false);
        }


        //Add Sticker

        public void SavePicture()
        {
            BFDScrapbook.playPopupAnimAll = false;
            StartCoroutine(SavePictureCoroutine());
        }
        IEnumerator SavePictureCoroutine()
        {

            StickersManager.PictureClickSetup();
            yield return StartCoroutine(CaptureUI());

            // yield return new WaitForSeconds(.1f);

            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_ScrapBook, BFDGameConfig.Instance.Timing.curtainCloseDelay));
        }

        //Saving 
        IEnumerator CaptureUI()
        {
            // Convert UI RectTransform to screen coordinates
            Vector3[] corners = new Vector3[4];
            saveAreaRect.GetWorldCorners(corners);

            float x = corners[0].x;
            float y = corners[0].y;
            float width = corners[2].x - corners[0].x;
            float height = corners[2].y - corners[0].y;

            Rect rect = new Rect(x, y, width, height);

            yield return new WaitForEndOfFrame();

            // Read pixels from screen
            Texture2D tex = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGB24, false);
            tex.ReadPixels(rect, 0, 0);
            tex.Apply();

            // Save PNG
            byte[] bytes = tex.EncodeToPNG();
            string imageName = "Image_" + DateTime.Now.ToString("yyyy-MM-dd_HH.mm.ss_tt");

            string directoryPath = Application.persistentDataPath + "/" + BFDConstants.ScrapbookFolder;
            if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);

            string path = Path.Combine(directoryPath, imageName + ".png");
            File.WriteAllBytes(path, bytes);
            Debug.Log("Saved to: " + path);

            // Add image to BFDImageProvider
            ImageService.AddImage(imageName + ".png", path, tex);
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

    }
}
