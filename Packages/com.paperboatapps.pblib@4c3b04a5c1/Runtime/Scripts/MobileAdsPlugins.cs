using UnityEngine;
using System;
using pingak9;
using System.Runtime.InteropServices;
using AOT;

namespace pblib {

	public delegate void MobileAdsCallback();
	public class MobileAdsPlugins {
		private static MobileAdsCallback _OnAdSuccessCallback;
		private static MobileAdsCallback _OnErrorCallback;
		private static MobileAdsCallback _OnAdDismissCallback;

		private static bool isAdSuccess = false;

		#region Sub Games Rewarded ads handling
		private static bool isRewardedfromVideoAd = false;
		public static bool IsRewaderdFromVideoAd {
			get => isRewardedfromVideoAd;
			set => isRewardedfromVideoAd = value;
		}
		#endregion

		#if UNITY_ANDROID
		private const string className = "com.paperboatapps.MobileAdsHandler";
		public class MobileAdsListener : AndroidJavaProxy {
			public MobileAdsListener() : base("com.paperboatapps.MobileAdsListener") {}

			public void onAdDismiss(){
				PBLogger.log("[MobileAdsListener::onAdDismiss]");
				MobileAdsPlugins.OnAdDismissCallback();
			}

        	void onAdSuccess(){
				PBLogger.log("[MobileAdsListener::onAdSuccess]");
				MobileAdsPlugins.OnRewardAdSuccess();
			}

        	void onAdNotReady() {
				PBLogger.log("[MobileAdsListener::onAdNotReady]");
			}

        	void onAdError() {
				PBLogger.log("[MobileAdsListener::onAdError]");
				MobileAdsPlugins.OnRewardError();
			}
		}
		#endif

		public static void InitialiseADMob() {

#if UNITY_EDITOR
#elif UNITY_IOS
			_InitialiseADMob();
			_SetAdDismissDelegate(OnAdDismissCallback);
			_SetErrorDuringPresentingDelegate(OnErrorDuringPresenting);
#else
			PBLogger.log("MobileAdsPlugins::InitialiseADMob");
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("initialize");
			} catch (Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}

#endif
		}

		/// <summary>
		/// To show skippable interstital ads.
		/// </summary>
		/// <param name="onInterstitialFinish"></param>
		public static void ShowInterstitial(MobileAdsCallback onInterstitialFinish, string gameNameAnalytics, string subGameNameAnalytics) {
			isAdSuccess = true;
			_OnAdDismissCallback = onInterstitialFinish;
			_OnAdSuccessCallback = onInterstitialFinish;
			_OnErrorCallback = onInterstitialFinish;

#if UNITY_EDITOR
			_OnAdSuccessCallback();
#elif UNITY_IOS
			_ShowInterstitial(OnAdDismissCallback, gameNameAnalytics, subGameNameAnalytics);
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("showInterstitialAd",new MobileAdsListener());
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
		}

		/// <summary>
		/// To show skippable rewarded ads.
		/// </summary>
		/// <param name="successCallback"></param>
		/// <param name="errorCallback"></param>
		private static void ShowRewardedInterstitial(MobileAdsCallback successCallback, MobileAdsCallback errorCallback) {
			isAdSuccess = false;
			_OnAdSuccessCallback = successCallback;
			_OnErrorCallback = errorCallback;
#if UNITY_EDITOR
			_OnAdSuccessCallback();

#elif UNITY_IOS
			_ShowRewardedInterstitial(OnAdDismissCallback, OnRewardedInterstitialSuccessCallback, OnRewardedInterstitialError);
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("showRewardedAd",new MobileAdsListener());
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
		}

		public static bool IsRewardedAdReady() {
			bool adReady = false;
#if UNITY_EDITOR

#elif UNITY_IOS
			adReady = _IsRewardedAdReady();
#else
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				adReady = jc.CallStatic<AndroidJavaObject>("getInstance").Call<bool>("isRewardedAdReady");
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
			return adReady;
		}

		public static bool IsInterstitialAdReady() {
			bool adReady = false;
#if UNITY_EDITOR

#elif UNITY_IOS
			adReady = _IsInterstitialAdReady();
#else
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				adReady = jc.CallStatic<AndroidJavaObject>("getInstance").Call<bool>("isInterstitialAdReady");
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
			return adReady;
		}

