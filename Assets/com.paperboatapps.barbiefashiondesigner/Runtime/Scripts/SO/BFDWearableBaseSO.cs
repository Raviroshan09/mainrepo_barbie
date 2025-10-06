using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using pblib;

namespace BarbieFashionDesigner
{
    [System.Serializable]
    public class ClothLayerData
    {
        public BFDConstants.BodyLayerType layerType;
        public bool isPrimaryLayer = true;
        public bool isSecondaryLayer = false;
        public bool isMask = false;
        [Space]

        //Highlight
        public Texture highlightTexture;
        [HideInInspector] public string highlightTexturePath;
        public Color highlightColor;
        //public Vector2 highlightOffset;
        [Space]

        //Shadow
        public Texture shadowTexture;
        [HideInInspector] public string shadowTexturePath;
        public Color shadowColor;
        //public Vector2 shadowOffset;
        [Space]

        //Base Pattern
        public Texture basePatternTexture;
        [HideInInspector] public string basePatternTexturePath;
        public Color basePatternColor;
        //public Vector2 basePatternOffset;
        [Space]

        //Base shape
        public Texture baseShapeTexture;
        [HideInInspector] public string baseShapeTexturePath;
        public Color baseShapeColor;
        //public Vector2 baseShapeOffset;


        public void SetHighlightTexturePath(string path)
        {
            highlightTexturePath = path;
        }
        public void SetShadowTexturePath(string path)
        {
            shadowTexturePath = path;
        }
        public void SetBasePatternTexturePath(string path)
        {
            basePatternTexturePath = path;
        }
        public void SetBaseShapeTexturePath(string path)
        {
            baseShapeTexturePath = path;
        }


        public string GetHighlightTexturePath()
        {
            return highlightTexturePath;
        }
        public string GetShadowTexturePath()
        {
            return shadowTexturePath;
        }
        public string GetBasePatternTexturePath()
        {
            return basePatternTexturePath;
        }
        public string GetBaseShapeTexturePath()
        {
            return baseShapeTexturePath;
        }
    }



    public abstract class BFDWearableBaseSO : ScriptableObject
    {
        public int id;
        [SerializeField] private Sprite thumbnail;
        [HideInInspector]
        public string thumbnailPath; // Used only in editor script
        public BFDConstants.ThemesEnum theme;
        public BFDConstants.ItemType itemType = BFDConstants.ItemType.Paid;


        //For Tops, Bottoms and jacket only
        [HideInInspector] public bool createMissingEntries = false; // toggle in inspector


        public Sprite Get_Thumbnail_Sprite()
        {
            return thumbnail;
        }

        public void Set_Thumbnail_Sprite(Sprite sprite)
        {
            thumbnail = sprite;
        }


        public virtual void SaveAssetsPath()
        {
#if UNITY_EDITOR
            thumbnailPath = UnityEditor.AssetDatabase.GetAssetPath(thumbnail);
#endif
        }

        public virtual void LoadAssetsFromPath()
        {
            if (thumbnail == null && !string.IsNullOrEmpty(thumbnailPath))//Load from bundle
            {
                thumbnail = PBAssetBundleManager._Instance.LoadAsset<Sprite>(
                   BFDConstants.gameName,
                         "bfd_" + theme.ToString().ToLower(),
                thumbnailPath);

                Debug.Log("Thumbnail loaded for: " + this.name + (thumbnail == null ? " null" : " assigned"));
            }
            else
            {
                Debug.Log("Thumbnail not loaded for: Tops (path null or already assigned)");
                Debug.Log("thumbnailPath: " + thumbnailPath);
                Debug.Log("thumbnail: " + (thumbnail == null ? "null" : "assigned"));
            }
        }

        public string GetBundleName()
        {
            if (itemType == BFDConstants.ItemType.Free && theme == BFDConstants.ThemesEnum.Default) return null;//free assets should be auto included in the bundle, not forcefully


            string type = itemType.ToString().ToLower();
            if (theme == BFDConstants.ThemesEnum.Default)
            {
                string bundleName = BFDConstants.gameName.ToLower() + "_" + type;
                return bundleName;
            }
            else //Theme
            {
                string bundleName = "bfd_" + theme.ToString().ToLower() + "_" + type;
                return bundleName;
            }
        }

    }
}
