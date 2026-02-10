using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using VContainer;

namespace BarbieFashionDesigner
{

    public class BFDSpriteButton : MonoBehaviour, IPointerDownHandler
    {
        [Inject] private BFDScreenBlocker _screenBlocker;

        private BFDScreenBlocker ScreenBlocker => _screenBlocker != null ? _screenBlocker : BFDScreenBlocker.instance;

        public UnityEvent onClick;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (ScreenBlocker.IsScreenBlockerActive())
            {
                Debug.Log("Screen Blocker is active, ignoring click.");
                return;
            }
            print("Firing click event" + gameObject.name);
            onClick?.Invoke();
        }
    }
}
