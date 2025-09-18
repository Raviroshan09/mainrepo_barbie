using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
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

        public void SetLocalPosition()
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


// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;

// namespace BarbieFashionDesigner
// {
//     public class BFDBoneFollower : MonoBehaviour
//     {

//         [SerializeField] private Vector3 posOffset;
//         [SerializeField] private float rotOffset;

//         public bool isTestMode = false;

//         [SerializeField] private Transform hipBone;

//         private float originalY;
//         private float originalZ;

//         Vector2 localPos;

//         void Awake()

//         {
//             localPos = transform.localPosition;
//             transform.localPosition = posOffset;
//             transform.localRotation = Quaternion.Euler(0, 0, rotOffset);

//             originalY = transform.position.y;
//             originalZ = transform.position.z;
//         }

//         public void SetLocalPosition()
//         {
//             transform.localPosition = posOffset;
//             transform.localRotation = Quaternion.Euler(0, 0, rotOffset);
//         }

//         // void Update()
//         // {
//         //     transform.localPosition = posOffset;
//         //     transform.localRotation = Quaternion.Euler(0, 0, rotOffset);
//         // }

//         void LateUpdate()   // run after animation
//         {
//             if (!isTestMode) return;
//             if (hipBone == null) return;


//             Vector3 _localPos = transform.InverseTransformPoint(hipBone.position);
//             localPos.x = _localPos.x;

//             transform.localPosition = localPos;
//         }
//     }
// }

