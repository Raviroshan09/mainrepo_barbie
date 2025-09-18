using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDShadow : MonoBehaviour
    {
        [SerializeField] private Transform leftFoot;
        [SerializeField] private Transform rightFoot;

        float startY;
        float startZ;

        void Awake()
        {
            // Store starting Y/Z so only X will move
            startY = transform.localPosition.y;
            startZ = transform.localPosition.z;
        }

        void LateUpdate()     // run after Animator moves bones
        {
            if (leftFoot == null || rightFoot == null) return;

            // Average X position of both feet
            float midX = (leftFoot.position.x + rightFoot.position.x) * 0.5f;
            midX = transform.parent.InverseTransformPoint(new Vector3(midX, 0, 0)).x;
            // Apply: only change X, keep Y/Z fixed
            transform.localPosition = new Vector3(midX, startY, startZ);
        }
    }
}
