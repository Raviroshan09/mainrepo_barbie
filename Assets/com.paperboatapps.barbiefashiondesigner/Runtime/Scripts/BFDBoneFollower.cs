using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public class BFDBoneFollower : MonoBehaviour
    {

        [SerializeField] private Vector3 posOffset;
        [SerializeField] private float rotOffset;

        void Awake()
        {
            transform.localPosition = posOffset;
            transform.localRotation = Quaternion.Euler(0, 0, rotOffset);
        }

        // void Update()
        // {
        //     transform.localPosition = posOffset;
        //     transform.localRotation = Quaternion.Euler(0, 0, rotOffset);
        // }
    }
}
