using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "BFDUIButton", menuName = "Barbie Fashion Desinger/ButtonUI")]
    public class BFDUIButtonSO : ScriptableObject
    {
        [Header("Pointer Down")]
        public float pointerDownScale = 0.9f;
        public float pointerDownDuration = 0.1f;
        public AnimationCurve pointerDownCurve;


        [Header("Pointer Up")]
        public float pointerUpScale = 1.0f;
        public float pointerUpDuration = 0.25f;
        public AnimationCurve pointerUpCurve;
    }
}
