
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BarbieFashionDesigner
{
    public class TestScript : MonoBehaviour
    {
        public SpriteRenderer[] allRenderer;
        public Texture[] allTextures;

        public int texturePointer = 0;
        public Camera cam;
        public Slider slider;
        float zoom1 = 5f, zoom2 = 1.5f;
        float ypos1 = 0, ypos2 = 1.5f;

        public Animator anim;
        private List<string> currentAnimations = new List<string>();


        void Start()
        {
#if UNITY_EDITOR
            Application.targetFrameRate = 60;
#endif
            Time.timeScale = 1f;
            foreach (var renderer in allRenderer)
            {
                renderer.material.SetTexture("_PatternTex", allTextures[0]);
            }

            currentAnimations.Clear();
            foreach (var clip in anim.runtimeAnimatorController.animationClips)
            {
                if (!currentAnimations.Contains(clip.name)) // Avoid duplicates
                    currentAnimations.Add(clip.name);
            }

            currentAnimationIndex = 0;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ChangeTexture_Next();
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                PlayPreviousAnimation();
            }
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                PlayNextAnimation();
            }

            if (cam != null)
            {
                cam.orthographicSize = Mathf.Lerp(zoom1, zoom2, slider.value);
                cam.transform.position = new Vector3(cam.transform.position.x, Mathf.Lerp(ypos1, ypos2, slider.value), cam.transform.position.z);
            }
        }

        public void ChangeTexture_Next()
        {
            texturePointer++;
            if (texturePointer >= allTextures.Length)
            {
                texturePointer = 0;
            }

            foreach (var renderer in allRenderer)
            {
                renderer.material.SetTexture("_PatternTex", allTextures[texturePointer]);
            }
        }
        public void ChangeTexture_Previous()
        {
            texturePointer--;
            if (texturePointer < 0)
            {
                texturePointer = allTextures.Length - 1;
            }

            foreach (var renderer in allRenderer)
            {
                renderer.material.SetTexture("_PatternTex", allTextures[texturePointer]);
            }
        }


        int currentAnimationIndex;
        public void PlayCurrentAnimation()
        {
            var animator = anim;
            string stateName = currentAnimations[currentAnimationIndex];

            // Play the animation from the beginning (force restart)
            animator.Play(stateName, 0, 0f);
            animator.Update(0f); // Ensure the animation updates immediately

        }

        public void PlayNextAnimation()
        {
            currentAnimationIndex = (currentAnimationIndex + 1) % currentAnimations.Count;
            PlayCurrentAnimation();
        }

        public void PlayPreviousAnimation()
        {
            currentAnimationIndex = (currentAnimationIndex - 1 + currentAnimations.Count) % currentAnimations.Count;
            PlayCurrentAnimation();
        }
    }
}


