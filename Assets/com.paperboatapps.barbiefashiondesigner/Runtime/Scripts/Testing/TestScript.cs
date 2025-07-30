using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class TestScript : MonoBehaviour
    {
        [Header("Sprite Settings")]
        public Sprite sprite;
        public Material targetMaterial;
        public string texturePropertyName = "_MainTex";
        public bool fitMode = true; // true = fit, false = fill

        [Header("Visible Area Controls")]
        [Space(10)]
        [Range(0f, 1f)] public float visibleWidth = 1f;
        [Range(0f, 1f)] public float visibleHeight = 1f;
        public Vector2 visibleOffset = Vector2.zero;
        [Range(0f, 0.1f)] public float maskFeather = 0.02f;

        [Header("Quick Presets")]
        [Space(5)]
        public bool applyCircularMask = false;
        [Range(0.1f, 1f)] public float circularRadius = 0.5f;

        void Update()
        {
            if (sprite != null && targetMaterial != null)
            {
                UpdateSpriteTexture();
                UpdateVisibilityMask();
            }
        }

        void UpdateSpriteTexture()
        {
            // Set texture
            targetMaterial.SetTexture(texturePropertyName, sprite.texture);

            // Calculate sprite UV rect
            Rect uvRect = sprite.rect;
            Vector2 textureSize = new Vector2(sprite.texture.width, sprite.texture.height);

            Vector4 spriteUVRect = new Vector4(
                uvRect.x / textureSize.x,
                uvRect.y / textureSize.y,
                uvRect.width / textureSize.x,
                uvRect.height / textureSize.y
            );

            targetMaterial.SetVector("_SpriteUVRect", spriteUVRect);

            // Calculate and set aspect ratio
            float spriteAspect = uvRect.width / uvRect.height;
            targetMaterial.SetFloat("_SpriteAspect", spriteAspect);
            targetMaterial.SetFloat("_FitMode", fitMode ? 0f : 1f);
        }

        void UpdateVisibilityMask()
        {
            // Apply circular preset if enabled
            if (applyCircularMask)
            {
                visibleWidth = circularRadius;
                visibleHeight = circularRadius;
            }

            // Update shader properties
            targetMaterial.SetFloat("_VisibleWidth", visibleWidth);
            targetMaterial.SetFloat("_VisibleHeight", visibleHeight);
            targetMaterial.SetVector("_VisibleOffset", new Vector4(visibleOffset.x, visibleOffset.y, 0, 0));
            targetMaterial.SetFloat("_MaskFeather", maskFeather);
        }

        // Utility methods for runtime control
        public void SetVisibleArea(float width, float height)
        {
            visibleWidth = Mathf.Clamp01(width);
            visibleHeight = Mathf.Clamp01(height);
        }

        public void SetVisibleAreaWithOffset(float width, float height, Vector2 offset)
        {
            SetVisibleArea(width, height);
            visibleOffset = offset;
        }

        public void AnimateVisibleArea(float targetWidth, float targetHeight, float duration)
        {
            StartCoroutine(AnimateVisibleAreaCoroutine(targetWidth, targetHeight, duration));
        }

        public void AnimateOffset(Vector2 targetOffset, float duration)
        {
            StartCoroutine(AnimateOffsetCoroutine(targetOffset, duration));
        }

        // Animation coroutines
        private System.Collections.IEnumerator AnimateVisibleAreaCoroutine(float targetWidth, float targetHeight, float duration)
        {
            float startWidth = visibleWidth;
            float startHeight = visibleHeight;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                visibleWidth = Mathf.Lerp(startWidth, targetWidth, t);
                visibleHeight = Mathf.Lerp(startHeight, targetHeight, t);

                yield return null;
            }

            visibleWidth = targetWidth;
            visibleHeight = targetHeight;
        }

        private System.Collections.IEnumerator AnimateOffsetCoroutine(Vector2 targetOffset, float duration)
        {
            Vector2 startOffset = visibleOffset;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                visibleOffset = Vector2.Lerp(startOffset, targetOffset, t);

                yield return null;
            }

            visibleOffset = targetOffset;
        }

        // Quick preset methods
        public void SetSquareMask(float size)
        {
            SetVisibleArea(size, size);
        }

        public void SetRectangularMask(float width, float height)
        {
            SetVisibleArea(width, height);
        }

        public void CenterVisibleArea()
        {
            visibleOffset = Vector2.zero;
        }

        public void CreateWipeEffect(float progress, bool horizontal = true)
        {
            if (horizontal)
            {
                visibleWidth = progress;
                visibleHeight = 1f;
                visibleOffset = new Vector2((progress - 1f) * 0.5f, 0f);
            }
            else
            {
                visibleWidth = 1f;
                visibleHeight = progress;
                visibleOffset = new Vector2(0f, (progress - 1f) * 0.5f);
            }
        }
    }
}

