using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDCharacterBody : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Transform rootBone_Char;

        [Space]
        [SerializedDictionary("Enum", "Item Pivot")]
        [SerializeField] private SerializedDictionary<BFDConstants.CustomizableItemsEnum, GameObject> customizableItems;

        [Space]
        [SerializeField] private Transform shoe_left_Pivot;
        [SerializeField] private Transform shoe_right_Pivot;

        BFDBarbieFace barbieFace;
        [SerializeField] private Transform hipBone;
        [SerializeField] private Transform frockHolder;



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
            return GetComponent<BFDBarbieAppearance>().mFace.GetComponent<BFDBarbieFace>().Get_HatPivot();
        }
        public Transform Get_GlassesPivot()
        {
            return GetComponent<BFDBarbieAppearance>().mFace.GetComponent<BFDBarbieFace>().Get_GlassesPivot();
        }
        public Transform Get_ShoeLeftPivot()
        {
            return shoe_left_Pivot;
        }
        public Transform Get_ShoeRightPivot()
        {
            return shoe_right_Pivot;
        }
        public Transform Get_HipBone()
        {
            return hipBone;
        }
        public Transform Get_FrockHolder()
        {
            return frockHolder;
        }

        public void PauseAnimator(bool pause)
        {
            if (pause)
            {
                animator.speed = 0;
            }
            else
            {
                animator.speed = 1;
            }
        }
    }
}
