using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDBarbieFace : MonoBehaviour
    {
        [SerializeField] private BFDConstants.Ethnicity ethnicity;
        [SerializeField] private Transform hatPivot;
        [SerializeField] private Transform glassesPivot;

        GameObject africanHairBun;

        void Awake()
        {
            if (ethnicity == BFDConstants.Ethnicity.African)
            {
                africanHairBun = transform.GetChild(1).GetChild(1).gameObject;
            }
        }

        public Transform Get_HatPivot()
        {
            return hatPivot;
        }

        public Transform Get_GlassesPivot()
        {
            return glassesPivot;
        }


        /// <summary>
        /// This method activates or deactivates the African hair bun
        /// </summary>
        /// <param name="isActive"></param>
        public void Alter_AfricanHairBun(bool isActive)
        {
            if (africanHairBun != null && ethnicity == BFDConstants.Ethnicity.African)
            {
                africanHairBun.SetActive(isActive);
            }
        }
    }
}
