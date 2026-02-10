using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [ExecuteAlways]
    public class BFDSpriteMask : MonoBehaviour
    {
        public BFDConstants.SortingOrderEnum sortingOrderEnum;
        public int offset = 10;

        private void OnEnable()
        {
            SetCustomRangeInSpriteMask();
        }

#if UNITY_EDITOR
        void Update()
        {
            SetCustomRangeInSpriteMask();
        }
#endif

        void SetCustomRangeInSpriteMask()
        {
            //Setup 1 : Getting dictionary from ScriptableObject or GameManager
            Dictionary<BFDConstants.SortingOrderEnum, int> sortingDict = GetSortingOrderDictionary();
            if (sortingDict == null)
            {
                return;
            }

            if (sortingDict.TryGetValue(sortingOrderEnum, out int layerValue))
            {
                int FrontRange = layerValue + offset;
                int BackRange = layerValue - offset;

                SpriteMask spriteMask = GetComponent<SpriteMask>();
                if (spriteMask != null)
                {
                    spriteMask.frontSortingOrder = FrontRange;
                    spriteMask.backSortingOrder = BackRange;
                }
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

    }
}
