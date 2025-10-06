using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AYellowpaper.SerializedCollections;
using System.Linq;
using pblib;
using UnityEditor;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Top", menuName = "Barbie Fashion Designer/Clothing/Top")]
    public class BFDTop_SO : BFDWearableBaseSO
    {
        public SerializedDictionary<BFDConstants.BodyType, List<ClothLayerData>> clothData_Dict = new SerializedDictionary<BFDConstants.BodyType, List<ClothLayerData>>();

        [Space]
        /// <summary>
        /// Does this top require a mask for the Arm Pits to hide the skin beneath during animation
        /// Only open dress will not need it, like top 13
        /// </summary>
        [SerializeField] private bool isBodyMaskRequired = true;

        /// <summary>
        /// If this dress have multiple layer of same body part 'torso', 'arm_l' etc..
        /// Then should we have to apply the combo color on secondary layer, as in some cases we don't need that.
        /// </summary>
        [SerializeField] private bool isApplyComboClr = false;


        public List<ClothLayerData> GetClothData(BFDConstants.BodyType bodyType)
        {
            if (clothData_Dict.TryGetValue(bodyType, out List<ClothLayerData> specificClothData))
            {
                return specificClothData;
            }

            return clothData_Dict[BFDConstants.BodyType.Original]; // Return default data if specific body type not found
        }

        public void AddClothsData(ClothLayerData layerData, BFDConstants.BodyType bodyType)
        {
            if (!clothData_Dict.ContainsKey(bodyType))
            {
                clothData_Dict[bodyType] = new List<ClothLayerData>();
            }
            clothData_Dict[bodyType].Add(layerData);
        }

        public void ClearClothsData(BFDConstants.BodyType bodyType)
        {
            if (clothData_Dict.ContainsKey(bodyType))
            {
                clothData_Dict[bodyType].Clear();
            }
        }

        public bool IsBodyMaskRequired()
        {
            return isBodyMaskRequired;
        }
        public bool CanApplyComboClr()
        {
            return isApplyComboClr;
        }


        public override void SaveAssetsPath()
        {
            Debug.Log("SaveAssetsPath: Tops");
#if UNITY_EDITOR

            base.SaveAssetsPath();//Thumbnail


            for (int i = 0; i < clothData_Dict.Count; i++)
            {
                var list = clothData_Dict.ElementAt(i).Value;
                for (int j = 0; j < list.Count; j++)
                {
                    var data = list[j];
                    data.SetHighlightTexturePath(UnityEditor.AssetDatabase.GetAssetPath(data.highlightTexture));
                    data.SetShadowTexturePath(UnityEditor.AssetDatabase.GetAssetPath(data.shadowTexture));
                    data.SetBasePatternTexturePath(UnityEditor.AssetDatabase.GetAssetPath(data.basePatternTexture));
                    data.SetBaseShapeTexturePath(UnityEditor.AssetDatabase.GetAssetPath(data.baseShapeTexture));
                }
            }
#endif
        }

        public override void LoadAssetsFromPath()
        {
            Debug.Log("LoadAssetsFromPath: Tops");
            base.LoadAssetsFromPath();//Thumbnail

            for (int i = 0; i < clothData_Dict.Count; i++)
            {
                var list = clothData_Dict.ElementAt(i).Value;
                for (int j = 0; j < list.Count; j++)
                {
                    var data = list[j];
                    if (data.highlightTexture == null && !string.IsNullOrEmpty(data.GetHighlightTexturePath()))//Load from bundle
                    {
                        data.highlightTexture = PBAssetBundleManager._Instance.LoadAsset<Texture>(
                             BFDConstants.gameName,
                         "bfd_" + theme.ToString().ToLower(),
                         data.GetHighlightTexturePath());

                    }
                    if (data.shadowTexture == null && !string.IsNullOrEmpty(data.GetShadowTexturePath()))//Load from bundle
                    {
                        data.shadowTexture = PBAssetBundleManager._Instance.LoadAsset<Texture>(
                             BFDConstants.gameName,
                         "bfd_" + theme.ToString().ToLower(),
                         data.GetShadowTexturePath());

                    }
                    if (data.basePatternTexture == null && !string.IsNullOrEmpty(data.GetBasePatternTexturePath()))//Load from bundle
                    {
                        data.basePatternTexture = PBAssetBundleManager._Instance.LoadAsset<Texture>(
                             BFDConstants.gameName,
                         "bfd_" + theme.ToString().ToLower(),
                         data.GetBasePatternTexturePath());

                    }
                    if (data.baseShapeTexture == null && !string.IsNullOrEmpty(data.GetBaseShapeTexturePath()))//Load from bundle
                    {
                        data.baseShapeTexture = PBAssetBundleManager._Instance.LoadAsset<Texture>(
                             BFDConstants.gameName,
                         "bfd_" + theme.ToString().ToLower(),
                         data.GetBaseShapeTexturePath());

                    }
                }
            }

        }



        void OnValidate()
        {
#if UNITY_EDITOR
            CopyOriginalDataToAll();
#endif
        }

        public void CopyOriginalDataToAll()
        {
            if (!clothData_Dict.ContainsKey(BFDConstants.BodyType.Original))
            {
                Debug.LogWarning("No 'Original' body type found in dictionary!");
                return;
            }

            // Get the source list (Original)
            var originalList = clothData_Dict[BFDConstants.BodyType.Original];

            foreach (var bodyType in System.Enum.GetValues(typeof(BFDConstants.BodyType)))
            {
                BFDConstants.BodyType bt = (BFDConstants.BodyType)bodyType;

                // Skip "Original" itself
                if (bt == BFDConstants.BodyType.Original)
                    continue;

                // If target bodyType doesn't exist
                if (!clothData_Dict.ContainsKey(bt))
                {
                    if (createMissingEntries)
                    {
                        clothData_Dict[bt] = new List<ClothLayerData>();
                    }
                    else
                    {
                        // Skip this bodyType
                        continue;
                    }
                }

                var targetList = clothData_Dict[bt];

                // Ensure target list has enough entries (only if flag enabled)
                if (createMissingEntries)
                {
                    while (targetList.Count < originalList.Count)
                        targetList.Add(new ClothLayerData());
                }

                // Copy values for as many entries as both lists have
                int count = Mathf.Min(originalList.Count, targetList.Count);
                for (int i = 0; i < count; i++)
                {
                    ClothLayerData src = originalList[i];
                    ClothLayerData dst = targetList[i];

                    // Copy all non-texture fields
                    dst.layerType = src.layerType;
                    dst.isPrimaryLayer = src.isPrimaryLayer;
                    dst.isSecondaryLayer = src.isSecondaryLayer;
                    dst.isMask = src.isMask;

                    dst.highlightColor = src.highlightColor;
                    dst.shadowColor = src.shadowColor;
                    dst.basePatternColor = src.basePatternColor;
                    dst.baseShapeColor = src.baseShapeColor;

                    // Skip copying textures
                }
            }

            Debug.Log("Copied 'Original' data to all body types (except textures). " +
                      (createMissingEntries ? "Created missing entries." : "Skipped missing entries."));
        }


        public void RemoveAllReferences()
        {
            for (int i = 0; i < clothData_Dict.Count; i++)
            {
                ClothLayerData[] layerData = clothData_Dict.ElementAt(i).Value.ToArray();
                for (int j = 0; j < layerData.Length; j++)
                {
                    layerData[j].isPrimaryLayer = true;
                    layerData[j].isSecondaryLayer = false;
                    layerData[j].isMask = false;

                    layerData[j].highlightTexture = null;
                    layerData[j].shadowTexture = null;
                    layerData[j].basePatternTexture = null;
                    layerData[j].baseShapeTexture = null;

                    layerData[j].highlightColor = Color.white;
                    layerData[j].shadowColor = Color.white;
                    layerData[j].basePatternColor = Color.white;
                    layerData[j].baseShapeColor = Color.white;
                }


            }
        }

#if UNITY_EDITOR

        public void SetBundleName()
        {
            string bundleName = GetBundleName();
            if (string.IsNullOrEmpty(bundleName)) return;

            foreach (var kvp in clothData_Dict)
            {
                List<ClothLayerData> layers = kvp.Value;
                foreach (var layer in layers)
                {
                    SetBundle(layer.highlightTexture, bundleName);
                    SetBundle(layer.shadowTexture, bundleName);
                    SetBundle(layer.basePatternTexture, bundleName);
                    SetBundle(layer.baseShapeTexture, bundleName);
                }

            }
        }
        private void SetBundle(Texture tex, string bundleName)
        {
            if (tex == null) return;

            string path = AssetDatabase.GetAssetPath(tex);
            var importer = AssetImporter.GetAtPath(path);
            if (importer != null)
            {
                importer.assetBundleName = bundleName;
            }
        }
#endif



    }
}
