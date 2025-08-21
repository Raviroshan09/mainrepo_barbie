using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BarbieFashionDesinger
{
    public class BFDStudioManager : MonoBehaviour
    {
        public SpriteRenderer background;
        public Sprite[] backgroundSprites;

        public SpriteRenderer background2;
        public Sprite[] backgroundSprites2;
        public TextMeshProUGUI backgroundText;
        bool showingPng = true;

        public void TogglePng()
        {

            showingPng = !showingPng;
            backgroundText.text = showingPng ? "PNG" : "JPG";
            if (showingPng)
            {
                background.gameObject.SetActive(true);
                background2.gameObject.SetActive(false);
            }
            else
            {
                background.gameObject.SetActive(false);
                background2.gameObject.SetActive(true);
            }
        }

        [Header("Panels")]
        [SerializeField] private GameObject clickPicturePanel;
        [SerializeField] private GameObject addStickerPanel;


        [SerializeField] private Animation flashAnim;

        [Header("Image Saving")]
        [SerializeField] private RectTransform uiTarget;
        [SerializeField] private Canvas canvas;

        void Start()
        {
            clickPicturePanel.SetActive(true);
            addStickerPanel.SetActive(false);

            if (BFDCharacter.Instance != null) BFDCharacter.Instance.GetBFDBarbieAnimation().StartPhotoStudioPoseAnimation();
        }
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                CaptureUI();
            }
        }

        public void BackToEditing()
        {
            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_GamePlayMain, 0.7f));
        }

        int backgroundIndex = 0;
        public void ChangeBackground()
        {
            backgroundIndex = (backgroundIndex + 1) % backgroundSprites.Length;
            background.sprite = backgroundSprites[backgroundIndex];

            //background2.sprite = backgroundSprites2[backgroundIndex];
            //background.color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
        }

        public void ClickPicture()
        {
            StartCoroutine(ClickPictureCoroutine());
        }

        IEnumerator ClickPictureCoroutine()
        {
            BFDCharacter.Instance.PauseCharacterAnimation(true);
            flashAnim.Play();
            yield return new WaitForSeconds(.1f);

            clickPicturePanel.SetActive(false);
            addStickerPanel.SetActive(true);
        }

        public void ClickPictureAgain()
        {
            BFDCharacter.Instance.PauseCharacterAnimation(false);

            clickPicturePanel.SetActive(true);
            addStickerPanel.SetActive(false);
        }


        //Add Sticker

        public void SavePicture()
        {
            StartCoroutine(SavePictureCoroutine());
        }
        IEnumerator SavePictureCoroutine()
        {
            BFDStickersManager.Instance.PictureClickSetup();
            yield return StartCoroutine(CaptureUI());

            // yield return new WaitForSeconds(.1f);

            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_ScrapBook, 0.7f));
        }

        //Saving 
        IEnumerator CaptureUI()
        {
            // Convert UI RectTransform to screen coordinates
            Vector3[] corners = new Vector3[4];
            uiTarget.GetWorldCorners(corners);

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
            BFDImageProvider.Instance.AddImage(imageName + ".png", path, tex);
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

    }
}
