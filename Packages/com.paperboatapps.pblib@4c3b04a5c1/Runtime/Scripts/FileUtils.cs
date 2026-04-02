using UnityEngine;
using System.Runtime.InteropServices;

namespace pblib {
    public static class FileUtils {
#if UNITY_IOS
		const string dll = "__Internal";
#endif

        public static bool IsFileExist(string filePath) {
#if UNITY_EDITOR
            return false;
#elif UNITY_IOS
            return _isFileExist(filePath);
#elif UNITY_ANDROID
			return true;
#endif
        }

#if UNITY_IOS
        [DllImport(dll)]
		private static extern bool _isFileExist (string filePath);
#endif
    }
}