using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDGameManager : MonoBehaviour
    {
        public static BFDGameManager Instance { get; private set; }

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        void Start()
        {
            BFDEventManager.OnCustomizationBegin?.Invoke();
        }
    }
}
