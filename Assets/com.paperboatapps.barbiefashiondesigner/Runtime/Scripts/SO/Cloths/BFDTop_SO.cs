using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "Top", menuName = "Barbie Fashion Desinger/Clothing/Top")]
    public class BFDTop_SO : BFDWearableBaseSO
    {
        public List<ClothLayerData> clothData = new List<ClothLayerData>();

        [SerializeField] private GameObject topPrefab;

        public GameObject Get_TopPrefab()
        {
            return topPrefab;
        }
    }
}
