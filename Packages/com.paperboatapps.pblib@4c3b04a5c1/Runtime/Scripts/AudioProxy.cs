#if UNITY_IOS
using System.Runtime.InteropServices;
#endif

namespace pblib {
    public static class AudioProxy {
        public static void disableHardwareButton()
        {
#if UNITY_EDITOR
#elif UNITY_IOS
            _SetAudioSession();
#endif
        }
#if UNITY_IOS
        [DllImport("__Internal")]
        private static extern void _SetAudioSession();
#endif
    }
}