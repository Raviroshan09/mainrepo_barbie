using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDSortingLayerExcluder : MonoBehaviour
    {
        [SerializeField] private BFDConstants.SortingOrderEnum baseLayer;
        [SerializeField] private int layerOffset = 0;

        public (BFDConstants.SortingOrderEnum, int) GetSortingLayer_Values()
        {
            return (baseLayer, layerOffset);
        }
    }
}
