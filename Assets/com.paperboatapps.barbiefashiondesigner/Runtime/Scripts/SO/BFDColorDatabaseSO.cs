using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "BFDColorDatabaseSO", menuName = "Barbie Fashion Designer/BFDColorDatabaseSO", order = 0)]
    public class BFDColorDatabaseSO : ScriptableObject
    {
        [Serializable]
        public class ColorShadowPair
        {
            public Color baseColor;
            public Color shadowColor;
        }

        [SerializedDictionary("index", "colors")]
        public SerializedDictionary<int, ColorShadowPair> colorShadowDict;
        [SerializedDictionary("base", "combo")]
        public SerializedDictionary<int, int> colorComboDict;


        public Color GetBaseColorFromIndex(int index)
        {
            if (index < 0 || index >= colorShadowDict.Count)
            {
                Debug.LogError($"Invalid index {index}, please check the 'colorShadowDictNew' in 'BFDColorShadowSO'");
                return Color.clear;
            }

            return colorShadowDict.ElementAt(index).Value.baseColor;
        }

        public Color GetShadowColorFromIndex(int index)
        {
            if (index < 0 || index >= colorShadowDict.Count)
            {
                Debug.LogError($"Invalid index {index}, please check the 'colorShadowDictNew' in 'BFDColorShadowSO'");
                return Color.clear;
            }

            return colorShadowDict.ElementAt(index).Value.shadowColor;
        }

        public int GetComboColorIndex_From_BaseColorIndex(int index)
        {
            if (index < 0 || index >= colorShadowDict.Count)
            {
                Debug.LogError($"Invalid index {index}, please check the 'colorShadowDictNew' in 'BFDColorShadowSO'");
                return -1;
            }

            return colorComboDict.ElementAt(index).Value;
        }



        // public (Color baseColor, Color shadowColor) GetBaseShadowColor(int index)
        // {
        //     if (index < 0 || index >= colorShadowDict.Count)
        //     {
        //         Debug.LogError($"Invalid index {index}, please check the 'colorShadowDict' in 'BFDColorShadowSO'");
        //         return (Color.black, Color.black);
        //     }

        //     var kvp = colorShadowDict.ElementAt(index);
        //     return (kvp.Key, kvp.Value);
        // }
    }
}

