using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace pblib {
	[RequireComponent(typeof(Canvas))]
	public class SafeAreaPanel : UIBehaviour {
		private static List<SafeAreaPanel> helpers = new List<SafeAreaPanel>();

		public static UnityEvent OnResolutionOrOrientationChanged = new UnityEvent();

		private static bool screenChangeVarsInitialized = false;
		private static ScreenOrientation lastOrientation = ScreenOrientation.LandscapeLeft;
		private static Vector2 lastResolution = Vector2.zero;
		private static Rect lastSafeArea = Rect.zero;

		private Canvas canvas;
		private RectTransform rectTransform;
		public List<RectTransform> safeAreaTransform;

		/// <summary>
		/// Declaring field to set safe area as per requirements
		/// </summary>
         [SerializeField] bool doApplySafeAreaLeft = true;
		 [SerializeField] bool doApplySafeAreaRight = true;
		 [SerializeField] bool doApplySafeAreaUp = false;
		 [SerializeField] bool doApplySafeAreaDown = false;

		private void Start() {
			if (!helpers.Contains(this))
				helpers.Add(this);

			canvas = GetComponent<Canvas>();
			rectTransform = GetComponent<RectTransform>();

			//safeAreaTransform = transform.Find("SafeAreaRect") as RectTransform;

			if (!screenChangeVarsInitialized) {
				lastOrientation = Screen.orientation;
				lastResolution.x = Screen.width;
				lastResolution.y = Screen.height;
				lastSafeArea = Screen.safeArea;

				screenChangeVarsInitialized = true;
			}

			ApplySafeArea();
		}

		void Update() {
			if (helpers[0] != this)
				return;

			if (Application.isMobilePlatform && Screen.orientation != lastOrientation)
				OrientationChanged();

			if (Screen.safeArea != lastSafeArea)
				SafeAreaChanged();

			if (Screen.width != lastResolution.x || Screen.height != lastResolution.y)
				ResolutionChanged();
		}

		public void ApplySafeArea() {
			if (safeAreaTransform == null)
				return;

			var safeArea = Screen.safeArea;
			var anchorMin = safeArea.position;
			var anchorMax = safeArea.position + safeArea.size;

			anchorMin.x = doApplySafeAreaLeft ? (anchorMin.x/canvas.pixelRect.width) : 0;
			anchorMax.x = doApplySafeAreaRight ? (anchorMax.x/canvas.pixelRect.width) : 1;
			anchorMin.y = doApplySafeAreaDown ? (anchorMin.y/canvas.pixelRect.height) : 0;
			anchorMax.y = doApplySafeAreaUp ? (anchorMax.y/=canvas.pixelRect.height) : 1;	

			for (int i = 0; i < safeAreaTransform.Count; i++) {
				safeAreaTransform[i].anchorMin = anchorMin;
				safeAreaTransform[i].anchorMax = anchorMax;
			}
		}

		void OnDestroy() {
			if (helpers != null && helpers.Contains(this))
				helpers.Remove(this);
		}

		private static void OrientationChanged() {
			//Debug.Log("[SafeAreaRect] Orientation changed from " + lastOrientation + " to " + Screen.orientation + " at " + Time.time);

			lastOrientation = Screen.orientation;
			lastResolution.x = Screen.width;
			lastResolution.y = Screen.height;

			OnResolutionOrOrientationChanged.Invoke();
			Canvas.ForceUpdateCanvases();
		}

		private static void ResolutionChanged() {
			//Debug.Log("[SafeAreaRect] Resolution changed from " + lastResolution + " to (" + Screen.width + ", " + Screen.height + ") at " + Time.time);

			lastResolution.x = Screen.width;
			lastResolution.y = Screen.height;

			OnResolutionOrOrientationChanged.Invoke();
			Canvas.ForceUpdateCanvases();
		}

		private static void SafeAreaChanged() {
			//Debug.Log("[SafeAreaRect] Safe Area changed from " + lastSafeArea + " to " + Screen.safeArea.size + " at " + Time.time);

			lastSafeArea = Screen.safeArea;

			for (int i = 0; i < helpers.Count; i++) {
				helpers[i].ApplySafeArea();
			}

			Canvas.ForceUpdateCanvases();
		}
	}

}