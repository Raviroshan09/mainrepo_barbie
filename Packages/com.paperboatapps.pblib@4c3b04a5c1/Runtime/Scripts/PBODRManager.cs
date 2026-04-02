using System;
using UnityEngine;
using System.Runtime.InteropServices;
using Defective.JSON;
using AOT;

namespace pblib {
	public enum PBODRDownloadStatus {
		UNKNOWN,
		DOWNLOADING,
		CANCELLED,
		FAILED,
		SUCCESSFULL
	}

	public delegate void ResourceAvailableCallback (string tag, bool status);
	public class PBODRManager : MonoBehaviour {
		private static PBODRManager _sharedInstance;

		private static ResourceAvailableCallback _callback;

		//The string dll should match the name of your plugin
#if UNITY_IOS
		const string dll = "__Internal";
#else
		private const string className = "com.paperboatapps.PBDownloadManager";
#endif

		private void Awake () {
			if(_sharedInstance == null) {
				_sharedInstance = this;
#if UNITY_EDITOR
#elif UNITY_IOS
				set_delegate(CheckIfResourceAvailableCallback);
#endif
			}
		}

		public static PBODRManager Instance {
			get {
				return _sharedInstance;
			}
		}



		public void CheckIfResourcesAvailable (string tag, string folderName, ResourceAvailableCallback callback) {

			_callback = callback;
#if UNITY_EDITOR
			callback(tag, true);
#elif USE_IOS_ODR
			_checkIfResourcesAvailable(tag, folderName);
#elif USE_GOOGLE_PAD
			AndroidJavaClass jc = new AndroidJavaClass(className);
            if(jc != null)
                callback(tag, jc.CallStatic<AndroidJavaObject>("getInstance").Call<bool>("checkIfResourcesAvailable",tag));
#else
			callback(tag, true);
#endif
		}

		public void StartDownload (string tag) {
#if UNITY_EDITOR
#elif UNITY_IOS
			_startDownload(tag);
#elif UNITY_ANDROID
			AndroidJavaClass jc = new AndroidJavaClass(className);
            if(jc != null)
                jc.CallStatic<AndroidJavaObject>("getInstance").Call("startDownload",tag);
#endif
		}

		public void CancelDownload (string tag) {
#if UNITY_EDITOR
#elif UNITY_IOS
			_cancelDownload(tag);
#elif UNITY_ANDROID
			AndroidJavaClass jc = new AndroidJavaClass(className);
            if(jc != null)
                jc.CallStatic<AndroidJavaObject>("getInstance").Call("cancelDownload",tag);
#endif
		}

		public float DownloadProgress (string tag) {
			float progress = 0;
#if UNITY_EDITOR
#elif UNITY_IOS
			progress = _downloadProgress(tag) / 100.0f;
#elif UNITY_ANDROID
			AndroidJavaClass jc = new AndroidJavaClass(className);
            if(jc != null)
                progress = jc.CallStatic<AndroidJavaObject>("getInstance").Call<float>("downloadProgress",tag);
#endif
			return progress;
		}

		public int DownloadStatus (string tag) {
			int downloadStatus = 0;
#if UNITY_EDITOR
#elif UNITY_IOS
			downloadStatus = _downloadStatus(tag);
#elif UNITY_ANDROID
			AndroidJavaClass jc = new AndroidJavaClass(className);
            if(jc != null)
                downloadStatus = jc.CallStatic<AndroidJavaObject>("getInstance").Call<int>("getAssetPackState",tag);
#endif
			return downloadStatus;
		}

		public string DownloadError (string tag) {
			string error = "";
#if UNITY_EDITOR
#elif UNITY_IOS
			error = _downloadError(tag);
#elif UNITY_ANDROID
			AndroidJavaClass jc = new AndroidJavaClass(className);
            if(jc != null)
                error = jc.CallStatic<AndroidJavaObject>("getInstance").Call<string>("downloadError",tag);
#endif

			return error;
		}

		public void ReleaseResources () {
#if UNITY_EDITOR
#elif UNITY_IOS
			_releaseResources();
#endif
		}

		public string GetResourcesPath (string tag) {
			string path = "";
#if UNITY_IOS
			_ = tag;
#elif UNITY_ANDROID
			AndroidJavaClass jc = new AndroidJavaClass(className);
            if(jc != null)
                path = jc.CallStatic<AndroidJavaObject>("getInstance").Call<string>("getAbsoluteAssetPath",tag);
#endif
			return path;
		}


#if UNITY_IOS

		[MonoPInvokeCallback(typeof(ResourceAvailableCallback))]
		public static void CheckIfResourceAvailableCallback (string tag, bool isAvailable) {
			if(_callback != null) {
				PBLogger.log($"CheckIfResourceAvailableCallback tag : {tag} isAvailable : {isAvailable}");
				_callback(tag, isAvailable);
			}
		}
#endif


#if UNITY_IOS
		[DllImport(dll)]
		private static extern void set_delegate (ResourceAvailableCallback callback);
		[DllImport(dll)]
		private static extern void _checkIfResourcesAvailable (string tag, string folderName);
		[DllImport(dll)]
		private static extern void _startDownload (string tag);
		[DllImport(dll)]
		private static extern void _cancelDownload (string tag);
		[DllImport(dll)]
		private static extern float _downloadProgress (string tag);
		[DllImport(dll)]
		private static extern int _downloadStatus (string tag);
		[DllImport(dll)]
		private static extern string _downloadError (string tag);
		[DllImport(dll)]
		private static extern void _releaseResources ();

#endif
	}
}
