using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "Jackets", menuName = "Barbie Fashion Desinger/Clothing/Jackets")]
    public class BFDJacket_SO : BFDWearableBaseSO
    {

        public List<ClothLayerData> clothData = new List<ClothLayerData>();


        [SerializeField] private GameObject jacketsPrefab;

        public GameObject Get_JacketPrefab()
        {
            return jacketsPrefab;
        }
    }
}
