using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;

namespace BarbieFashionDesigner
{
    public class BFDScrapbook : MonoBehaviour
    {
        public static BFDScrapbook Instance;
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

        [Serializable]
        public class ImagePlacementData
        {
            public Vector2 posOffset;
            public Vector3 rotOffset;
        }
        [SerializeField] private ImagePlacementData[] imagePlacementData;
        int imagePlacementIndex = 0;
        public static bool playPopupAnimAll = true;



        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;

            }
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
            SetInnerChildOffset(0);

            BFDVOManager.instance.Play_VoiceOver(VO_Enum.KeepStylingToCreateYourVeryOwnLookBook);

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
            imagePlacementIndex = 0;
            for (int i = 0; i < BFDImageProvider.Instance.totalPicturesCount; i++)
            {
                // Create a new UI object for each image
                GameObject uiObject = Instantiate(pictureUI, content);
                uiObject.SetActive(true);
                uiObject.transform.SetSiblingIndex(i);
                if (playPopupAnimAll || i == 0) uiObject.GetComponent<Animation>().Play();

                //DeleteDottedBox(1);

                if (i < BFDImageProvider.Instance.initialPictureCount)
                {
                    Sprite sprite = BFDImageProvider.Instance.GetSprite(i); //GetSprite_FromPath(imagePaths[i]);
                    if (sprite != null)
                    {
                        uiObject.GetComponent<Image>().sprite = sprite;
                        uiObject.transform.GetChild(0).GetComponent<Image>().sprite = sprite;//actaull sprite is inside ,had to add some offset
                        uiObject.name = sprite.name;
                    }
                }
            }
            playPopupAnimAll = true;//it should be true always, except coming from studio
            longPressController.SetupUIElementsFn();
        }

        #region DottedBox
        GameObject[] dottedBoxArray;
        void SpawnDottedBox(int count)
        {
            imagePlacementIndex = 0;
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

        //The inner boxes rotation and position,OnStart
        public void SetInnerChildOffset(float duration)
        {
            imagePlacementIndex = 0;
            for (int i = 0; i < content.childCount; i++)
            {
                Transform obj = content.GetChild(i);
                Transform childObj = obj.transform.GetChild(0);
                childObj.gameObject.SetActive(true);
                childObj.name = "Child" + i;

                //childObj.transform.localPosition = imagePlacementData[imagePlacementIndex].posOffset;
                childObj.transform.DOLocalMove(imagePlacementData[imagePlacementIndex].posOffset, duration);
                //childObj.transform.localEulerAngles = imagePlacementData[imagePlacementIndex].rotOffset;
                childObj.transform.DOLocalRotate(imagePlacementData[imagePlacementIndex].rotOffset, duration);

                imagePlacementIndex++;
                if (imagePlacementIndex >= imagePlacementData.Length) imagePlacementIndex = 0;
            }
        }

        //When some item is deleted, we need to set the inner child offset properly
        public void SetInnerChildOffset_Single(int childIndex, int placementIndex)
        {
            Transform obj = content.GetChild(childIndex);
            Transform childObj = obj.transform.GetChild(0);
            childObj.gameObject.SetActive(true);
            childObj.name = "Child" + childIndex;

            childObj.transform.localPosition = imagePlacementData[placementIndex].posOffset;
            childObj.transform.localEulerAngles = imagePlacementData[placementIndex].rotOffset;
        }

        #endregion

        public void DeleteFile(string fileName)
        {
            string path = Path.Combine(Application.persistentDataPath + "/" + BFDConstants.ScrapbookFolder + "/" + fileName);

            if (File.Exists(path))
            {
                print("Deleting file from path: " + path);
                File.Delete(path);
            }
            else
            {
                print("File not found: " + path);
            }

            //Mark default image as deleted- if it is a default image
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            if (BFDImageProvider.Instance.CheckIfDefaultImage(fileNameWithoutExt))
            {
                print("Marking default image as deleted: " + fileNameWithoutExt);
                BFDPlayerPrefManager.SetDefaultImageAsDeleted(fileNameWithoutExt);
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
                        uiObject.transform.GetChild(0).GetComponent<Image>().sprite = sprite;//actaull sprite is inside ,had to add some offset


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
            DeleteBtnReleased();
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



        public void ReverseChildren()
        {
            if (content == null) return;

            int childCount = content.childCount;

            // Loop through only half the children and swap positions
            for (int i = 0; i < childCount / 2; i++)
            {
                int oppositeIndex = childCount - 1 - i;
                Transform childA = content.GetChild(i);
                Transform childB = content.GetChild(oppositeIndex);

                int siblingA = childA.GetSiblingIndex();
                int siblingB = childB.GetSiblingIndex();

                // Swap sibling indices
                childA.SetSiblingIndex(siblingB);
                childB.SetSiblingIndex(siblingA);
            }

            // Optionally force layout rebuild if needed
            LayoutRebuilder.ForceRebuildLayoutImmediate(content as RectTransform);
        }

        public bool canWork_ClickToDeleteMechnanism = true;
        public bool isDeleteBtnActive = false;
        public GameObject deleteRemoveButton;
        int shakingPictureCount = 0;
        public void DeleteBtnPressed()
        {
            if (!canWork_ClickToDeleteMechnanism) return;

            if (isDeleteBtnActive)
            {
                DeleteBtnReleased();
                return;
            }

            isDeleteBtnActive = true;

            BFDUILongPressController.Instance.canWork = false;
            deleteRemoveButton.SetActive(true);
            ShakePictures(true);
        }

        public void DeleteBtnReleased()
        {
            if (!canWork_ClickToDeleteMechnanism) return;

            if (!isDeleteBtnActive) return;
            isDeleteBtnActive = false;

            BFDUILongPressController.Instance.canWork = true;


            deleteRemoveButton.SetActive(false);
            ShakePictures(false);
        }

        void ShakePictures(bool isShake)
        {
            for (int i = 0; i < content.childCount; i++)
            {
                if (content.GetChild(i).name.Contains("DottedBox") || !content.GetChild(i).gameObject.activeInHierarchy)
                    continue;


                Animation anim = content.GetChild(i).GetComponent<Animation>();
                if (isShake)
                {
                    anim.Play("PictureShake");
                    content.GetChild(i).GetComponent<BFDUILongPressItem>().ShowDeleteIcon(true);
                }
                else
                {
                    anim.Stop();
                    content.GetChild(i).GetComponent<RectTransform>().localRotation = Quaternion.identity;
                    content.GetChild(i).GetComponent<BFDUILongPressItem>().ShowDeleteIcon(false);
                }
                shakingPictureCount++;
            }

            if (shakingPictureCount == 0)
            {
                //No pictures to shake, so we can turn off the delete button
                DeleteBtnReleased();
            }
        }


    }
}
