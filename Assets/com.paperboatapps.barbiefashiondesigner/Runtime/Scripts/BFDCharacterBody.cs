using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDCharacterBody : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Transform rootBone_Char;

        [Space]
        [SerializedDictionary("Enum", "Item Pivot")]
        [SerializeField] private SerializedDictionary<BFDConstants.CustomizableItemsEnum, GameObject> customizableItems;

        [Space]
        [SerializeField] private Transform hat_Pivot;
        [SerializeField] private Transform glasses_Pivot;
        [SerializeField] private Transform shoe_left_Pivot;
        [SerializeField] private Transform shoe_right_Pivot;

        [Header("References")]
        [SerializeField] private Transform mouth;
        [SerializeField] private Transform eyelash;
        [SerializeField] private Transform palmLeft;
        [SerializeField] private Transform palmRight;
        [SerializeField] private Transform footLeft;
        [SerializeField] private Transform footRight;




        public Transform Get_RootBone()
        {
            return rootBone_Char;
        }
        public SerializedDictionary<BFDConstants.CustomizableItemsEnum, GameObject> Get_CustomizableItems()
        {
            return customizableItems;
        }


        public Transform Get_HatPivot()
        {
            return hat_Pivot;
        }
        public Transform Get_GlassesPivot()
        {
            return glasses_Pivot;
        }
        public Transform Get_ShoeLeftPivot()
        {
            return shoe_left_Pivot;
        }
        public Transform Get_ShoeRightPivot()
        {
            return shoe_right_Pivot;
        }
    }
}
