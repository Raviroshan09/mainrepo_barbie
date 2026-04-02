using System;

using UnityEngine;
using System.Runtime.InteropServices;
using pblib;
using AOT;

namespace pblib
{
	public static class DeviceInfo
	{

		public delegate void DismissCallback();
		private static DismissCallback dismissCallback;
		private static DismissCallback willPresentCallback;
		public static bool IsPhone
		{
			get
			{
#if UNITY_EDITOR
#elif UNITY_IOS
				bool isPhone = SystemInfo.deviceModel.StartsWith("iPhone", StringComparison.Ordinal);
				return isPhone;
#else
#endif
				float aspectRatio = Math.Max(Screen.width, Screen.height) / (float)Math.Min(Screen.width, Screen.height);
				return aspectRatio > 1.7f;
			}
		}

		public static bool IsARKitSupported()
		{
			bool result = false;
#if KIDDOPIA
#if UNITY_EDITOR
#elif UNITY_IOS
			result = _isARKitSupported();
#elif UNITY_ANDROID
			try {
				AndroidJavaClass arCoreCheckerClass = new AndroidJavaClass("com.paperboatapps.ARCoreChecker");
				AndroidJavaObject context = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
				result = arCoreCheckerClass.CallStatic<bool>("checkARCoreSupport", context);
			} catch (Exception e) {
				PBLogger.log($"[DeviceInfo::IsARKitSupported] exception : {e}");
			}
#endif
#endif
			return result;
		}

		public static bool IsAppleAppStore()
		{
			return Application.identifier.Equals("com.paperboatapps.all-in-one");
		}


		public static bool IsAmazonAppStore()
		{
			return Application.identifier.Equals("com.paperboatapps.amazon.kiddopia");
		}

		public static bool CanOpenURL(string url)
		{
			bool result = false;
#if KIDDOPIA
#if UNITY_EDITOR
#elif UNITY_IOS
			result = _canOpenURL(url);
#elif UNITY_ANDROID
			result = _CanOpenAndroidApp(url);
#endif
#endif
			return result;
		}

		public static void LaunchGameByURLScheme(string launchURL) {
#if KIDDOPIA
#if UNITY_IOS
			_LaunchGameByURLScheme(launchURL);
#elif UNITY_ANDROID
			LaunchGameByPackageName(launchURL);
#endif
#endif
		}

		[MonoPInvokeCallback(typeof(DismissCallback))]
		public static void OpenStore(string productURL, string productId, DismissCallback _willPresentCallback, DismissCallback _dismissCallback)
		{
			PBLogger.log($"[DeviceInfo::OpenStore] productURL : {productURL} productId : {productId}");
			willPresentCallback = _willPresentCallback;
			dismissCallback = _dismissCallback;
#if KIDDOPIA
#if UNITY_EDITOR
#elif UNITY_IOS
			_OpenStore(productURL,productId, OnStoreWillPresentCallback, OnStoreDismissCallback);
#elif UNITY_ANDROID
			OpenAndroidStore(productURL);
#endif
#endif
		}

		[MonoPInvokeCallback(typeof(DismissCallback))]
		public static void OnStoreWillPresentCallback()
		{
			PBLogger.log($"[DeviceInfo::OnStoreWillPresentCallback]");
			if (willPresentCallback != null) willPresentCallback.Invoke();
		}

		[MonoPInvokeCallback(typeof(DismissCallback))]
		public static void OnStoreDismissCallback()
		{
			PBLogger.log($"[DeviceInfo::OnStoreDismissCallback]");
			if (dismissCallback != null) dismissCallback.Invoke();
		}

		public static void OpenURL(string url) 
		{
#if KIDDOPIA
#if UNITY_EDITOR || UNITY_ANDROID
			Application.OpenURL(url);
#else
			_OpenURL(url);
#endif
#endif
		}

#if KIDDOPIA
#if UNITY_IOS
			[DllImport ("__Internal")]
			private static extern bool _isARKitSupported ();
			[DllImport ("__Internal")]
			private static extern bool _canOpenURL (string url);
			[DllImport ("__Internal")]
			private static extern void _OpenStore (string productURL, string productId, DismissCallback willPresentCallback, DismissCallback dismissCallback);
			[DllImport("__Internal")]
			private static extern void _LaunchGameByURLScheme(string launchURL);
			[DllImport("__Internal")]
			private static extern void _OpenURL(string url);

#elif UNITY_ANDROID
		public class CrossPromoCallbackProxy : AndroidJavaProxy
        {
            public CrossPromoCallbackProxy() : base("com.paperboatapps.ICrossPromoCallback") { }

            public void onDismiss()
            {
                //PBLogger.log("CrossPromoCallbackProxy::OnDismiss");
                OnStoreDismissCallback();
            }
        }

		private static void OpenAndroidStore(string url)
        {
            AndroidJavaClass unityActivityClass = new AndroidJavaClass("com.paperboatapps.UnityActivity");
            AndroidJavaObject unityActivityObject = unityActivityClass.GetStatic<AndroidJavaObject>("instance");

            unityActivityObject.Call("openStore", url, new CrossPromoCallbackProxy());

            // Don't forget to clean up the Java objects
            unityActivityObject.Dispose();
            unityActivityClass.Dispose();
        }
		private static void LaunchGameByPackageName(string packageName)
        {
			Debug.Log("Launching game with package: " + packageName);
			AndroidJavaClass unityActivityClass = new("com.paperboatapps.UnityActivity");
			AndroidJavaObject unityActivityObject = unityActivityClass.GetStatic<AndroidJavaObject>("instance");

			unityActivityObject.Call("launchGame",packageName);

			// Don't forget to clean up the Java objects
			unityActivityObject.Dispose();
			unityActivityClass.Dispose();
        }

        private static bool _CanOpenAndroidApp(string packageName)
        {
			try {
				using AndroidJavaClass unityActivityClass = new("com.paperboatapps.UnityActivity");
				AndroidJavaObject unityActivityObject = unityActivityClass.GetStatic<AndroidJavaObject>("instance");
				bool isInstalled = unityActivityObject.Call<bool>("isAppInstalled", packageName);

				unityActivityClass.Dispose();
				unityActivityObject.Dispose();

				Debug.Log("IsInstalled = " + isInstalled);
				return isInstalled;
			}
			catch (System.Exception e)
			{
				Debug.LogError("Failed to check if app is installed: " + e.Message);
				return false;
			}
        }
#endif
#endif

	}
}
