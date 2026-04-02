using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using pblib;
using System.Collections.Generic;
using ContentDelivery;

namespace kiddopia {
	public class LauncherScene : MonoBehaviour {

		[Header("Game Info")]
		public GameInfoWrapper gameInfoWrapper;

		[Header("ODRLoading")]
		public ODRLoadingScreen loadingScreen;

		IEnumerator Start() {
			PBLogger.log("[LauncherScene::LaunchGame]");
			yield return Resources.UnloadUnusedAssets();
#if KIDDOPIA
			// Launch external game
			if (!gameInfoWrapper.GameLaunched) {
				PBLogger.log("[LauncherScene::LaunchGame] startScene : " + gameInfoWrapper.GameName);
				gameInfoWrapper.GameLaunched = true;
#if UNITY_IOS
				LaunchExternalGame(gameInfoWrapper.GameType.ToString(), gameInfoWrapper.GameName, gameInfoWrapper.IsPortrait, gameInfoWrapper.IsApplet, false);
#else
				if (gameInfoWrapper.IsDownloadable) {
					PBLogger.log("[LauncherScene::LaunchGame] CheckIfResourcesAvailable : " + gameInfoWrapper.ODRTag);
					PBODRManager.Instance.CheckIfResourcesAvailable(gameInfoWrapper.ODRTag, gameInfoWrapper.FolderName, (string tag, bool isAvailable) => {
						if (isAvailable) {
							PBLogger.log("[LauncherScene::LaunchGame] : " + gameInfoWrapper.GameName);
							LaunchExternalGame(gameInfoWrapper.GameType.ToString(), gameInfoWrapper.GameName, gameInfoWrapper.IsPortrait, gameInfoWrapper.IsApplet, false);
						} else {
							PBLogger.log("[LauncherScene::LaunchGame] Start download : " + gameInfoWrapper.ODRTag);
							loadingScreen.Download(gameInfoWrapper.ODRTag, gameInfoWrapper.FolderName, downloadResult: () => {
								LaunchExternalGame(gameInfoWrapper.GameType.ToString(), gameInfoWrapper.GameName, gameInfoWrapper.IsPortrait, gameInfoWrapper.IsApplet, false);
								loadingScreen.gameObject.SetActive(false);
							}, onCloseClicked: () => {
								PBSceneManager.Instance.PopSceneWithTransition();
							});
						}
					});
				} else {
					PBLogger.log("[LauncherScene::LaunchGame] : " + gameInfoWrapper.GameName);
					LaunchExternalGame(gameInfoWrapper.GameType.ToString(), gameInfoWrapper.GameName, gameInfoWrapper.IsPortrait, gameInfoWrapper.IsApplet, false);
				}
#endif
			} else {
				PBLogger.log("[LauncherScene::LaunchGame] resumeGame : " + gameInfoWrapper.GameName);
				yield return EnsureLandscapeOrientation();
				ResumeExternalGame();
			}
#endif
		}

		IEnumerator EnsureLandscapeOrientation() {
			Screen.autorotateToPortrait = false;
			Screen.autorotateToPortraitUpsideDown = false;
			Screen.autorotateToLandscapeLeft = true;
			Screen.autorotateToLandscapeRight = true;

			if (Screen.orientation == ScreenOrientation.Portrait || Screen.orientation == ScreenOrientation.PortraitUpsideDown) {
				PBLogger.log("[LauncherScene::EnsureLandscapeOrientation] waiting for landscape orientation");
				yield return new WaitForSeconds(0.5f);
			}
		}

		public void ExitExternalGame(string data) {
			StartCoroutine(_ExitExternalGame(data));
		}

