using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BarbieFashionDesinger
{
    public class BFDScrapbook : MonoBehaviour
    {
        public bool canLoadPictures = false;
        [SerializeField] private Transform content;
        [SerializeField] private GameObject uiPrefab;

        [SerializeField] private BFDUILongPressController longPressController;

        void OnEnable()
        {
            longPressController.onItemDeleted += DeleteFile;
        }
        void OnDisable()
        {
            longPressController.onItemDeleted -= DeleteFile;
        }


        void Start()
        {
            if (BFDCharacter.Instance != null)
            {
                Destroy(BFDCharacter.Instance.gameObject);
            }

            if (canLoadPictures) StartCoroutine(LoadPictures());
        }
        public void BackToHome()
        {
            SceneManager.LoadScene(BFDConstants.Scene_CharacterSelection);
        }

        string[] imagePaths;
        IEnumerator LoadPictures()
        {

            //delete content children if any file is already there
            if (content.childCount > 0)
            {
                foreach (Transform child in content)
                {
                    Destroy(child.gameObject);
                }
            }
            yield return null;

            imagePaths = Directory.GetFiles(Application.persistentDataPath, "*.png");

            for (int i = 0; i < imagePaths.Length; i++)
            {
                Sprite sprite = GetSprite_FromPath(imagePaths[i]);



                // Create a new UI object for each image
                GameObject uiObject = Instantiate(uiPrefab, content);
                uiObject.GetComponent<Image>().sprite = sprite;
                uiObject.name = Path.GetFileName(imagePaths[i]);
                uiObject.SetActive(true);
            }

            longPressController.SetupUIElementsFn();

        }
        public Sprite GetSprite_FromPath(string filePath)
        {
            string path = Path.Combine(filePath);

            if (File.Exists(path))
            {
                byte[] imageBytes = File.ReadAllBytes(path);

                Texture2D tex = new Texture2D(2, 2);
                tex.LoadImage(imageBytes);

                Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                return sprite;
            }
            else
            {
                Debug.LogWarning("Sprite image not found at: " + path);
                return null;
            }
        }

        public void DeleteFile(string fileName)
        {
            print("Deleting file: " + fileName);
            string path = Path.Combine(Application.persistentDataPath + "/" + fileName);

            if (File.Exists(path))
            {
                File.Delete(path);
                print("File deleted: " + path);
            }
            else
            {
                print("File not found: " + path);
            }
        }
    }
}
