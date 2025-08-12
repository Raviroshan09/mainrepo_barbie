using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "Jackets", menuName = "Barbie Fashion Desinger/Clothing/Jackets")]
    public class BFDJacket_SO : BFDWearableBaseSO
    {

        public List<ClothLayerData> clothData = new List<ClothLayerData>();

        // [Space]
        // public bool haveArm_R;
        // public bool haveForearm_R;
        // public bool haveArm_L;
        // public bool haveForearm_L;
        // public bool haveTorso;



        //[SerializeField] private GameObject jacketsPrefab;

        // public GameObject Get_JacketPrefab()
        // {
        //     return jacketsPrefab;
        // }
    }
}
