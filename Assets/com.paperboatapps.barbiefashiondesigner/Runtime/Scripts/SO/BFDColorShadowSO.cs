using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "BFDColorShadowSO", menuName = "Barbie Fashion Designer/BFDColorShadowSO", order = 0)]
    public class BFDColorShadowSO : ScriptableObject
    {
        [SerializedDictionary("Color", "Shadow")]
        public SerializedDictionary<Color, Color> colorShadowDict;
    }
}
