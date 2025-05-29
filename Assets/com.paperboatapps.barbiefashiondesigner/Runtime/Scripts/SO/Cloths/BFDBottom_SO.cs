using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "Pants", menuName = "Barbie Fashion Desinger/Clothing/Pants")]
    public class BFDBottom_SO : BFDWearableBaseSO
    {
        [SerializeField] private GameObject bottomPrefab;

        public GameObject Get_BottomPrefab()
        {
            return bottomPrefab;
        }
    }
}
