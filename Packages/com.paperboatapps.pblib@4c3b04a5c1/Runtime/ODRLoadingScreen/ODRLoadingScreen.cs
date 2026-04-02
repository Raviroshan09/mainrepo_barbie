using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;
using TMPro;
using pingak9;
using System.Collections.Generic;
using System.Collections;
using System;
using ContentDelivery;

namespace pblib {
	public class ODRLoadingScreen : MonoBehaviour {

		static ODRLoadingScreen odrLoadingScreen;
		public static ODRLoadingScreen Instance {
			get {
				if (!odrLoadingScreen) {
					var prefab = PBAssetBundleManager._Instance.LoadAsset<GameObject>(KConstants.kBaseAppName, KConstants.kBaseBundleName, "Packages/com.paperboatapps.pblib/Runtime/ODRLoadingScreen/ODRLoadingObject.prefab");
					var gameObject = Instantiate(prefab);
					odrLoadingScreen = gameObject.GetComponent<ODRLoadingScreen>();
				}
				return odrLoadingScreen;
			}
		}

		public delegate void OnDownloadSuccess();
		public delegate void OnCloseClicked();

		public TextMeshProUGUI progressDots;
		public Slider progressBar;
		OnDownloadSuccess downloadSuccesscallback;
		OnCloseClicked closeCallback;
		public OnDownloadSuccess Callback {
			get {
				return downloadSuccesscallback;
			}
			set {
				downloadSuccesscallback = value;
			}
		}
		string packName;
		public string PackName {
			get {
				return packName;
			}
			set {
				packName = value;
			}
		}

		string folderName;
		public string FolderName {
			get {
				return folderName;
			}
		}

		ContentManager contentManager = ContentManager.Instance;
		PBODRDownloadStatus lastDownloadStatus = PBODRDownloadStatus.UNKNOWN;

		public void Download(string packName, string folderName, OnDownloadSuccess downloadResult, OnCloseClicked onCloseClicked) {
			this.packName = packName;
			this.folderName = folderName;
			gameObject.SetActive(true);
			progressBar.value = 0;
			downloadSuccesscallback = downloadResult;
			closeCallback = onCloseClicked;

			ContentManager.Instance.DownloadContent(packName);
			StartCoroutine("PlayDownloadingAnimation");
		}

		// Update is called once per frame
		void Update() {
			if (packName.Length >= 0) {
				PBODRDownloadStatus downloadStatus = contentManager.GetDownloadStatus(packName);
				if (lastDownloadStatus != downloadStatus) {
					lastDownloadStatus = downloadStatus;
					if (downloadStatus == PBODRDownloadStatus.UNKNOWN)
						return;
					if (downloadStatus == PBODRDownloadStatus.SUCCESSFULL) {
						if (FileUtils.IsFileExist(folderName) || folderName.Length <= 0) {
							PBLogger.log($"[ODRLoadingScreen::Update] {folderName} folder found for tag {packName}");
							if (downloadSuccesscallback != null) {
								downloadSuccesscallback();
							}
							//DestroySelf();
						} else {
							PBLogger.log($"[ODRLoadingScreen::Update] Failed to find {folderName} folder for tag {packName}");
							PBAnalytics.Instance.TrackEventWithProps("ODRPackageCorruptionDetected", new System.Collections.Generic.Dictionary<string, string> {
								{"package",packName}
							});
							NativeDialog.OpenDialog("Error", "We have detected a problem with this app installation. Please delete and download the app again.", "OK", () => {
								OnCancelClicked();
							});
						}
					} else if (downloadStatus == PBODRDownloadStatus.FAILED) {
						string errorMessage = contentManager.GetDownloadError(packName);
						PBLogger.log("Download Failed reason : " + errorMessage);
						NativeDialog.OpenDialog("Download Failed", errorMessage, "OK", () => {
							OnCancelClicked();
						});
					}
				}

				if (downloadStatus == PBODRDownloadStatus.DOWNLOADING) {
					float progress = contentManager.GetDownloadProgress(packName);
					if (progress > 0 && !progressBar.gameObject.activeSelf)
						progressBar.gameObject.SetActive(true);
					progressBar.value = progress;
				}

			}


		}

		public void OnCancelClicked() {
			PBLogger.log("[ODRLoadingScreen::OnCancelClicked] packName : " + packName);
			//PBSceneManager.Instance.PopSceneWithTransition();
			if (closeCallback is not null) {
				closeCallback();
			}

			DestroySelf();
		}

		public void Destroy() {
			DestroySelf();
		}

		void DestroySelf() {
			Destroy(this.gameObject);
			odrLoadingScreen = null;
		}


		IEnumerator PlayDownloadingAnimation() {
			while (true) {
				progressDots.text = "";
				yield return new WaitForSeconds(0.25f);
				progressDots.text = ".";
				yield return new WaitForSeconds(0.25f);
				progressDots.text = "..";
				yield return new WaitForSeconds(0.25f);
				progressDots.text = "...";
				yield return new WaitForSeconds(0.25f);
			}
		}

		internal void Download(string oDRTag, string folderName, Action value) {
			throw new NotImplementedException();
		}
	}
}

