using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "Pants", menuName = "Barbie Fashion Desinger/Clothing/Pants")]
    public class BFDBottom_SO : BFDWearableBaseSO
    {
        public List<ClothLayerData> clothData = new List<ClothLayerData>();

        public bool isPants = true;
        public bool isFrock = false;

    }
}
