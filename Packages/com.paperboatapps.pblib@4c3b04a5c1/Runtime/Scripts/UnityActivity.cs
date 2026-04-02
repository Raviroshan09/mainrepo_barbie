using System;
using UnityEngine;

#if UNITY_IOS
using UnityEngine.iOS;
#endif

namespace pblib {
	public static class UnityActivity {
#if UNITY_ANDROID
		static string className = "com.paperboatapps.UnityActivity";
#endif

		public static void SetOrientation(bool isPortrait) {
			PBLogger.log($"[UnityActivity::SetOrientation] isPortrait : {isPortrait}");
#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("setOrientation", isPortrait);
			} catch (Exception e) {
				PBLogger.log($"[UnityActivity::SetOrientation] error : {e.ToString()}");
			}

#endif
		}

		public static void ShowRatingsPage() {
#if UNITY_IOS
			Device.RequestStoreReview();
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("showRatingsPage");
			} catch (Exception e) {
				PBLogger.log($"[UnityActivity::ShowRatingsPage] error : {e.ToString()}");
			}

#endif
		}

		public static void ExitGame() {
#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("exitGame");
			} catch (Exception e) {
				PBLogger.log($"[UnityActivity::ExitGame] error : {e.ToString()}");
			}
#endif
		}

		public static string GetPrivateWritablePath() {
			string absolutePath = "";
#if UNITY_ANDROID
			try {
				AndroidJavaObject javaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
				AndroidJavaObject fileDir = javaObject.Call<AndroidJavaObject>("getFilesDir");
				absolutePath = fileDir.Call<string>("getAbsolutePath");
				PBLogger.log($"The absolute path : {absolutePath}");
			} catch (Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
			return absolutePath;
		}

		public static byte[] ReadAssetPackFile(string filePath) {
#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				return jc.CallStatic<AndroidJavaObject>("getInstance").Call<byte[]>("readAssetPackFile", filePath);
			} catch (Exception e) {
				PBLogger.log($"[UnityActivity::ReadAssetPackFile] error : {e.ToString()}");
			}
#endif
			return null;
		}
	}
}