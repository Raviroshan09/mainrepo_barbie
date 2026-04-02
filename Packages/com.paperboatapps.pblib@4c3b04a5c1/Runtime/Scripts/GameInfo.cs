using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using Spine.Unity;
using UnityEngine.Localization.Settings;
using System.Collections;
using pblib;
using ContentDelivery;

namespace pblib {
	public class GameInfo : MonoBehaviour {
		/// <summary>
		/// Determines GameType of the game. It can only be either cocos2dx or unity
		/// Default is cocos2dx
		/// </summary>
		public AllGameType gameType = AllGameType.cocos2dx;

		/// <summary>
		/// Determines GameType of the game. It can only be either cocos2dx or unity
		/// Default is cocos2dx
		/// </summary>
		public string gameName = "";

		/// <summary>
		/// Tag of the game to use to determine downloadable
		/// Default is same as gameName
		/// </summary>
		public string contentTag = "";

		/// <summary>
		/// Determines whether game is locked or not
		/// Default is false
		/// </summary>
		public bool isLocked = false;

		/// <summary>
		/// Whether this game is an applet
		/// </summary>
		public bool isApplet = false;

		/// <summary>
		/// Whether this game is downloadable
		/// </summary>
		public bool isDownloadable = false;

		/// <summary>
		/// Whether this game is downloadable
		/// </summary>
		public string folderName = "";
		/// <summary>
		/// Whether this game is downloadable
		/// </summary>
		protected bool isFestive = false;

		public GameObject festiveStickerParent;

		/// <summary>
		/// Whether to show popup when the game is locked.
		/// </summary>
		public bool show_popup_on_lock = false;

		/// <summary>
		/// Orientation supported by the game
		/// </summary>
		public ScreenOrientation orientation = ScreenOrientation.LandscapeLeft;

		/// <summary>
		/// ID to handle current version for new sticker.
		/// </summary>
		public string NewStickerID = "";

		/// <summary>
		/// ID to handle current version for new sticker.
		/// </summary>
		public List<string> language_not_supported = new List<string>();

		public string[] supportedTheme;

		[Header("Ads Configuration")]
		public bool canEnableAdsForFreeContent = false;
		public GameObject adsIcon;

		protected string adErrorTitle, adErrorMessage, okText;

		protected static bool isClicked;

		protected GameObject lockObj;
		protected GameObject freeStickerObj;
		protected GameObject newTagObj;
		protected GameObject festiveSticker;

		public delegate void LaunchGameCallback();

		public virtual void Awake() {
			gameName = gameName.Length <= 0 ? name : gameName;
			var _lock = transform.Find("lock");
			if (_lock is not null)
				lockObj = _lock.gameObject;

			var _freeSticker = transform.Find("free_sticker");
			if (_freeSticker is not null) {
				freeStickerObj = _freeSticker.gameObject;
			}

			var _newSticker = transform.Find("new_sticker");
			if (_newSticker is not null) {
				newTagObj = _newSticker.gameObject;
			}

			if (festiveStickerParent != null) {
				string festiveStickerPath = "Assets/Prefabs/theme_prefabs/" + ThemeManager.CurrentFestiveTheme + "/festive_sticker.prefab";
				festiveSticker = Instantiate((GameObject)PBAssetBundleManager._Instance.LoadAsset(KConstants.kBaseAppName, KConstants.kBaseBundleName, festiveStickerPath), festiveStickerParent.transform);
				festiveSticker.SetActive(false);
			}

			UpdateAllStickerLayout();

			LocalizationSettings.StringDatabase.GetLocalizedStringAsync("AdErrorTitle").Completed += result => adErrorTitle = result.Result;
			LocalizationSettings.StringDatabase.GetLocalizedStringAsync("AdErrorMessage").Completed += result => adErrorMessage = result.Result;
			LocalizationSettings.StringDatabase.GetLocalizedStringAsync("OK").Completed += result => okText = result.Result;
		}

