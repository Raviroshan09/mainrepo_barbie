using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BarbieFashionDesigner
{
    public class BFDScrapbook : MonoBehaviour
    {
        [SerializeField] private BFDUILongPressController longPressController;

        ScrollRect scrollRect;
        Transform content;
        RectTransform viewport;

        [Space]
        [SerializeField] private GameObject pictureUI;
        [SerializeField] private GameObject noImageUI;

        [Space]
        [SerializeField] private int pictureCount_Loaded;
        [SerializeField] private int pictureCount_NeedsToLoad;

        void Awake()
        {
            scrollRect = longPressController.GetComponent<ScrollRect>();
            content = scrollRect.content;
            viewport = scrollRect.viewport;
        }

        void OnEnable()
        {
            BFDUILongPressController.onItemDeleted += DeleteFile;
        }

        void OnDisable()
        {
            BFDUILongPressController.onItemDeleted -= DeleteFile;
        }

        void Start()
        {
            if (BFDCharacter.Instance != null)
            {
                Destroy(BFDCharacter.Instance.gameObject);
                BFDCharacter.Instance = null;
            }

            //Whenever the scrapbook is opened, we need to update the images path, as the images can be added or deleted
            //BFDImageProvider.Instance.LoadImagePaths();



            pictureCount_Loaded = BFDImageProvider.Instance.initialPictureCount;
            pictureCount_NeedsToLoad = pictureCount_Loaded;



            //ClearContentUI();
            LoadPictures_Initial();
        }

        void LoadPictures_Initial()
        {
            if (BFDImageProvider.Instance.totalPicturesCount == 0)
            {
                noImageUI.SetActive(true);
                return;
            }
            else
                noImageUI.SetActive(false);

            for (int i = 0; i < BFDImageProvider.Instance.totalPicturesCount; i++)
            {
                // Create a new UI object for each image
                GameObject uiObject = Instantiate(pictureUI, content);
                uiObject.SetActive(true);

                if (i < BFDImageProvider.Instance.initialPictureCount)
                {
                    Sprite sprite = BFDImageProvider.Instance.GetSprite(i); //GetSprite_FromPath(imagePaths[i]);
                    if (sprite != null)
                    {
                        uiObject.GetComponent<Image>().sprite = sprite;
                        uiObject.name = sprite.name;
                    }
                }
            }
            longPressController.SetupUIElementsFn();
        }

        public void DeleteFile(string fileName)
        {
            string path = Path.Combine(Application.persistentDataPath + "/" + BFDConstants.ScrapbookFolder + "/" + fileName);

            if (File.Exists(path))
            {
                print("Deleting file: " + path);
                File.Delete(path);
            }
            else
            {
                print("File not found: " + path);
            }

            //As a image is deleted, we need to load the next image
            LoadImage_Inc_OnDel();
        }

        public void ScrollValueChange()
        {
            float val = scrollRect.verticalNormalizedPosition;
            val = 1 - val;
            int maxVisiblePointer = GetLastVisibleImages_Count(val);
            if (maxVisiblePointer > pictureCount_NeedsToLoad)
            {
                pictureCount_NeedsToLoad = maxVisiblePointer;
                LoadPictures_Incremental();
            }


            //print("Last visible index: " + val + " :: " + index);
        }

        //Lazy loading of images
        public void LoadPictures_Incremental()
        {
            if (pictureCount_NeedsToLoad > pictureCount_Loaded)
            {
                for (int i = pictureCount_Loaded; i < pictureCount_NeedsToLoad; i++)
                {
                    //print("Loading image: " + i);
                    Sprite sprite = BFDImageProvider.Instance.GetSprite_FromPath(i); //GetSprite_FromPath(imagePaths[i]);
                    if (sprite != null)
                    {
                        GameObject uiObject = content.GetChild(i).gameObject;
                        uiObject.GetComponent<Image>().sprite = sprite;
                        uiObject.name = sprite.name;
                    }
                }
                pictureCount_Loaded = pictureCount_NeedsToLoad;
            }
        }

        int GetLastVisibleImages_Count(float scrollYNormalized)
        {
            int totalImages = BFDImageProvider.Instance.totalPicturesCount;
            int finalImagesToShow = (int)(scrollYNormalized * totalImages);
            finalImagesToShow += BFDImageProvider.Instance.initialPictureCount;
            if (finalImagesToShow > totalImages)
            {
                finalImagesToShow = totalImages;
            }
            return finalImagesToShow;
        }

        #region Helper Functions

        void ClearContentUI()
        {
            if (content.childCount > 0)
            {
                foreach (Transform child in content)
                {
                    Destroy(child.gameObject);
                }
            }
        }

        public void BackToHome()
        {
            StartCoroutine(BlockScreenAndCloseCurtains());
            StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, 0.7f));
        }

        void LoadImage_Inc_OnDel()
        {
            pictureCount_Loaded -= 1;
            int totalImages = BFDImageProvider.Instance.totalPicturesCount;
            if (totalImages > pictureCount_Loaded)
            {
                LoadPictures_Incremental();
            }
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
        #endregion


    }
}
