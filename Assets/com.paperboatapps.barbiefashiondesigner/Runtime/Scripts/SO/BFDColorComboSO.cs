using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AYellowpaper.SerializedCollections;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "BFDColorComboSO", menuName = "Barbie Fashion Designer/BFDColorComboSO", order = 0)]
    public class BFDColorComboSO : ScriptableObject
    {
        [SerializedDictionary("Color 1", "Color 2")]
        public SerializedDictionary<Color, Color> colorComboDict;
    }
}
