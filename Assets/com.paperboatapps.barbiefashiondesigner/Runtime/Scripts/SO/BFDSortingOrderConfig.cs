using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "BFD_SortingOrderConfig", menuName = "Barbie Fashion Desinger/Sorting Order Config", order = 1)]
    public class BFDSortingOrderConfig : ScriptableObject
    {
        /// <summary>
        /// Serialized dictionary to hold sorting order values for different layers.
        /// The key is of type BFDConstants.SortingOrderEnum, which represents different sorting orders. Means all the body parts
        /// The value is an integer representing the sorting order for that layer.
        /// </summary>
        [SerializedDictionary("Layer", "Value")]
        [Tooltip("Refresh: 'Refresh Sorting Order' context menu item.")]
        public SerializedDictionary<BFDConstants.SortingOrderEnum, int> sortingOrder_Dict;

        /// <summary>
        /// Serialized dictionary to hold body part mappings for different sorting orders.
        /// The key is of type BFDConstants.SortingOrderEnum, which represents different sorting orders.
        /// The value is of type BFDConstants.CustomizableItemsEnum, which represents different body parts.
        /// Needed for BFDCloth Auto setup.
        /// </summary>
        [SerializedDictionary("Layer", "Body Part")]
        public SerializedDictionary<BFDConstants.SortingOrderEnum, BFDConstants.CustomizableItemsEnum> sortingOrder_toBodyPart_Dict;

        [ContextMenu("Refresh Sorting Order")]
        public void RefreshSortingOrder()
        {
            var keysList = new List<BFDConstants.SortingOrderEnum>(sortingOrder_Dict.Keys);
            for (int i = 0; i < keysList.Count; i++)
            {
                sortingOrder_Dict[keysList[i]] = (i + 1) * 1000;
            }
        }
    }
}
