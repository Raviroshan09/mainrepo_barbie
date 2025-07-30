using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using System;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BarbieFashionDesinger
{
    public class BFDSortingLayer : MonoBehaviour
    {
        public BFDConstants.SortingOrderEnum sortingOrderEnum;
        public int sortingOrder_Offset;

        void Start()
        {
            Setup_SortingOrder();
        }

        Dictionary<BFDConstants.SortingOrderEnum, int> GetSortingOrderDictionary()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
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
            }
            else
#endif
            {
                // Use GameManager at runtime
                if (BFDGameManager.Instance != null && BFDGameManager.Instance.sortingOrderConfig != null)
                {
                    return BFDGameManager.Instance.sortingOrderConfig.sortingOrder_Dict;
                }
                else
                {
                    Debug.LogError("BFDGameManager or sortingOrderConfig is null at runtime.");
                    return null;
                }
            }
        }

        public void Setup_SortingOrder()
        {
            //Setup 1 : Getting dictionary from ScriptableObject or GameManager
            Dictionary<BFDConstants.SortingOrderEnum, int> sortingDict = GetSortingOrderDictionary();
            if (sortingDict == null)
            {
                Debug.LogError("Sorting order dictionary is null. Please check the configuration.");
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
                            layerValue++;
                        }
                    }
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
    }
}
