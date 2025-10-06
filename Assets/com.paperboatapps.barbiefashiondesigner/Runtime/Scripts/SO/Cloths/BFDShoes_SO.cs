using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using pblib;
using UnityEditor;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Shoes", menuName = "Barbie Fashion Designer/Clothing/Shoes")]
    public class BFDShoes_SO : BFDWearableBaseSO
    {

        [SerializeField] private Sprite shoeSprite;
        [HideInInspector]
        public string shoeSpritePath;
        [SerializeField] private bool showLegs = true;//In some shoes we can hide the foot
        [SerializeField] private float yOffset = 0;//For some some we have to bring down the character a little


        public Sprite Get_ShoeSprite()
        {
            return shoeSprite;
        }
        public bool CanShowLegs()
        {
            return showLegs;
        }
        public float Get_YOffset()
        {
            return yOffset;
        }


        public override void SaveAssetsPath()
        {
#if UNITY_EDITOR

            base.SaveAssetsPath();//Thumbnail

            shoeSpritePath = UnityEditor.AssetDatabase.GetAssetPath(shoeSprite);
#endif
        }

        public override void LoadAssetsFromPath()
        {
            Debug.Log("LoadAssetsFromPath: Shoes");
            base.LoadAssetsFromPath();//Thumbnail

            if (shoeSprite == null && !string.IsNullOrEmpty(shoeSpritePath))//Load from bundle
            {
                shoeSprite = PBAssetBundleManager._Instance.LoadAsset<Sprite>(
                     BFDConstants.gameName,
                         "bfd_" + theme.ToString().ToLower(),
                 shoeSpritePath);

            }

        }


#if UNITY_EDITOR




        public void SetBundleName()
        {
            string bundleName = GetBundleName();
            if (string.IsNullOrEmpty(bundleName)) return;

            SetBundle(shoeSprite, bundleName);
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
