using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class StretchSpriteToScreenWidth : MonoBehaviour
    {
        [Header("Scaling Options")]
        [Tooltip("When enabled, works like AspectRatioFitter Envelope Parent - fills entire screen without black bars (may crop image)")]
        public bool envelopeParent = false;

        void Start()
        {
            ResizeSpriteToScreenWidth();
        }

        void ResizeSpriteToScreenWidth()
        {
            Camera cam = Camera.main;
            SpriteRenderer sr = GetComponent<SpriteRenderer>();

            if (sr.sprite == null || cam == null || !cam.orthographic)
            {
                Debug.LogWarning("Ensure camera is orthographic and sprite is assigned.");
                return;
            }

            float screenHeight = 2f * cam.orthographicSize;
            float screenWidth = screenHeight * cam.aspect;

            Sprite sprite = sr.sprite;
            float spriteWidth = sprite.bounds.size.x;
            float spriteHeight = sprite.bounds.size.y;

            float scale;

            if (envelopeParent)
            {
                // Envelope Parent mode: Scale to fill entire screen (may crop)
                // Choose the larger scale factor to ensure no black bars
                float scaleX = screenWidth / spriteWidth;
                float scaleY = screenHeight / spriteHeight;
                scale = Mathf.Max(scaleX, scaleY);
            }
            else
            {
                // Original mode: Fit to screen width (may show black bars)
                scale = screenWidth / spriteWidth;
            }

            // Apply scale while maintaining aspect ratio
            transform.localScale = new Vector3(scale, scale, 1f);
        }

        // Optional: Call this method if you want to resize at runtime
        public void RefreshSize()
        {
            ResizeSpriteToScreenWidth();
        }
    }
}