		// Start is called before the first frame update
		void Start() {
			PBLogger.log($"[GameInfo::Start] {gameName}");
			isClicked = false;

			//Disable or enable Little angel as per region
			if (gameName == "LittleAngel" && !PBAppConfig.Instance.IsLittleAngelEnabled()) {
				gameObject.SetActive(false);
				return;
			}

            // Disable CKSeries for Android
#if UNITY_ANDROID
			if (name.Equals("CKSeries") || name.Equals("Christmas")) {
				gameObject.SetActive(false);
				return;
			}

			if (name.Equals("MyPetBuddy") && !DeviceInfo.IsARKitSupported()) {
				gameObject.SetActive(false);
				return;
			}


#elif UNITY_IOS
			if((name.Equals("MyPetBuddy")) && !DeviceInfo.IsARKitSupported()) {
				gameObject.SetActive(false);
				return;
			}

			if(gameType == AllGameType.cocos2dx) {
				isDownloadable = false;
			}
#endif
            if (supportedTheme != null && ThemeManager.GetCurrentTheme() != ThemeManager.kDefaultTheme)
            {
                if (supportedTheme.Contains(ThemeManager.GetCurrentTheme()))
                    isFestive = true;
            }

            SetUI();
			EnableTouch();

			///show new sticker on the new content
			CheckAndShowNewTag();

			// Disable games based on language
			foreach (string langCode in language_not_supported) {
				if (PBLocalizationManager.Instance.GetCurrentLanguageCODE() == langCode) {
					gameObject.SetActive(false);
					return;
				}
			}

#if UNITY_EDITOR
			isDownloadable = false;
			isLocked = false;
#endif
		}

		public void EnableTouch() {
			/// Add Click Event
			GetComponent<Button>().onClick.AddListener(OnClick);
		}

		public virtual void UpdateAllStickerLayout() {
			// Free Sticker
			if (freeStickerObj) {
				RectTransform rectTransform = freeStickerObj.GetComponent<RectTransform>();
				rectTransform.localScale = DeviceInfo.IsPhone ? new Vector3(1.5f, 1.5f, 1.5f) : Vector3.one;
				rectTransform.anchoredPosition = DeviceInfo.IsPhone ? new Vector2(90, -120) : new Vector2(60, -40);
			}
			// New Sticker
			if (newTagObj) {
				RectTransform parentTransform = newTagObj.GetComponent<RectTransform>();
				newTagObj.transform.Find("new_sticker").localScale = DeviceInfo.IsPhone ? new Vector3(1.5f, 1.5f, 1.5f) : Vector3.one;
				parentTransform.anchoredPosition = DeviceInfo.IsPhone ? new Vector2(90, -120) : new Vector2(60, -75);
				}

				// Lock
				if(lockObj) {
					RectTransform rectTransform = lockObj.GetComponent<RectTransform>();
					rectTransform.localScale = Vector3.one * (DeviceInfo.IsPhone ? 1.5f : 1f);
					rectTransform.anchoredPosition = DeviceInfo.IsPhone ? new Vector2(-90, 80) : new Vector2(-60, 50);
				}

				// Ads
				if (adsIcon != null) {
					RectTransform adsTransform = adsIcon.GetComponent<RectTransform>();
					adsTransform.localScale = Vector3.one * (DeviceInfo.IsPhone ? 1.5f : 1f);
					adsTransform.anchoredPosition = DeviceInfo.IsPhone ? new Vector2(-90, 80) : new Vector2(-60, 50);
				}

				if(festiveStickerParent != null) {
					RectTransform festiveStickerRect = festiveStickerParent.GetComponent<RectTransform>();
					festiveStickerRect.localScale = Vector3.one * (DeviceInfo.IsPhone ? 1.8f : 1f);
					festiveStickerRect.anchoredPosition = DeviceInfo.IsPhone ? new Vector2(-32, -135f) : new Vector2(-35, -70f);
				}
		}

		public void SetUI() {
			if (PBAppConfig.Instance.lockAllGames() && !User.Instance.IsMember) { //show lock on all items.
				if (lockObj is not null)
					lockObj.SetActive(true);
				if (freeStickerObj is not null)
					freeStickerObj.SetActive(false);
				if (adsIcon != null)
					adsIcon.SetActive(false);

				show_popup_on_lock = !(gameName == "alex" || gameName == "BuildYourHome");

			} else {

				if (lockObj is not null)
					lockObj.SetActive(!User.Instance.IsMember && isLocked);///show lock on locked items.

				if (freeStickerObj is not null) { ///show free sticker for free items
					CheckAndShowFreeSticker();
				}

				CheckAndShowFestiveSticker();///show theme festive sticker.
				CheckAndShowAdsIcon();///show ads on free items if condition fulfilled.
			}
		}