		/// <summary>
		/// To show non skippable rewardad ads.
		/// </summary>
		/// <param name="successCallback"></param>
		/// <param name="errorCallback"></param>
		public static void ShowRewardAd(MobileAdsCallback adDismissCallback, MobileAdsCallback successCallback, MobileAdsCallback errorCallback, string gameNameAnalytics, string subGameNameAnalytics) {
			isAdSuccess = false;
			_OnAdDismissCallback = adDismissCallback;
			_OnAdSuccessCallback = successCallback;
			_OnErrorCallback = errorCallback;
#if UNITY_EDITOR
			_OnAdSuccessCallback();
#elif UNITY_IOS
			_ShowRewardedAd(OnAdDismissCallback, OnRewardAdSuccess, OnRewardError, gameNameAnalytics, subGameNameAnalytics);
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("showRewardedAd",new MobileAdsListener());
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
		}

		/// <summary>
		/// Refresh Ads will create discard the current ads and update it with new ads.
		/// </summary>
		public static void RefreshAds() {
			PBLogger.log("MobileAdsPlugins::RefreshAds check invoked");
#if UNITY_EDITOR

#elif UNITY_IOS
			_RefreshAds();
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("refreshAds");
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
		}

#if UNITY_IOS
		[DllImport("__Internal")]
		private static extern void _SetAdDismissDelegate(MobileAdsCallback callback);

		[DllImport("__Internal")]
		private static extern void _SetErrorDuringPresentingDelegate(MobileAdsCallback callback);

		[DllImport("__Internal")]
		private static extern void _InitialiseADMob();

		[DllImport("__Internal")]
		private static extern void _ShowRewardedInterstitial(MobileAdsCallback adFinishCallback, MobileAdsCallback onSuccess, MobileAdsCallback adsNotReady);

		[DllImport("__Internal")]
		private static extern bool _IsInterstitialAdReady();

		[DllImport("__Internal")]
		private static extern void _ShowInterstitial(MobileAdsCallback adFinishCallback, string gameNameAnalytics, string subGameNameAnalytics);

		[DllImport("__Internal")]
		private static extern bool _IsRewardedAdReady();

		[DllImport("__Internal")]
		private static extern void _ShowRewardedAd(MobileAdsCallback adFinishCallback, MobileAdsCallback onSuccess, MobileAdsCallback adsNotReady, string gameNameAnalytics, string subGameNameAnalytics);

		[DllImport("__Internal")]
		private static extern void _RefreshAds();
#endif

		[MonoPInvokeCallback(typeof(MobileAdsCallback))]
		public static void OnAdDismissCallback() {
			UnityMainThreadDispatcher.Instance.Enqueue(() => {
				if (isAdSuccess) {
					_OnAdDismissCallback();
				} else {
					_OnErrorCallback();
				}
			});
		}

		[MonoPInvokeCallback(typeof(MobileAdsCallback))]
		public static void OnInterstitialNotReadyCallback() {
			_OnErrorCallback();
		}

		[MonoPInvokeCallback(typeof(MobileAdsCallback))]
		public static void OnRewardedInterstitialError() {
			Debug.Log("OnRewardedAdNotReady:");
			NativeDialog.OpenDialog("", "Rewards not Ready", "ok", () => {
				_OnErrorCallback();
			});
		}

		[MonoPInvokeCallback(typeof(MobileAdsCallback))]
		public static void OnRewardedInterstitialSuccessCallback() {
			Debug.Log("OnRewardedInterstitialAdSuccess:");
			isAdSuccess = true;
		}

		[MonoPInvokeCallback(typeof(MobileAdsCallback))]
		public static void OnErrorDuringPresenting() {
			Debug.Log("OnErrorDuringPresenting: ");
		}

		[MonoPInvokeCallback(typeof(MobileAdsCallback))]
		public static void OnRewardError() {
			Debug.Log("OnRewardedAdNotReady:");
			NativeDialog.OpenDialog("", "Rewards not Ready", "ok", () => {
				_OnErrorCallback();
			});
		}

		[MonoPInvokeCallback(typeof(MobileAdsCallback))]
		public static void OnRewardAdSuccess() {
			Debug.Log("OnRewardAdSuccess:");
			isAdSuccess = true;
			UnityMainThreadDispatcher.Instance.Enqueue(() => { _OnAdSuccessCallback(); });
		}

	}

}