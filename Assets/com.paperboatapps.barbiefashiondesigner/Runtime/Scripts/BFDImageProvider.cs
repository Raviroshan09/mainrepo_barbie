using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using pblib;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Video;

namespace BarbieFashionDesigner
{
    public class BFDImageProvider : MonoBehaviour, IBFDImageService
    {
        public static BFDImageProvider Instance;

        /// <summary>
        /// This is the number of images that will be loaded at the start.
        /// The rest will be loaded when the user scrolls.
        /// </summary>
        public int initialPictureCount = 10;
        [HideInInspector] public int initialPictureCount_Actual = 0;

        /// <summary>
        /// Total number of images in the scrapbook.
        /// </summary>
        public int totalPicturesCount = 0;

        [Space]

        /// <summary>
        /// This list holds the paths of all the images in the scrapbook.
        /// This list is updated on item delete and item add.
        /// </summary>
        [SerializeField]
        private List<string> m_sprites_path = new List<string>();

        /// <summary>
        /// This list holds the sprites of initial images in scrapbook.
        /// </summary>
        [SerializeField]
        private List<Sprite> m_sprites = new List<Sprite>();

        [Space]
        [SerializeField]
        private Texture2D[] defaultPictures;

        // IBFDImageService explicit property implementations
        int IBFDImageService.TotalPicturesCount => totalPicturesCount;
        int IBFDImageService.InitialPictureCount => initialPictureCount;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
            initialPictureCount = BFDGameConfig.Instance.Gameplay.scrapbook.initialPictureCount;
            initialPictureCount_Actual = initialPictureCount;
            SetupImageProvider();
        }

        void OnEnable()
        {
            BFDUILongPressController.onItemDeleted += ImageDeleted;
        }

        void OnDisable()
        {
            BFDUILongPressController.onItemDeleted -= ImageDeleted;
        }

