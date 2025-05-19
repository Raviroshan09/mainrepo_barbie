using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace BarbieFashionDesinger
{

    public class BFDSpriteButton : MonoBehaviour, IPointerDownHandler

    {
        public UnityEvent onClick;

        public void OnPointerDown(PointerEventData eventData)
        {
            print("Firing click event" + gameObject.name);
            onClick?.Invoke();
        }
    }
}
