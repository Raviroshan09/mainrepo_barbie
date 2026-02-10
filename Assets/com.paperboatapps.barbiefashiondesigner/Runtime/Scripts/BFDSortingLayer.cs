using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using System;


#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BarbieFashionDesigner
{
    [ExecuteAlways]
    public class BFDSortingLayer : MonoBehaviour
    {
        public BFDConstants.SortingOrderEnum sortingOrderEnum;
        public int sortingOrder_Offset;// Offset to apply to the sorting order , if in case of having multiple items of same category (like 2 tops)

        int currentSortingOrder;//this is the standard sorting order, without animation offset

        public int animationOffset = 0; // Additional offset to apply to the sorting order, While animation
        SpriteRenderer mySprite;
        void Start()
        {
            Setup_SortingOrder();
            mySprite = GetComponent<SpriteRenderer>();
        }


        public void Setup_SortingOrder()
        {
            //Setup 1 : Getting dictionary from ScriptableObject or GameManager
            Dictionary<BFDConstants.SortingOrderEnum, int> sortingDict = GetSortingOrderDictionary();
            if (sortingDict == null)
            {
                return;
            }

            //Step 2 : Try to get the sorting order enum from the GameObject name if not set
            if (sortingOrderEnum == BFDConstants.SortingOrderEnum.None)
            {
                string m_name = gameObject.name;
                m_name = RemoveEndSuffix(m_name); // Remove any suffix like _L or _R

                if (Enum.TryParse(m_name, true, out BFDConstants.SortingOrderEnum enum_Value))
                {
                    sortingOrderEnum = enum_Value;
                }
                else
                {
                    Debug.LogError("No matching enum value for: " + m_name);
                    return;
                }
            }

            //Step 3 : Apply the sorting order to the SpriteRenderer components
            if (sortingDict.TryGetValue(sortingOrderEnum, out int layerValue))
            {
                layerValue += sortingOrder_Offset;
                int itemsCount = transform.childCount;

                if (itemsCount == 0)
                {
                    SpriteRenderer sr = GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        sr.sortingLayerID = 0;
                        sr.sortingOrder = layerValue;
                    }
                }
                else
                {
                    for (int j = itemsCount - 1; j >= 0; j--)
                    {
                        Transform item = transform.GetChild(j);
                        SpriteRenderer sr = item.GetComponent<SpriteRenderer>();
                        if (sr == null)
                        {
                            print("NO sprite renderer in :" + item.name);
                            sr = item.GetComponentInChildren<SpriteRenderer>();//for eye holder
                        }
                        if (sr != null)
                        {
                            //check if include sorting layer excluder
                            BFDSortingLayerExcluder excluder = item.GetComponent<BFDSortingLayerExcluder>();
                            if (excluder != null)
                            {
                                (BFDConstants.SortingOrderEnum baseLayer, int offset) = excluder.GetSortingLayer_Values();
                                if (sortingDict.TryGetValue(baseLayer, out int baseLayerValue))
                                {
                                    int sortingOrder_static = baseLayerValue + offset;
                                    sr.sortingLayerID = 0;
                                    sr.sortingOrder = sortingOrder_static;
                                    continue;
                                }
                                else
                                {
                                    Debug.LogError($"Base layer {baseLayer} not found in sorting dictionary.");
                                    continue;
                                }
                            }

                            //Assign sorting layer and order
                            sr.sortingLayerID = 0;
                            sr.sortingOrder = layerValue;
                        }
                        layerValue++;
                    }
                }
                currentSortingOrder = layerValue; // Store the last assigned sorting order
            }
        }

        Dictionary<BFDConstants.SortingOrderEnum, int> GetSortingOrderDictionary()
        {

            if (!Application.isPlaying)
            {
#if UNITY_EDITOR
                // Load from asset path in Editor
                var config = AssetDatabase.LoadAssetAtPath<BFDSortingOrderConfig>("Assets/SO/BFD_SortingOrderConfig.asset");
                if (config != null)
                {
                    return config.sortingOrder_Dict;
                }
                else
                {
                    Debug.LogError("SortingOrderConfig asset not found at specified path.");
                    return null;
                }
#else
                    return null;
#endif
            }
            else
            {
                // Use GameManager at runtime
#pragma warning disable CS0612 // Dynamic prefab component — VContainer cannot inject here
                if (BFDGameManager.Instance != null && BFDGameManager.Instance.sortingOrderConfig != null)
                {
                    return BFDGameManager.Instance.sortingOrderConfig.sortingOrder_Dict;
                }
#pragma warning restore CS0612
                else
                {
                    return null;
                }
            }
        }

        string RemoveEndSuffix(string name)
        {
            if (name.EndsWith("_L") || name.EndsWith("_R") || name.EndsWith("_l") || name.EndsWith("_r"))
            {
                return name.Substring(0, name.Length - 2); // Removes last 2 characters
            }
            return name;
        }


        void Update()
        {
            if (animationOffset != 0)
            {
                if (mySprite != null)
                {
                    int newSortingOrder = currentSortingOrder + animationOffset;
                    mySprite.sortingOrder = newSortingOrder;
                }
            }
        }
    }
}
