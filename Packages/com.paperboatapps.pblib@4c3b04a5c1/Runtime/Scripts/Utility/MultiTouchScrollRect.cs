using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace pblib
{
    public class MultiTouchScrollRect : ScrollRect
    {
         PointerEventData pointerEventData;

         public override void OnBeginDrag(PointerEventData eventData)
        {
            pointerEventData = null;
            if (pointerEventData == null)
            {
                pointerEventData = eventData;
                base.OnBeginDrag(pointerEventData);
            }
        }

        public override void OnDrag(PointerEventData eventData)
        {
            if (pointerEventData == eventData)
            {
                base.OnDrag(pointerEventData);
            }
        }

        public override void OnEndDrag(PointerEventData eventData)
        {
            if (pointerEventData == eventData)
            {
                base.OnEndDrag(pointerEventData);
                pointerEventData = null;
            }
        }
    }
}
