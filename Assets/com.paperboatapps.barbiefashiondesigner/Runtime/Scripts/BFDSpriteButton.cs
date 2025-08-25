using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace BarbieFashionDesigner
{

    public class BFDSpriteButton : MonoBehaviour, IPointerDownHandler
    {
        public UnityEvent onClick;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (BFDScreenBlocker.instance.IsScreenBlockerActive())
            {
                Debug.Log("Screen Blocker is active, ignoring click.");
                return;
            }
            print("Firing click event" + gameObject.name);
            onClick?.Invoke();
        }
    }
}
