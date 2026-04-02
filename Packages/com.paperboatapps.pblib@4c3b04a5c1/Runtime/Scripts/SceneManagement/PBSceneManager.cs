using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using pblib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace pblib {
	public class PBSceneManager : MonoBehaviour {

		public static PBSceneManager _manager;

		[Header("Game Info")]
		public GameInfoWrapper gameInfoWrapper;

		bool isBusy = false;

		[SerializeField]
		Stack<SceneInfoWrapper> sceneStack;

		public static PBSceneManager Instance {
			get {
				return _manager;
			}
		}

		private void Awake() {
			if (_manager is null) {
				_manager = this;
				sceneStack = new Stack<SceneInfoWrapper>();
			} else {
				Debug.LogAssertionFormat("SceneManager already exist.");
			}
		}

		public bool ContainScene(string scene) {
			foreach (SceneInfoWrapper sceneInfo in sceneStack) {
				if (sceneInfo.SceneName.Equals(scene))
					return true;
			}
			return false;
		}

		/// <summary>
		/// Pushes new scene to the stack
		/// </summary>
		/// <param name="newScene"></param>
		/// <returns>name of the scene</returns>
		public string Push(SceneInfoWrapper sceneInfo) {
			sceneStack.Push(sceneInfo);
			return sceneInfo.SceneName;
		}


		/// <summary>
		/// Removes top scene and pushes new scene to the stack
		/// </summary>
		/// <param name="newScene"></param>
		/// <returns>name of the scene</returns>
		public string Replace(SceneInfoWrapper sceneInfo) {
			_ = sceneStack.Pop();
			return Push(sceneInfo);
		}


		/// <summary>
		/// Removes top scene
		/// </summary>
		/// <returns>top scene</returns>
		public string Pop() {
			_ = sceneStack.Pop();
			if (sceneStack.Count > 0)
				return sceneStack.Peek().SceneName;
			else
				return "";
		}

		public void PushSceneWithTransition(SceneInfoWrapper sceneInfo) {
			if (isBusy)
				return;
			isBusy = true;
			Push(sceneInfo);
			TransitionHandler.Instance.FadeInBegin(() => {
				StartCoroutine(UpdateOrientation());
			});
		}

		public void ReplaceSceneWithTransition(SceneInfoWrapper sceneInfo) {
			if (isBusy)
				return;
			isBusy = true;
			Replace(sceneInfo);
			TransitionHandler.Instance.FadeInBegin(() => {
				StartCoroutine(UpdateOrientation());
			});
		}

		public void PopSceneWithTransition() {
			if (isBusy)
				return;
			isBusy = true;
			Pop();
			TransitionHandler.Instance.FadeInBegin(() => {
				StartCoroutine(UpdateOrientation());
			});
		}

		IEnumerator UpdateOrientation() {
			SceneInfoWrapper sceneInfoWrapper = sceneStack.Peek();
			if (sceneInfoWrapper.IsPortrait) {
				if (Screen.orientation != ScreenOrientation.Portrait) {
					PBLogger.log("[PBSceneManager::UpdateOrientation] change orientation to Portrait");
					Screen.autorotateToPortrait = true;
					Screen.autorotateToPortraitUpsideDown = true;
					Screen.autorotateToLandscapeLeft = false;
					Screen.autorotateToLandscapeRight = false;

#if UNITY_ANDROID
					Screen.orientation = ScreenOrientation.Portrait;
#endif
					yield return new WaitForSeconds(0.5f);
				}
			} else {
				if (Screen.orientation != ScreenOrientation.LandscapeLeft && Screen.orientation != ScreenOrientation.LandscapeRight) {
					PBLogger.log("[PBSceneManager::UpdateOrientation] change orientation to Landscape");
					Screen.autorotateToPortrait = false;
					Screen.autorotateToPortraitUpsideDown = false;
					Screen.autorotateToLandscapeLeft = true;
					Screen.autorotateToLandscapeRight = true;
#if UNITY_ANDROID
					int deviceLandscapeOrientation = PBPlayerPrefs.GetInt("KiddopiaLandscapeOrientation", 1);
					if(deviceLandscapeOrientation == 1)
						Screen.orientation = ScreenOrientation.LandscapeLeft;
					else
						Screen.orientation = ScreenOrientation.LandscapeRight;
#endif
					yield return new WaitForSeconds(0.5f);
				}
			}
			Debug.Log($"[PBSceneManager::UpdateOrientation] before {sceneInfoWrapper.SceneName}");
			yield return LoadSceneAsync(sceneInfoWrapper.SceneName);
			Resources.UnloadUnusedAssets();
			Debug.Log($"[PBSceneManager::UpdateOrientation] after {sceneInfoWrapper.SceneName}");
			TransitionHandler.Instance.FadeOutBegin();
			isBusy = false;
		}

		/// <summary>
		/// Pushes new scene to the stack and loads the same via SceneManager
		/// </summary>
		/// <param name="newScene"></param>
		public void PushScene(SceneInfoWrapper sceneInfo) {
			if (isBusy)
				return;
			isBusy = true;
			LoadScene(Push(sceneInfo));
		}

		/// <summary>
		/// Replaces the current scene in the stack and loads the same via SceneManager
		/// </summary>
		/// <param name="newScene"></param>
		public void ReplaceScene(SceneInfoWrapper sceneInfo) {
			if (isBusy)
				return;
			isBusy = true;
			LoadScene(Replace(sceneInfo));
		}

		/// <summary>
		/// Pops current scene from the stack and loads previous scene
		/// </summary>
		public void PopScene() {
			if (isBusy)
				return;
			isBusy = true;
			LoadScene(Pop());
		}

		/// <summary>
		/// Loads given scene asynchronously via UnityEngine.SceneManagement.SceneManager
		/// </summary>
		/// <param name="newScene"> Name of the scene to load</param>
		/// <returns>AsyncOpration object</returns>
		AsyncOperation LoadSceneAsync(string newScene) {
			PBLogger.log("[PBSceneManager::LoadSceneAsync] loading scene : " + newScene);
			DOTween.KillAll();
			return SceneManager.LoadSceneAsync(newScene);
		}
		void LoadScene(string newScene) {
			PBLogger.log("[PBSceneManager::LoadScene] loading scene : " + newScene);
			DOTween.KillAll();
			SceneManager.LoadScene(newScene);
			isBusy = false;
		}


		public void Dump() {
			Debug.Log($"[PBSceneManager::Dump] started");
			foreach (SceneInfoWrapper sceneInfo in sceneStack) {
				Debug.Log($"[PBSceneManager::Dump] {sceneInfo.SceneName}");
			}
			Debug.Log($"[PBSceneManager::Dump] done");
		}
	}
}

