using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDGameManager : MonoBehaviour
    {
        public static BFDGameManager Instance { get; private set; }

        public static BFDConstants.ThemesEnum CurrentTheme;

        public BFDSortingOrderConfig sortingOrderConfig;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
            Application.targetFrameRate = 60;
        }

        void Start()
        {

        }
    }
}
