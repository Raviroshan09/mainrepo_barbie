using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class TestScript : MonoBehaviour
    {

        public Animator animator;

        private List<string> animationNames = new List<string>();
        private int currentIndex = 0;

        void Start()
        {
            animator = GetComponent<Animator>();
            if (animator == null || animator.runtimeAnimatorController == null)
            {
                Debug.LogError("Animator or AnimatorController is missing.");
                return;
            }

            // Get all animation clip names
            foreach (var clip in animator.runtimeAnimatorController.animationClips)
            {
                animationNames.Add(clip.name);
            }
        }
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                PlayNextAnimation();
            }
        }

        void PlayNextAnimation()
        {
            if (animationNames.Count == 0) return;

            string nextAnim = animationNames[currentIndex];
            animator.CrossFadeInFixedTime(nextAnim, 0);
            Debug.Log("Playing animation: " + nextAnim);

            currentIndex = (currentIndex + 1) % animationNames.Count;
        }


        //Cloth work start

        // [SerializeField] private Transform clothsHolder;
        // [SerializeField] private GameObject[] clothPrefab;
        // [SerializeField] private Transform rootBone;
        // int clothIndex = 0;
        // GameObject oldCloth;

        // void Update()
        // {
        //     if (Input.GetKeyDown(KeyCode.Space))
        //     {
        //         spawnCloths();
        //     }
        // }

        // public void spawnCloths()
        // {
        //     if (oldCloth != null)
        //     {
        //         Destroy(oldCloth);
        //     }
        //     GameObject cloth = Instantiate(clothPrefab[clothIndex], clothsHolder);
        //     oldCloth = cloth;
        //     clothIndex++;
        //     if (clothIndex >= clothPrefab.Length)
        //     {
        //         clothIndex = 0;
        //     }

        //     cloth.transform.localPosition = Vector3.zero;
        //     cloth.transform.localRotation = Quaternion.identity;
        //     cloth.transform.localScale = Vector3.one;

        //     cloth.gameObject.GetComponent<BFDCloth>().SetCloth(rootBone);
        // }

        //Cloth work end

        // SpriteRenderer sr;
        // public Camera targetCamera;
        // void Start()
        // {
        //     sr = GetComponent<SpriteRenderer>();
        //     FitToScreen(sr);
        // }
        // void Update()
        // {
        //     if (Input.GetKeyDown(KeyCode.Space))
        //     {
        //         FitToScreen(sr);
        //         StartCoroutine(CaptureScreenshot());
        //     }
        // }

        // void FitToScreen(SpriteRenderer sr)
        // {
        //     transform.localScale = Vector3.one; // Reset scale to 1:1

        //     Camera cam = Camera.main;
        //     float screenRatio = (float)Screen.width / (float)Screen.height;
        //     float targetRatio = sr.sprite.bounds.size.x / sr.sprite.bounds.size.y;

        //     print($"Screen Ratio: {screenRatio}, Target Ratio: {targetRatio}");

        //     Vector3 scale;

        //     if (screenRatio >= targetRatio)
        //     {
        //         float width = 2f * cam.orthographicSize * screenRatio;
        //         float scaleFactor = width / sr.bounds.size.x;
        //         scale = Vector3.one * scaleFactor;
        //     }
        //     else
        //     {
        //         float height = 2f * cam.orthographicSize;
        //         float scaleFactor = height / sr.bounds.size.y;
        //         scale = Vector3.one * scaleFactor;
        //     }

        //     transform.localScale = scale;
        // }


        // private IEnumerator CaptureScreenshot()
        // {
        //     int width = Screen.width; // Desired width of the screenshot
        //     int height = Screen.height; // Desired height of the screenshot

        //     // Calculate the position of the region to capture (centered on the screen)
        //     int x = (Screen.width - width) / 2; // Start X position
        //     int y = (Screen.height - height) / 2; // Start Y position

        //     // Create a temporary RenderTexture with the size of the screen
        //     RenderTexture renderTex = new RenderTexture(Screen.width, Screen.height, 0);
        //     targetCamera.targetTexture = renderTex;

        //     // Render the camera to the RenderTexture
        //     targetCamera.Render();

        //     // Activate the RenderTexture and read the pixels
        //     RenderTexture.active = renderTex;
        //     Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
        //     screenshot.ReadPixels(new Rect(x, y, width, height), 0, 0); // Read only the desired region
        //     screenshot.Apply();

        //     // Cleanup
        //     targetCamera.targetTexture = null;
        //     RenderTexture.active = null;
        //     Destroy(renderTex);

        //     // Convert to PNG and save
        //     byte[] bytes = screenshot.EncodeToPNG();
        //     string filePath = Path.Combine(Application.persistentDataPath, "screenshot_cropped.png");
        //     File.WriteAllBytes(filePath, bytes);

        //     Debug.Log($"Cropped screenshot saved to: {filePath}");

        //     yield return null;
        // }
    }
}
