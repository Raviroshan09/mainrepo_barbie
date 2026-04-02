using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace pblib {
	public delegate void OnTransitionComplete ();

	public struct TransitionDataHandler {
		public string prevScene;
		public string nextScene;
		public ScreenOrientation nextSceneOrientation;
	}

	public class TransitionHandler : MonoBehaviour {
		#region Singleton
		static TransitionHandler transitionHandler = null;
		public static TransitionHandler Instance {
			get {
				return transitionHandler;
			}
		}

		void Awake () {
			if(transitionHandler == null) {
				DontDestroyOnLoad(this);
				transitionHandler = this;
			}
			else {
				Destroy(this.gameObject);
			}
		}
		#endregion

		[SerializeField]
		Canvas transitionCanvas;
		public TransitionDataHandler _TransitionHandlerData;
		public Animator transitionAnimation;
		public bool isTransitingScene = false;

		OnTransitionComplete fadeInCompleteCallback;
		OnTransitionComplete fadeoutCompleteCallback;

		bool isTimerOn = false;
		float timer = 0.0f;

		public void FadeInBegin (OnTransitionComplete callback = null) {
#if UNITY_ANDROID
			if(DeviceBackButtonHandler.Instance) DeviceBackButtonHandler.Instance.Reset();
#endif
			fadeInCompleteCallback = callback;
			transitionAnimation.Play("FadeIn",0,0);
		}

		public void OnFadeInCompletion () {
			if(fadeInCompleteCallback != null)
				fadeInCompleteCallback();
		}

		public void FadeOutBegin (OnTransitionComplete callback = null) {
			Debug.Log("Fading out..");
			fadeoutCompleteCallback = callback;
			transitionAnimation.Play("FadeOut",0,0);
		}

		public void OnFadeOutCompletion () {
			Debug.Log("Fading out complete");
			if(fadeoutCompleteCallback != null)
				fadeoutCompleteCallback();
		}
	}
}
