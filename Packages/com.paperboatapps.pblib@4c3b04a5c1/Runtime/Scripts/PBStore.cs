using System;

namespace pblib
{
    public class PBStore
    {
        public delegate void ShowPurchasePopup(bool playVo);

        public static event ShowPurchasePopup ShowStoreEvent;

        public static void ShowStoreWithVO()
        {
            ShowStoreEvent.Invoke(true);
        }

        public static void ShowStore()
        {
            ShowStoreEvent.Invoke(false);
        }
    }
}