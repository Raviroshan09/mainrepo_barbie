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
        [SerializeField] private GameObject dottedBoxUI;

        [Space]
        [SerializeField] private int pictureCount_Loaded;
        [SerializeField] private int pictureCount_NeedsToLoad;
        [SerializeField] private int dottedBoxCount = 10;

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
                BFDCharacter.Instance.DestroyCharacter();
                BFDCharacter.Instance = null;
            }

            SpawnDottedBox(dottedBoxCount);

            //Whenever the scrapbook is opened, we need to update the images path, as the images can be added or deleted
            //BFDImageProvider.Instance.LoadImagePaths();


            pictureCount_Loaded = BFDImageProvider.Instance.initialPictureCount;
            pictureCount_NeedsToLoad = pictureCount_Loaded;


            //ClearContentUI();
            LoadPictures_Initial();
        }

        void LoadPictures_Initial()
        {
            // if (BFDImageProvider.Instance.totalPicturesCount == 0)
            // {
            //     noImageUI.SetActive(true);
            //     return;
            // }
            // else
            //     noImageUI.SetActive(false);

            for (int i = 0; i < BFDImageProvider.Instance.totalPicturesCount; i++)
            {
                // Create a new UI object for each image
                GameObject uiObject = Instantiate(pictureUI, content);
                uiObject.SetActive(true);
                uiObject.transform.SetSiblingIndex(i);
                //DeleteDottedBox(1);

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

        #region DottedBox
        GameObject[] dottedBoxArray;
        void SpawnDottedBox(int count)
        {
            dottedBoxArray = new GameObject[count];
            for (int i = 0; i < count; i++)
            {
                GameObject dottedBox = Instantiate(dottedBoxUI, content);
                dottedBox.name = "DottedBox_" + i;
                dottedBoxArray[i] = dottedBox;
                //dottedBox.SetActive(true);
                //dottedBoxList.Enqueue(dottedBox);
            }
            ShowRequiredDottedBox();

            return;
            // int totalPictureNotDotted = 0;
            // for (int i = 0; i < content.childCount; i++)
            // {
            //     if (content.GetChild(i).gameObject.name.Contains("DottedBox")) continue;
            //     totalPictureNotDotted++;
            // }


            // int requireBoxCount = dottedBoxCount - totalPictureNotDotted;
            // int currentDottedBoxCount = dottedBoxList.Count;

            // int boxesToCreate = requireBoxCount - currentDottedBoxCount;

            // for (int i = 0; i < boxesToCreate; i++)
            // {
            //     GameObject dottedBox = Instantiate(dottedBoxUI, content);
            //     dottedBox.SetActive(true);
            //     dottedBox.name = "DottedBox_" + (i + 1);
            //     dottedBoxList.Add(dottedBox);
            // }
        }
        void ShowRequiredDottedBox()
        {
            int imageToActivate = dottedBoxCount - BFDImageProvider.Instance.totalPicturesCount;
            if (imageToActivate <= 0) return;

            for (int i = 0; i < dottedBoxCount; i++)
            {
                if (i < imageToActivate)
                {
                    dottedBoxArray[i].SetActive(true);
                }
                else
                {
                    dottedBoxArray[i].SetActive(false);
                }
            }

        }

        // void DeleteDottedBox(int count)
        // {
        //     for (int i = 0; i < count; i++)
        //     {
        //         if (dottedBoxList.Count > 0)
        //         {
        //             GameObject dottedBox = dottedBoxList.Dequeue();
        //             Destroy(dottedBox);
        //         }
        //     }

        // }


        #endregion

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
            //SpawnDottedBox(1);
            ShowRequiredDottedBox();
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
