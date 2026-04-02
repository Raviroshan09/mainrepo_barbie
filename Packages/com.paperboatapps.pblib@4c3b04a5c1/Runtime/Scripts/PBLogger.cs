using System.Runtime.InteropServices;
using UnityEngine;

namespace pblib {
        public class PBLogger  {
        public static void log(string message)
        {

#if UNITY_EDITOR
        Debug.Log(message);
#elif UNITY_IOS
        _debugLog(message);
#elif UNITY_ANDROID
		AndroidJNI.AttachCurrentThread();
        AndroidJavaClass jc = new AndroidJavaClass("com.paperboatapps.PBLogger");
        if(jc != null) jc.CallStatic("logUnity",message);
        else Debug.Log(message);
		// AndroidJNI.DetachCurrentThread();
#endif
        }

        public static string GetLogFilePath() {
#if UNITY_EDITOR
        return null;
#elif UNITY_IOS
        return _getLogFilePath();
#elif UNITY_ANDROID
        AndroidJavaClass jc = new AndroidJavaClass("com.paperboatapps.PBLogger");
        return jc.CallStatic<string>("getLogFilePath");
#endif
        }

#if UNITY_IOS
        [DllImport("__Internal")]
        private static extern void _debugLog(string message);
        [DllImport("__Internal")]
        private static extern string _getLogFilePath();
#endif
    }
}

