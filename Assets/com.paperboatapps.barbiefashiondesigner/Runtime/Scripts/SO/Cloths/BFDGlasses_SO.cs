using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using pblib;
using UnityEditor;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Glasses", menuName = "Barbie Fashion Designer/Clothing/Glasses")]
    public class BFDGlasses_SO : BFDWearableBaseSO
    {
        public Sprite glassSprite;
        [HideInInspector] public string glassSpritePath;

        public Sprite Get_GlassesSprite()
        {
            return glassSprite;
        }

        public override void SaveAssetsPath()
        {
#if UNITY_EDITOR

            base.SaveAssetsPath();//Thumbnail
            glassSpritePath = UnityEditor.AssetDatabase.GetAssetPath(glassSprite);
#endif
        }


        public override void LoadAssetsFromPath()
        {
            Debug.Log("LoadAssetsFromPath: Glasses");

            base.LoadAssetsFromPath();//Thumbnail
            if (glassSprite == null && !string.IsNullOrEmpty(glassSpritePath))//Load from bundle
            {
                glassSprite = PBAssetBundleManager._Instance.LoadAsset<Sprite>(
                    BFDConstants.gameName,
                         "bfd_" + theme.ToString().ToLower(),
                 glassSpritePath);

            }
        }

#if UNITY_EDITOR



        public void SetBundleName()
        {
            string bundleName = GetBundleName();
            if (string.IsNullOrEmpty(bundleName)) return;

            SetBundle(glassSprite, bundleName);
        }
        private void SetBundle(Sprite tex, string bundleName)
        {
            if (tex == null) return;

            string path = AssetDatabase.GetAssetPath(tex);
            var importer = AssetImporter.GetAtPath(path);
            if (importer != null)
            {
                importer.assetBundleName = bundleName;
                importer.SaveAndReimport();
            }
        }
#endif
    }


}