		protected virtual void CheckAndShowFreeSticker () {
			bool freeStrickerState = !User.Instance.IsMember && !isLocked && PBAppConfig.Instance.CanShowFreeSticker() && gameName != "AllStars" && gameName != "WinterWonderland";
			freeStickerObj.SetActive(freeStrickerState);
			if(freeStrickerState) {
				AnimateFreeSticker();
			}
		}

		protected void AnimateFreeSticker() {
			RectTransform transform = freeStickerObj.GetComponent<RectTransform>();
			float fromScale = transform.localScale.x;
			float toScale = fromScale * 1.15f;
			Sequence sequence = DOTween.Sequence();
			sequence.Append(transform.DOScale(new Vector3(toScale, toScale), 0.5f).SetEase(Ease.InSine));
			sequence.Append(transform.DOScale(new Vector3(fromScale, fromScale), 0.5f).SetEase(Ease.InSine));
			sequence.Play().SetLoops(-1);
		}

		protected virtual void CheckAndShowAdsIcon() {
#if KIDDOPIA
			// Enable Ads for free content for Users who have not purchased ever
			if (!User.Instance.IsMember && !User.Instance.WasMember) {
				Debug.Log($"[GameInfo::CheckAndShowAdsIcon] IsMember : {User.Instance.IsMember} WasMember : {User.Instance.WasMember}");
				// Check if this content is selected for Ads and is free
				if (canEnableAdsForFreeContent && !isLocked) {
					if (PBAppConfig.Instance.IsAdsEnabled()) {
						// Enable Ads
						freeStickerObj.SetActive(false);
						EnableAndAnimateAdIcon();
					}
				}
			}
#endif
		}

		protected void EnableAndAnimateAdIcon(bool animateAdIcon = true) {
			if (adsIcon != null) {
				adsIcon.SetActive(true);

				RectTransform adsTransform = adsIcon.GetComponent<RectTransform>();

				if(animateAdIcon) {
					float fromScale = adsTransform.localScale.x;
					float toScale = fromScale * 1.15f;
					Sequence sequence = DOTween.Sequence();
					sequence.Append(adsTransform.DOScale(new Vector3(toScale, toScale), 0.5f).SetEase(Ease.InSine));
					sequence.Append(adsTransform.DOScale(new Vector3(fromScale, fromScale), 0.5f).SetEase(Ease.InSine));
					sequence.Play().SetLoops(-1);
				}
			}
		}

		public void CheckAndShowNewTag() {
			Debug.Log("New Sticker ID for " + gameName + "is " + NewStickerID);

			if(name == "LittleAngel") {
				if (NewTagSystem.CanShowNewTagForKey("LittleAngel_V1")) {
					NewStickerID = "LittleAngel_V1";
				}
			}

			if (!string.IsNullOrEmpty(NewStickerID) && User.Instance.IsMember) {
				if (NewTagSystem.CanShowNewTagForKey(NewStickerID)) {
					if (newTagObj is not null)
						newTagObj.SetActive(true);
				} else {
					if (newTagObj is not null)
						newTagObj.SetActive(false);
				}
			} else {
				if (newTagObj is not null)
					newTagObj.SetActive(false);
			}
		}

		public void CheckAndShowFestiveSticker() {
			//PBLogger.log($"[GameInfo::CheckAndShowFestiveSticker] {gameName}");
#if KIDDOPIA
			if (supportedTheme != null) {
				if (ThemeManager.GetCurrentTheme() != ThemeManager.kDefaultTheme) {
					if (supportedTheme.Contains(ThemeManager.GetCurrentTheme()))
						isFestive = true;
				}
			}
			if (!User.Instance.IsMember || !isFestive || ThemeManager.GetCurrentTheme() == ThemeManager.kDefaultTheme) {
				if (festiveSticker != null) {
					festiveSticker.SetActive(false);
				}
				return;
			}


			if (festiveSticker != null) {
				festiveSticker.SetActive(true);
			}
#endif
		}

