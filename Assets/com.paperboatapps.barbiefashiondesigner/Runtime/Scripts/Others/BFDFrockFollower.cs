using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDFrockFollower : MonoBehaviour
    {
        [Header("References")]
        public Transform leftThigh;   // assign in inspector
        public Transform rightThigh;  // assign in inspector
        public Transform frockHolder; // assign in inspector (your empty object)

        [Header("Settings")]
        public float rotationOffset = -90f; // tweak until frock looks correct in default pose

        // void LateUpdate()
        // {
        //     if (leftThigh == null || rightThigh == null || frockHolder == null)
        //         return;

        //     float rotA = leftThigh.localEulerAngles.z;
        //     float rotB = rightThigh.localEulerAngles.z;

        //     float finalRotZ = (rotA + rotB) / 2f + rotationOffset;
        //     frockHolder.localRotation = Quaternion.Euler(0, 0, finalRotZ);


    }
}



