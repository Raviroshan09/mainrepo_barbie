using System.Collections;
using DG.Tweening;
using pingak9;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace pblib {
	public class CrossPromotionalLauncher : MonoBehaviour {
		[SerializeField] private Image blueScreen;
		[SerializeField] private GameObject loaderObj;

		public delegate void OnLauncherClosedCallback();
		private OnLauncherClosedCallback LauncherClosedCallback;

		public delegate void OnAppDownloadedSuccessfullyDelegate();
		public static event OnAppDownloadedSuccessfullyDelegate AppDownloadedSuccessfullyEvent;

		string productURL, productID, packagename;

		private void OnEnable() {
			Debug.Log("CrossPromotionalLauncher : OnEnable() ");
			StartCoroutine(LaunchAppStore());
		}

		public static void Create(CrossPromoInfo info, OnLauncherClosedCallback launcherClosedCallback) {
#if KIDDOPIA
			GameObject gameObject = Instantiate((GameObject)PBAssetBundleManager._Instance.LoadAsset(KConstants.kBaseAppName, KConstants.kBaseBundleName, "Assets/Prefabs/HomeScreen/CrossPromotionalLauncher.prefab"));
			CrossPromotionalLauncher launcher = gameObject.GetComponent<CrossPromotionalLauncher>();
			launcher.productID = info.GetCurrentStoreDetails().productID;
			launcher.productURL = info.GetCurrentStoreDetails().productURL;
			launcher.packagename = info.GetCurrentStoreDetails().packagename;
			launcher.LauncherClosedCallback = launcherClosedCallback;
#endif
		}

		public static void Create(string productid, string producturl, OnLauncherClosedCallback launcherClosedCallback) {
#if KIDDOPIA
			GameObject gameObject = Instantiate((GameObject)PBAssetBundleManager._Instance.LoadAsset(KConstants.kBaseAppName, KConstants.kBaseBundleName, "Assets/Prefabs/HomeScreen/CrossPromotionalLauncher.prefab"));
			CrossPromotionalLauncher launcher = gameObject.GetComponent<CrossPromotionalLauncher>();
			launcher.productID = productid;
			launcher.productURL = producturl;
			launcher.LauncherClosedCallback = launcherClosedCallback;
#endif
		}

		IEnumerator LaunchAppStore() {
			if (Application.internetReachability != NetworkReachability.NotReachable) {
				blueScreen.gameObject.SetActive(true);

				yield return new WaitForSeconds(0);
				Sequence seq = DOTween.Sequence();
				seq.Append(blueScreen.DOFade(1.0f, 0.2f)).OnComplete(() => {
					loaderObj.SetActive(true);
#if UNITY_IOS
					DeviceInfo.OpenStore(productURL, productID, () => {
#elif UNITY_ANDROID
					DeviceInfo.OpenStore(packagename, packagename, () => {
#endif
						loaderObj.SetActive(false);
					}, () => {
						loaderObj.SetActive(false);
						blueScreen.DOFade(0.0f, 0.2f).OnComplete(() => {
							gameObject.SetActive(false);
							Canvas.ForceUpdateCanvases();
							LauncherClosedCallback?.Invoke();
							Invoke(nameof(DismissCallback), 0.1f);
						});
					});
				});
				seq.Play();
			} else {
				LocalizedStringTable commonTable = new LocalizedStringTable { TableReference = "Common" };
				string stdErrorMsg = PBLocalizationManager.Instance.GetLocalizedString(commonTable.GetTable(), "No_Internet_Msg");
				string okMsg = PBLocalizationManager.Instance.GetLocalizedString(commonTable.GetTable(), "OK");
				NativeDialog.OpenDialog("", stdErrorMsg, okMsg, () => {
					gameObject.SetActive(false);
					PBAudioManager.Instance.SetBackgroundVolume(1);
					Canvas.ForceUpdateCanvases();
					LauncherClosedCallback?.Invoke();
				});
			}
		}

		private void DismissCallback() {
			AppDownloadedSuccessfullyEvent?.Invoke();
		}
	}

}

