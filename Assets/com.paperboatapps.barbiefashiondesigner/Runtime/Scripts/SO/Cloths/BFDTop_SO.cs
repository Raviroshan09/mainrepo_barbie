using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "Top", menuName = "Barbie Fashion Desinger/Clothing/Top")]
    public class BFDTop_SO : BFDWearableBaseSO
    {
        [System.Serializable]
        public class TopData
        {
            public string topName;
            public List<ClothLayerData> clothLayers = new List<ClothLayerData>();
        }


        [SerializeField] private GameObject topPrefab;
        public TopData topData;

        public GameObject Get_TopPrefab()
        {
            return topPrefab;
        }
    }
}