        /// <summary>
        /// This function sets up the image provider.
        /// This function needs to be called on:  
        ///  1.Game start 
        ///  2.On Image delete 
        ///  3.On Image add (Polaroid)
        /// </summary>
        public void SetupImageProvider()
        {
            StartCoroutine(LoadImagePathsCoroutine());
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                CopyDefaultImagesFromInspector(Application.persistentDataPath + "/" + BFDConstants.ScrapbookFolder);
            }
        }

        /// <summary>
        /// This function loads the paths of all the images in the scrapbook.
        /// It creates the scrapbook folder if it doesn't exist.
        /// </summary>
        //         public void LoadImagePaths()
        //         {
        //             m_sprites_path.Clear();

        //             string directoryPath = Application.persistentDataPath + "/" + BFDConstants.ScrapbookFolder;
        //             if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);
        //             print("path:" + directoryPath);
        //             string[] allPath = Directory.GetFiles(directoryPath, "*.png");
        //             m_sprites_path = allPath.ToList();

        // #if UNITY_EDITOR
        //             // Sort the list by numeric values in the file names
        //             m_sprites_path = m_sprites_path
        //                 .OrderBy(path =>
        //                 {
        //                     string fileName = Path.GetFileNameWithoutExtension(path);
        //                     Match match = Regex.Match(fileName, @"\d+");
        //                     return match.Success ? int.Parse(match.Value) : 0;
        //                 })
        //                 .ToList(); // Convert back to a List<string>
        // #endif

        //             totalPicturesCount = m_sprites_path.Count;
        //             print("Total Pictures Count: " + totalPicturesCount);
        //         }

        private IEnumerator LoadImagePathsCoroutine()
        {
            m_sprites_path.Clear();

            string directoryPath = Path.Combine(Application.persistentDataPath, BFDConstants.ScrapbookFolder);
            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);

            // Wait until default images are copied
            yield return StartCoroutine(CopyDefaultImagesFromInspector(directoryPath));

            // Now load all paths
            string[] allPath = Directory.GetFiles(directoryPath, "*.png");
            m_sprites_path = allPath
                .OrderByDescending(path => File.GetCreationTime(path))
                .ToList();

            totalPicturesCount = m_sprites_path.Count;
            Debug.Log("Total Pictures Count: " + totalPicturesCount);

            LoadInitialSprites();

        }

        private IEnumerator CopyDefaultImagesFromInspector(string targetDirectory)
        {
            for (int i = defaultPictures.Length - 1; i >= 0; i--) // reverse order
            {
                var tex = defaultPictures[i];
                if (tex == null) continue;

                if (BFDPlayerPrefManager.IsDefaultImageDeleted(tex.name))
                    continue;

                string targetPath = Path.Combine(targetDirectory, tex.name + ".png");

                if (!File.Exists(targetPath))
                {
                    byte[] pngData = tex.EncodeToPNG();
                    File.WriteAllBytes(targetPath, pngData);
                    Debug.Log($"Copied default image: {tex.name} to {targetPath}");

                    // Yield here to avoid freezing if there are many images
                    yield return null;
                }
            }
        }
        public bool CheckIfDefaultImage(string imageName)
        {
            foreach (var tex in defaultPictures)
            {
                if (string.Compare(tex.name, imageName, true) == 0)
                    return true;
            }
            return false;
        }


        /// <summary>
        /// This function loads the initial sprites from the paths.
        /// It only loads the number of sprites specified by initialPictureCount.
        /// </summary>
        void LoadInitialSprites()
        {
            m_sprites.Clear();

            //m_sprites = new Sprite[m_sprites_path.Count];
            if (m_sprites_path.Count < initialPictureCount) initialPictureCount = m_sprites_path.Count;

            for (int i = 0; i < initialPictureCount; i++)
            {
                print("Loading sprite from path: " + m_sprites_path[i]);
                m_sprites.Add(GetSprite_FromPath(m_sprites_path[i]));
            }
        }

        /// <summary>
        /// This function loads the sprites from the paths.
        /// </summary>
        public Sprite GetSprite_FromPath(string filePath)
        {
            if (File.Exists(filePath))
            {
                print("File exists: " + filePath);
                byte[] imageBytes = File.ReadAllBytes(filePath);

                Texture2D tex = new Texture2D(2, 2);
                tex.LoadImage(imageBytes);

                Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                sprite.name = Path.GetFileName(filePath);

                return sprite;
            }
            else
            {
                print("File does not exist: " + filePath);
                return null;
            }
        }

        public Sprite GetSprite_FromPath(int index)
        {
            print("Getting sprite from path: " + index);
            string mPath = m_sprites_path[index];
            return GetSprite_FromPath(mPath);
        }

        public Sprite GetSprite(int index)
        {
            return m_sprites[index];
        }

        void ImageDeleted(string fileName)
        {
            print("Image Deleted: " + fileName);
            for (int i = 0; i < m_sprites_path.Count; i++)
            {
                string fName = Path.GetFileName(m_sprites_path[i]);
                if (fName == fileName)//the file that is deleted
                {
                    print("Image Deleted: file found");
                    m_sprites_path.RemoveAt(i);//remove the path from the list
                    if (i < m_sprites.Count)
                    {
                        //removing the sprite from the list
                        m_sprites.RemoveAt(i);
                        print("Image Deleted: setup");
                        //adding the new sprite to the list

                        if (m_sprites.Count < initialPictureCount && initialPictureCount - 1 < m_sprites_path.Count)
                        {
                            m_sprites.Add(GetSprite_FromPath(m_sprites_path[initialPictureCount - 1]));
                        }
                    }
                    totalPicturesCount--;
                    break;
                }
            }
        }

        /// <summary>
        /// When user clicks a picture add sticker and presses the save button in the game [Studio Scene]
        /// </summary>
        public void AddImage(string imageName, string imagePath, Texture2D tex)
        {
            if (tex == null)
            {
                Debug.LogError("Texture is null. Cannot add image.");
                return;
            }

            print("Adding image in msprites_path");
            m_sprites_path.Insert(0, imagePath);


            print("Adding image in m_sprites");
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            m_sprites.Insert(0, sprite);
            sprite.name = imageName;

            totalPicturesCount += 1;
            if (initialPictureCount < initialPictureCount_Actual) initialPictureCount += 1;
        }

        public string GetImagePath(int index)
        {
            return m_sprites_path[index];
        }


    }
}
