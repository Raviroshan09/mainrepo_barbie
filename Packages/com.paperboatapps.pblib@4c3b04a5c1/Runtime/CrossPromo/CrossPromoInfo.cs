using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using pblib;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;


namespace pblib {

	public class CrossPromoInfo : MonoBehaviour {

		private static readonly List<string> listOfStandaloneApps = new();

		private const string kNumInitialised = "numInitialised";
		private const string kLastStoreLaunchedIndex = "LastStoreLaunchedIndex";

		bool isAndroid = false;
		[System.Serializable]
		public struct AppStoreDetails {
			public string name;
			public GameObject spine; 
			public string launchURL;
			public string productURL;
			public string productID;
			public string packagename;
		}

		[SerializeField] private CrossPromoConfig crossPromoOrderConfig;
		[SerializeField] GameObject downloadIcon;
		public List<AppStoreDetails> appDetails;

		AppStoreDetails currentAppDetails;
		bool canShowCrossPromo;

		protected static bool isClicked;
		int numTimesInitialised = 0;

		private void Awake() {

#if UNITY_IOS
			isAndroid = false;
#elif UNITY_ANDROID
			isAndroid = true;
#endif
			isClicked = false;

			numTimesInitialised = PBPlayerPrefs.GetInt(kNumInitialised, 0);
			numTimesInitialised++;
			Debug.Log("CrossPromoInfo : Num time Initialised = " + numTimesInitialised);
			PBPlayerPrefs.SetInt(kNumInitialised, numTimesInitialised);

			CheckCrossPromoVisibility();
			if (downloadIcon != null) {
				RectTransform downloadIconTransform = downloadIcon.GetComponent<RectTransform>();
				downloadIconTransform.DOKill();
				if (!DeviceInfo.IsPhone) {
					downloadIconTransform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
					downloadIconTransform.anchoredPosition = new Vector2(80, -80);
				} else {
					downloadIconTransform.anchoredPosition = new Vector2(120, -180);
				}
				float fromScale = downloadIconTransform.localScale.x;
				float toScale = fromScale * 1.15f;
				Sequence sequence = DOTween.Sequence();
				sequence.Append(downloadIconTransform.DOScale(new Vector3(toScale, toScale), 0.5f).SetEase(Ease.InSine));
				sequence.Append(downloadIconTransform.DOScale(new Vector3(fromScale, fromScale), 0.5f).SetEase(Ease.InSine));
				sequence.Play().SetLoops(-1);
			}
		}