		public virtual void OnClick() {
			if (isClicked) {
				return;
			}
			isClicked = true;
			Debug.Log(name + " Clicked");
			PBAudioManager.Instance.PlayButtonClickSFX();
			GameInfoPopup.GameInfoPopupConfig config = new GameInfoPopup.GameInfoPopupConfig();
			config.gameNameAnalytics = gameName;
			OnClickOperation(() => {
				DownloadAndLaunchGame();
			}, config);
		}

		protected void OnClickOperation(LaunchGameCallback launchGameCallback, GameInfoPopup.GameInfoPopupConfig config) {
			if (lockObj is not null && lockObj.activeSelf) {
				if (show_popup_on_lock && PBLocalizationManager.Instance.GetOverridedCurrentLanguageCODE() != "pt-BR") {
					GameInfoPopup.Create(gameName, config, () => { isClicked = false; });
				} else {
					PBStore.ShowStoreWithVO();
				}
			} else {
				if (canEnableAdsForFreeContent && // This content is enabled to show ads
					adsIcon != null &&      // Ad Icon is set
					adsIcon.activeSelf) {   // Ad Icon is active
					ShowAdAndLaunchGame();
				} else {
					launchGameCallback();
				}
			}
		}

		protected void DownloadAndLaunchGame() {
			ContentManager.Instance.IsContentAvailable(contentTag, (isAvailable) => {
				if (isAvailable) {
					StartCoroutine(LaunchGame());
				} else {
					ODRLoadingScreen.Instance.Download(contentTag, folderName,
						downloadResult: () => {
							StartCoroutine(LaunchGame());
						},
						onCloseClicked: () => {
							// Reset state to allow icon touches
							isClicked = false;
						});
				}
			});
		}

		virtual protected IEnumerator LaunchGame() {
			if (gameType == AllGameType.unity)
				yield return ContentManager.Instance.LoadBundlesForContent(contentTag);
			PBAudioManager.Instance.StopBGMusic();
			PBSceneManager.Instance.gameInfoWrapper.Set(gameType, gameName, orientation == ScreenOrientation.Portrait, contentTag, isApplet);

			Debug.Log("GameName : " + gameObject.name);
			PBAnalytics.Instance.TrackScreen(gameObject.name);
			PBAnalytics.Instance.TrackContentSelection(gameObject.name, "InAppGame");

			if (gameType == AllGameType.unity) {
				if (gameName != "arcadia" && gameName != "JrChef") {
					Debug.Log("New Tag Incremented PlayCount for Game : " + gameName);
					NewTagSystem.IncrementPlayCount(NewStickerID);
				}
				PBSceneManager.Instance.PushSceneWithTransition(new SceneInfoWrapper(gameName, orientation == ScreenOrientation.Portrait));
				PBAnalytics.Instance.TrackEventWithProps(PBAnalytics.GAME_SELECTED_EVENT, new Dictionary<string, string> { { PBAnalytics.GAME_PROP_KEY, gameObject.name } });
			} else
				PBSceneManager.Instance.PushSceneWithTransition(new SceneInfoWrapper("LauncherScene"));
		}

		protected void ShowAdAndLaunchGame() {
			if (MobileAdsPlugins.IsRewardedAdReady()) {// Rewarded ad is ready
				PBAudioManager.Instance.PauseBGMusic();
				// Show Ads
				LaunchAd();

			} else { // Ads not ready show error message
				Debug.Log($"adErrorTitle : {adErrorTitle}");
				Debug.Log($"adErrorMessage : {adErrorMessage}");
				Debug.Log($"okText : {okText}");
				pingak9.NativeDialog.OpenDialog(adErrorTitle, adErrorMessage, okText);
				isClicked = false;
			}
		}

		protected virtual void LaunchAd() {
			MobileAdsPlugins.ShowRewardAd(DownloadAndLaunchGame, () => {
				// Success
			}, () => {
				// Error
				isClicked = false;
				PBAudioManager.Instance.ResumeBGMusic();
			},gameObject.name, "");
		}
	}
}
