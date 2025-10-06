using UnityEngine;
using pblib;
using UnityEditor;
namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Hat", menuName = "Barbie Fashion Designer/Clothing/Hat")]
    public class BFDHat_SO : BFDWearableBaseSO
    {
        public Sprite hatSprite;
        [HideInInspector] public string hatSpritePath;
        public Sprite hatSprite_back;
        [HideInInspector] public string hatSprite_backPath;

        [Space]
        public bool hide_African_HairBun = false;


        public Sprite Get_HatSprite()
        {

            return hatSprite;
        }
        public Sprite Get_HatSprite_Back()
        {

            return hatSprite_back;
        }


        public override void SaveAssetsPath()
        {
#if UNITY_EDITOR

            base.SaveAssetsPath();//Thumbnail
            hatSpritePath = UnityEditor.AssetDatabase.GetAssetPath(hatSprite);
            hatSprite_backPath = UnityEditor.AssetDatabase.GetAssetPath(hatSprite_back);
#endif
        }


        public override void LoadAssetsFromPath()
        {
            Debug.Log("LoadAssetsFromPath: Hats");

            base.LoadAssetsFromPath();//Thumbnail
            if (hatSprite == null && !string.IsNullOrEmpty(hatSpritePath))//Load from bundle
            {
                hatSprite = PBAssetBundleManager._Instance.LoadAsset<Sprite>(
                    BFDConstants.gameName,
                         "bfd_" + theme.ToString().ToLower(),
                 hatSpritePath);
            }
            if (hatSprite_back == null && !string.IsNullOrEmpty(hatSprite_backPath))//Load from bundle
            {
                hatSprite_back = PBAssetBundleManager._Instance.LoadAsset<Sprite>(
                    BFDConstants.gameName,
                         "bfd_" + theme.ToString().ToLower(),
                 hatSprite_backPath);
            }
        }



#if UNITY_EDITOR




        public void SetBundleName()
        {
            string bundleName = GetBundleName();
            if (string.IsNullOrEmpty(bundleName)) return;

            SetBundle(hatSprite, bundleName);
            SetBundle(hatSprite_back, bundleName);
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
