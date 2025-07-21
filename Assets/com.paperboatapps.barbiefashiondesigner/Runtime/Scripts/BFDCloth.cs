using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;
using UnityEngine.U2D.Animation;
using System;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BarbieFashionDesinger
{
    public class BFDCloth : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] allSprites;
        [SerializeField] private List<BFDConstants.CustomizableItemsEnum> clothingItems;

        private static FieldInfo boneFieldInfo;
        private static PropertyInfo rootBoneProperty;

        [SerializeField] private Transform rootBoneTest;

        private void Awake()
        {
            if (allSprites == null || allSprites.Length == 0)
                SetupBFDCloth();

            CacheReflectionInfo();
        }

        void Start()
        {
#if UNITY_EDITOR
            if (rootBoneTest != null)
            {
                SetCloth(rootBoneTest);
            }
#endif
        }

        public void SetCloth(Transform characterRootBone)
        {
            if (characterRootBone == null) return;

            // Cache character bones once
            Transform[] characterBones = GetAllBonesCached(characterRootBone);

            foreach (var spriteRenderer in allSprites)
            {
                SpriteSkin skin = spriteRenderer.GetComponent<SpriteSkin>();
                if (skin != null)
                {
                    RebindClothToCharacter(skin, characterRootBone, characterBones);
                }
            }
        }

        private void RebindClothToCharacter(SpriteSkin clothSkin, Transform characterRootBone, Transform[] characterBones)
        {
            if (clothSkin == null || characterBones == null || characterBones.Length == 0)
                return;

            // Get current cloth bones
            Transform[] clothBones = boneFieldInfo?.GetValue(clothSkin) as Transform[];
            if (clothBones == null || clothBones.Length == 0) return;

            // Map cloth bone names to character bones
            Transform[] mappedBones = new Transform[clothBones.Length];
            for (int i = 0; i < clothBones.Length; i++)
            {
                string boneName = clothBones[i].name;
                mappedBones[i] = System.Array.Find(characterBones, bone => bone.name == boneName);

                if (mappedBones[i] == null)
                {
                    Debug.LogWarning($"[BFDCloth] Bone '{boneName}' not found in character rig.");
                    mappedBones[i] = clothBones[i]; // fallback to old bone
                }
            }

            // Apply new root and bones
            clothSkin.autoRebind = true;
            rootBoneProperty?.SetValue(clothSkin, characterRootBone);
            boneFieldInfo?.SetValue(clothSkin, mappedBones);

            // Refresh SpriteSkin
            clothSkin.enabled = false;
            clothSkin.enabled = true;
        }

        // Caches reflection data once
        private void CacheReflectionInfo()
        {
            if (boneFieldInfo == null)
                boneFieldInfo = typeof(SpriteSkin).GetField("m_BoneTransforms", BindingFlags.NonPublic | BindingFlags.Instance);

            if (rootBoneProperty == null)
                rootBoneProperty = typeof(SpriteSkin).GetProperty("rootBone", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        }

        // Caches all bones in a dictionary for faster mapping (optional)
        private Dictionary<string, Transform> boneCache;

        private Transform[] GetAllBonesCached(Transform root)
        {
            if (boneCache == null)
            {
                boneCache = new Dictionary<string, Transform>();
                List<Transform> bonesList = new List<Transform>();
                CollectBonesRecursive(root, bonesList);
                foreach (var bone in bonesList)
                {
                    if (!boneCache.ContainsKey(bone.name))
                        boneCache[bone.name] = bone;
                }
            }

            // Return just the values (not used in matching, but for structure)
            Transform[] bonesArray = new Transform[boneCache.Count];
            boneCache.Values.CopyTo(bonesArray, 0);
            return bonesArray;
        }

        private void CollectBonesRecursive(Transform current, List<Transform> list)
        {
            list.Add(current);
            for (int i = 0; i < current.childCount; i++)
                CollectBonesRecursive(current.GetChild(i), list);
        }

        [ContextMenu("Setup BFD Cloth")]
        private void SetupBFDCloth()
        {
            // Ensure allSprites is initialized
            allSprites = GetComponentsInChildren<SpriteRenderer>();

            //Trying to auto fill the "BFDCloth" ClothingItems List 
            Dictionary<BFDConstants.SortingOrderEnum, BFDConstants.CustomizableItemsEnum> sortingOrderToBodyPartDict = Get_SortingOrder_toBodyPart_Dictionary();
            if (sortingOrderToBodyPartDict == null)
            {
                Debug.LogError("Body part dictionary is null. Please check the configuration.");
                return;
            }

            for (int i = 0; i < allSprites.Length; i++)
            {
                Transform parentTrans = allSprites[i].transform.parent != null ? allSprites[i].transform.parent : null;
                //Make sure the parent transform is not null
                if (parentTrans == null)
                {
                    Debug.LogError("Parent transform is null for sprite: " + allSprites[i].name);
                    continue;
                }

                //Make sure parent transform has BFDSortingLayer component
                BFDSortingLayer sortingLayer = parentTrans.GetComponent<BFDSortingLayer>();
                if (sortingLayer == null)
                {
                    Debug.LogError("BFDSortingLayer component is missing on parent transform: " + parentTrans.name);
                    continue;
                }

                BFDConstants.SortingOrderEnum sortingOrderValue = sortingLayer.sortingOrderEnum;

                //Check if the sorting order enum exists in the dictionary
                if (sortingOrderToBodyPartDict.TryGetValue(sortingOrderValue, out BFDConstants.CustomizableItemsEnum bodyPart))
                {
                    //Add the body part to the clothingItems list if not already present
                    if (!clothingItems.Contains(bodyPart))
                    {
                        clothingItems.Add(bodyPart);
                    }
                }
                else
                {
                    Debug.LogError("Sorting order enum not found in dictionary: " + sortingOrderValue);
                }
            }

#if UNITY_EDITOR
            //Setup Materials
            for (int i = 0; i < allSprites.Length; i++)
            {
                if (allSprites[i].name.Contains("base"))
                {
                    BFDSortingLayer parentSortingLayer = allSprites[i].transform.parent.gameObject.GetComponent<BFDSortingLayer>();
                    if (parentSortingLayer != null)
                    {
                        Material topMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/TopMat.mat");
                        Material bottomMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Material/BottomMat.mat");

                        BFDConstants.SortingOrderEnum sortingOrderEnum = parentSortingLayer.sortingOrderEnum;
                        if (sortingOrderEnum.ToString().Contains("Dress"))//Bottom material
                        {
                            allSprites[i].material = bottomMat;
                        }
                        else if (sortingOrderEnum.ToString().Contains("Top"))
                        {
                            allSprites[i].material = topMat;
                        }
                    }
                }
            }
#endif

        }

        Dictionary<BFDConstants.SortingOrderEnum, BFDConstants.CustomizableItemsEnum> Get_SortingOrder_toBodyPart_Dictionary()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                // Load from asset path in Editor
                var config = AssetDatabase.LoadAssetAtPath<BFDSortingOrderConfig>("Assets/SO/BFD_SortingOrderConfig.asset");
                if (config != null)
                {
                    return config.sortingOrder_toBodyPart_Dict;
                }
                else
                {
                    Debug.LogError("SortingOrderConfig asset not found at specified path.");
                    return null;
                }
            }
            else
#endif
            {
                // Use GameManager at runtime
                if (BFDGameManager.Instance != null && BFDGameManager.Instance.sortingOrderConfig != null)
                {
                    return BFDGameManager.Instance.sortingOrderConfig.sortingOrder_toBodyPart_Dict;
                }
                else
                {
                    Debug.LogError("BFDGameManager or sortingOrderConfig is null at runtime.");
                    return null;
                }
            }
        }
    }
}