		private void UpdateConfig() {
			crossPromoOrderConfig.UpdateOrderListFromConfig();
			listOfStandaloneApps.Clear();
			PrintStaticList();
#if UNITY_IOS
			foreach (string gameName in crossPromoOrderConfig.appStoreDetails) {
#elif UNITY_ANDROID
			foreach (string gameName in crossPromoOrderConfig.playStoreDetails) {
#endif
				foreach (AppStoreDetails details in appDetails) {
					if (details.name == gameName) {
						listOfStandaloneApps.Add(gameName);
					}
				}
			}
		}

		public void CheckCrossPromoVisibility() {
			UpdateConfig();
			SetCurrentAppToDownload();
#if UNITY_EDITOR
			if (PBAppConfig.Instance.IsCrossPromoEnabled() && !User.Instance.IsMember && !User.Instance.WasMember && canShowCrossPromo) {
#else
			if (PBAppConfig.Instance.IsCrossPromoEnabled() && !User.Instance.IsMember && !User.Instance.WasMember && canShowCrossPromo) {
#endif
				gameObject.SetActive(true);
			} else {
				gameObject.SetActive(false);
				RemoveClickListeners();
			}
		}

		public void SetCurrentAppToDownload() {
			ReInitialise();

			if (PBAppConfig.Instance.IsCrossPromoCyclingEnabled()) {
				//--Updating the appDetails list, removing unwanted cross promos by comparing it with the remote config list
				List<AppStoreDetails> tempAppStoreDetails = new List<AppStoreDetails>();
				foreach(string app in listOfStandaloneApps) {
					foreach(AppStoreDetails appStore in appDetails) {
						if(app == appStore.name) {
							tempAppStoreDetails.Add(appStore);
							break;
						}
					}
				}
				if(tempAppStoreDetails.Count != 0) {
					appDetails.Clear();
					appDetails = tempAppStoreDetails;
				}

				//-------//

				//--Fetch the last saved storeDisplayIndex
				int storeDisplayOrderIndex = PBPlayerPrefs.GetInt(kLastStoreLaunchedIndex, 0);
				PBLogger.log("CrossPromoInfo::SetCurrentAppToDownload : storeDisplayIndex from player prefs " + storeDisplayOrderIndex);
				Debug.Log("CrossPromoInfo::SetCurrentAppToDownload : storeDisplayIndex from player prefs " + storeDisplayOrderIndex);
				//--Update the storeDisplay index if the icon has been shown 3 times
#if UNITY_EDITOR
				if (PBPlayerPrefs.GetInt(kNumInitialised, 0) >= 1) {
#else
				if (PBPlayerPrefs.GetInt(kNumInitialised, 0) >= 3) {
#endif
					PBPlayerPrefs.SetInt(kNumInitialised, 0);
					storeDisplayOrderIndex++;
					if (storeDisplayOrderIndex >= appDetails.Count) {
						storeDisplayOrderIndex = 0;
					}
				}
				//--------//
				//--Find the next StoreIndex to display if it has already been downloaded
				for (int displayOrderIndex = 0; displayOrderIndex < appDetails.Count; displayOrderIndex++) {
					if (storeDisplayOrderIndex >= listOfStandaloneApps.Count) {
						storeDisplayOrderIndex = 0;
					}
					PBLogger.log("CrossPromoInfo::SetCurrentAppToDownload : storeDisplayIndex : " + storeDisplayOrderIndex + " DisplayOrderIndex:" + displayOrderIndex + "App details count : " + appDetails.Count);
					if (!IsAppDownloaded(appDetails[storeDisplayOrderIndex])) {
						break;
					}
					storeDisplayOrderIndex++;
				}
				//-----//
				//resetting the storeDisplay Index.
				if (storeDisplayOrderIndex >= appDetails.Count) {
					storeDisplayOrderIndex = 0;
				}
				PBLogger.log("CrossPromoInfo::SetCurrentAppToDownload : storeDisplayIndex looping " + storeDisplayOrderIndex);
				//Display the StoreDisplay index if it has not been downloaded.
				if (!IsAppDownloaded(appDetails[storeDisplayOrderIndex])) {
					canShowCrossPromo = true;
					currentAppDetails = appDetails[storeDisplayOrderIndex];
					currentAppDetails.spine.SetActive(true);
					PBPlayerPrefs.SetInt(kLastStoreLaunchedIndex, storeDisplayOrderIndex);
					PBLogger.log("CrossPromoInfo::SetCurrentAppToDownload After Display: storeDisplayIndex" + storeDisplayOrderIndex);
					GetComponent<Button>().onClick.AddListener(OnClicked);
				}
			} else {
				foreach (string app in listOfStandaloneApps) {
					foreach (AppStoreDetails details in appDetails) {
						if (app == details.name) {
							Debug.Log("CrossPromoInfo : App Name : " + details.name);
							if (!IsAppDownloaded(details) && currentAppDetails.name.Equals("")) {
								Debug.Log("CrossPromoInfo : " + details.name + " is not downloaded and Icon is currently active.");
								canShowCrossPromo = true;
								details.spine.SetActive(true);
								currentAppDetails = details;

								GetComponent<Button>().onClick.AddListener(OnClicked);
								break;
							}
						}

					}
				}
			}
		}

		void GetStoreIndexToDisplay () {
			if (PBPlayerPrefs.GetInt(kLastStoreLaunchedIndex, 0) > listOfStandaloneApps.Count) {
				PBPlayerPrefs.SetInt(kNumInitialised, 0);
				PBPlayerPrefs.SetInt(kLastStoreLaunchedIndex, 0);
			}
		}

		void ReInitialise() {
			canShowCrossPromo = false;

			//reset spine visibility.
			foreach (AppStoreDetails details in appDetails) {
				details.spine.SetActive(false);
			}



			//Reverse the order of app name in the static list
			//if (PBPlayerPrefs.GetInt(kNumInitialised) == 3) {
			//	PBPlayerPrefs.SetInt(kNumInitialised, 0);
			//	MoveFirstElementToLast();

			//}

			//Print the elements in the static list
			foreach (string str in listOfStandaloneApps) {
				Debug.Log("CrossPromoInfo : StandAlone app : " + str);
			}

			currentAppDetails.name = "";
		}

		public bool IsAppDownloaded(AppStoreDetails details) {
#if UNITY_IOS
			if (DeviceInfo.CanOpenURL(details.launchURL)) {
#elif UNITY_ANDROID
			if (DeviceInfo.CanOpenURL(details.packagename)) {
#endif
				Debug.Log("CrossPromoInfo : " + details.name + " is downloaded already.");
				if(PBPlayerPrefs.GetBool(details.name + "CrossPromoTapped") && !PBPlayerPrefs.GetBool(details.name + "Installed")) {
					PBAnalytics.Instance.TrackEventWithProps(KConstants.kCrossPromoAppInstalledEvent, new Dictionary<string, string> { { "appName", details.name }, { "appId", isAndroid ? details.packagename : details.productID } });
					PBPlayerPrefs.SetBool(details.name + "Installed", true);
				} else {
					PBPlayerPrefs.SetBool(GetIconTappedKey(), false);
				}
				return true;
			}
			return false;

		}

		void MoveFirstElementToLast() {
			if (listOfStandaloneApps.Count > 0) {
				string firstElement = listOfStandaloneApps[0];
				listOfStandaloneApps.RemoveAt(0);
				listOfStandaloneApps.Add(firstElement);
			}
			PrintStaticList();
		}

		void PrintStaticList() {
#if UNITY_EDITOR
			int index = 0;
			foreach (string str in listOfStandaloneApps) {
				Debug.Log("Element at " + index + " : " + str);
				index++;
			}
#endif
		}

		public AppStoreDetails GetCurrentStoreDetails() {
			return currentAppDetails;
		}

		public virtual void OnClicked() {
			if (isClicked) {
				return;
			}
			isClicked = true;

			PBAudioManager.Instance.PlayButtonClickSFX();

			Debug.Log(GetIconTappedKey());
			PBPlayerPrefs.SetBool(GetIconTappedKey(), true);
			PBAnalytics.Instance.TrackEventWithProps(KConstants.kCrossPromoIconClickedEvent, new Dictionary<string, string> { { "appName", currentAppDetails.name }, { "appId", isAndroid ? currentAppDetails.packagename : currentAppDetails.productID } });
			CrossPromotionalLauncher.Create(this, () => {
				isClicked = false;
			});
		}

		public string GetIconTappedKey() {
			string key = currentAppDetails.name + "CrossPromoTapped";
			return key;
		}

		public void RemoveClickListeners() {
			GetComponent<Button>().onClick.RemoveAllListeners();
		}

		public void CheckAppInstalledStatus() {
			Debug.Log("CrossPromoInfo : Current app " + currentAppDetails.name);
			if (DeviceInfo.CanOpenURL(isAndroid ? currentAppDetails.packagename : currentAppDetails.launchURL) && PBPlayerPrefs.GetBool(GetIconTappedKey()) ) {
				PBAnalytics.Instance.TrackEventWithProps(KConstants.kCrossPromoAppInstalledEvent, new Dictionary<string, string> { { "appName", currentAppDetails.name }, { "appId", isAndroid ? currentAppDetails.packagename : currentAppDetails.productID } });
			}
		}

		/// <summary>
		/// Callback to handle when user comes back from the store page
		/// </summary>
		public void OnCallbackFromStore() {
			if (!canShowCrossPromo)
				return;
			Debug.Log("CrossPromoInfo::OnCallbackFromStore" + currentAppDetails.name);
			if (IsAppDownloaded(currentAppDetails)) {//(DeviceInfo.CanOpenURL(currentAppDetails.launchURL)) {
				int nextStoreLaunchIndex = PBPlayerPrefs.GetInt(kLastStoreLaunchedIndex, 0) + 1;
				if(nextStoreLaunchIndex >= listOfStandaloneApps.Count) {
					nextStoreLaunchIndex = 0;
				}
				PBPlayerPrefs.SetInt(kLastStoreLaunchedIndex, nextStoreLaunchIndex);
				PBPlayerPrefs.SetInt(kNumInitialised, 0);
				PBLogger.log("CrossPromoInfo :: Next storeLaunchIndex : " + nextStoreLaunchIndex);
			} else {
				PBPlayerPrefs.SetBool(GetIconTappedKey(), false);
			}
			CheckCrossPromoVisibility();
		}

		/*void ShuffleList(List<string> list) {
			int n = list.Count;
			System.Random random = new System.Random();

			// Iterate through the list in reverse order
			for (int i = n - 1; i > 0; i--) {
				// Generate a random index within the remaining unshuffled elements
				int randIndex = random.Next(0, i + 1);

				// Swap the elements at i and randIndex
				string temp = list[i];
				list[i] = list[randIndex];
				list[randIndex] = temp;
			}
		}*/
	}
}