		IEnumerator _ExitExternalGame(string data) {
			PBLogger.log($"[LauncherScene::ExitExternalGame] data : {data}");

			yield return EnsureLandscapeOrientation();

			if (string.IsNullOrEmpty(data)) {
				// TransitionScreen FadeIn
				PBSceneManager.Instance.PopSceneWithTransition();
			} else {
				//Arcadia is playable in unsubscribed (and/or) subscribed state.
				if (data.Equals("arcadia")) {
					PBSceneManager.Instance.gameInfoWrapper.Set(AllGameType.unity, "Arcadia", false, "", false, false, "");
					PBAnalytics.Instance.TrackEventWithProps(PBAnalytics.GAME_SELECTED_EVENT, new Dictionary<string, string> { { PBAnalytics.GAME_PROP_KEY, "Arcadia" } });
					PBSceneManager.Instance.ReplaceScene(new SceneInfoWrapper("Arcadia"));
				} else if (data.Equals("khouse")) {
					StartCoroutine(LaunchGame());
// #if UNITY_IOS
// #else
// 					PBODRManager.Instance.CheckIfResourcesAvailable(gameInfo.DownloadTag(), "", (tag, isAvailable) => {
// 						if (gameInfo.DownloadTag() == tag) {
// 							if (isAvailable) {
// 								StartCoroutine(LaunchGame(gameInfo));
// 							} else {
// 								ODRLoadingScreen.Instance.Download(gameInfo.DownloadTag(), "",
// 									downloadResult: () => {
// 										StartCoroutine(LaunchGame(gameInfo));
// 									},
// 									onCloseClicked: () => {
// 										// Reset state to allow icon touches
// 									});
// 							}
// 						}
// 					});
// #endif
				}
				/*if (User.Instance.IsMember) {
					if(data.Equals("arcadia")) {
						PBSceneManager.Instance.gameInfoWrapper.Set(AllGameType.unity, "Arcadia", false, "", false, false, "");
						PBSceneManager.Instance.ReplaceScene(new SceneInfoWrapper("LauncherScene"));
					}
				} else {
					KiddopiaHomeScreenController.GoToGame = data;
					Debug.Log($"[LauncherScene::ExitExternalGame] GoToGame : {KiddopiaHomeScreenController.GoToGame}");
					PBSceneManager.Instance.PopSceneWithTransition();
				}*/
			}
		}

		IEnumerator LaunchGame() {
			yield return ContentManager.Instance.LoadBundlesForContent("buildyourhome");

			PBAnalytics.Instance.TrackScreen(gameObject.name);
			PBAnalytics.Instance.TrackContentSelection(gameObject.name, "InAppGame");

			PBSceneManager.Instance.ReplaceSceneWithTransition(new SceneInfoWrapper("BuildYourHome", false));
			PBAnalytics.Instance.TrackEventWithProps(PBAnalytics.GAME_SELECTED_EVENT, new Dictionary<string, string> { { PBAnalytics.GAME_PROP_KEY, "BuildYourHome" } });
		}
		public void ShowStore(string playVO) {
			PBLogger.log("[LauncherScene::ShowStore] playVO : " + playVO);
#if KIDDOPIA
			PBPurchaseManager.Instance.PlayPurchaseWallVO = (playVO == "true");
			StartCoroutine(_ShowStore());
#endif
		}

		IEnumerator _ShowStore() {
			yield return EnsureLandscapeOrientation();
#if KIDDOPIA
			PBSceneManager.Instance.PushSceneWithTransition(new SceneInfoWrapper(KConstants.kPitchSceneLandscape));
#endif
			// PBSceneManager.Instance.Dump();
		}

#if KIDDOPIA
		public void LaunchExternalGame(string gameType, string gameName, bool isPortrait = false, bool isApplet = false, bool isDownloadable = false) {
			//GameManager.Instance.PlayClickSound();
			//GameManager.Instance.StopBackgroundMusic();
#if UNITY_EDITOR
#elif UNITY_IOS
			_launchExternalGame(gameType, gameName, isPortrait, isApplet,isDownloadable);
#elif UNITY_ANDROID
			// TODO: Update support for launching external game
			AndroidJavaClass jc = new AndroidJavaClass("com.paperboatapps.UnityActivity");
			AndroidJavaObject instance = jc.GetStatic<AndroidJavaObject>("instance");
			instance.Call("launchExternalGame",gameType,gameName,isPortrait,isApplet,isDownloadable);
#endif
		}

		public void ResumeExternalGame() {
#if UNITY_EDITOR
#elif UNITY_IPHONE
			_resumeCocos2dx();
#elif UNITY_ANDROID
			AndroidJavaClass jc = new AndroidJavaClass("com.paperboatapps.UnityActivity");
			AndroidJavaObject instance = jc.GetStatic<AndroidJavaObject>("instance");
			instance.Call("resumeCocos2dx");
#endif
		}
#endif

#if KIDDOPIA
#if UNITY_IPHONE
		[DllImport("__Internal")]
		private static extern void _launchExternalGame(string gameType, string gameName, bool isPortrait = false, bool isApplet = false, bool isDownloadable = false);

		[DllImport("__Internal")]
		private static extern void _resumeCocos2dx();
#endif
#endif
	}
}

