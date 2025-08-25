using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class StretchSpriteToScreenWidth : MonoBehaviour
    {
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

            float scale = screenWidth / spriteWidth;

            // Apply scale while maintaining aspect ratio
            transform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}



