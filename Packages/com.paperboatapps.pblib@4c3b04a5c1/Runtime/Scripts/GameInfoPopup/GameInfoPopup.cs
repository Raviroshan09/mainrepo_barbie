using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Localization.Components;

namespace pblib {
	public class GameInfoPopup : MonoBehaviour {

		public struct GameInfoPopupConfig 
		{
			public string gameNameAnalytics;
			public string subGameNameAnalytics;

			public GameInfoPopupConfig(string gameName, string subGameName = "") {
				gameNameAnalytics = gameName;
				subGameNameAnalytics = subGameName;
			}
		}

		public enum PopupType 
		{
			ImageType = 0,
			VideoType
		}
		public delegate void OnPopUpClosedCallback();
		public GameInfoPopupConfig gameInfoPopupConfig;
		public PopupType popupType;
		public GameObject popupNode;
		public Button closeButton;
		public TextMeshProUGUI subscribeText;

		protected string gameName;
		protected OnPopUpClosedCallback onPopupClosedCallback;

		private List<AudioSource> audioList;
        private Dictionary<string, string> localiseStoreVO = new Dictionary<string, string>
		{
			{"Pitch_Try_For_Free", "try_for_free.mp3" },
			{"Pitch_Try_For_Free_Special_Offer", "unlock_with_special_offer.mp3" },
			{"Pitch_WinBack_Offer", "UH-OH_Expired_user_winback.mp3" },
			{"Pitch_UnlockEverything_Tiny_Fee", "unlock_everything_tiny_fee.mp3" },
			{"Pitch_Expired_User", "Pitch_Expired_User.mp3"}
		};

		//Analytics Key
		readonly string GAME_INFO_POPUP_SHOWN = "GameInfoPopUpShown";
		readonly string GAME_INFO_POPUP_CLOSED = "GameInfoPopUpClosed";
		readonly string GAME_INFO_POPUP_CLICKED = "GameInfoPopUpClicked";

		const string imageTypePopupPrefabPath = "Assets/Prefabs/HomeScreen/GameInfoPopup/ImageInfoPopup.prefab";
		const string videoTypePopupPrefabPath = "Assets/Prefabs/HomeScreen/GameInfoPopup/VideoInfoPopup.prefab";
		enum VideoSupportedPopup {
			burger, cake, fries, icecream, pasta, 
			pixiedust, 
			stylecity, 
			supergoals, kiddleague, slamdunk, getsetrace,
			witchdash, jackostyle, monstermash,
			littleangel,
			famjam
		}

		public static void Create(string gameName, GameInfoPopupConfig config, OnPopUpClosedCallback popupClosedCallback) {
#if KIDDOPIA
			if (User.Instance.WasMember || PBLocalizationManager.Instance.GetOverridedCurrentLanguageCODE() == "pt-BR") {
				OpenStorePage(popupClosedCallback);
			} else {
				GameObject gameObject = null;
				GameInfoPopup gameInfoPopup = null;
				string selectedGameName = "";
				if(IsVideoAdSupported(gameName, config, out selectedGameName)){
					gameObject = Instantiate((GameObject)PBAssetBundleManager._Instance.LoadAsset(KConstants.kBaseAppName, KConstants.kBaseBundleName, videoTypePopupPrefabPath));
					gameInfoPopup = gameObject.GetComponent<GameInfoPopup>();
				}else {
					gameObject = Instantiate((GameObject)PBAssetBundleManager._Instance.LoadAsset(KConstants.kBaseAppName, KConstants.kBaseBundleName, imageTypePopupPrefabPath));
					gameInfoPopup = gameObject.GetComponent<GameInfoPopup>();
				}
				
				gameInfoPopup.gameName = selectedGameName.ToLower();
				gameInfoPopup.gameInfoPopupConfig = config;
				gameInfoPopup.onPopupClosedCallback = popupClosedCallback;
			}
#endif
		}
#if KIDDOPIA
		public virtual void Start(){
			TrackEvents(GAME_INFO_POPUP_SHOWN);
			PBLocalizationManager.Instance.LocalizeString(subscribeText.gameObject, "HomeScreen", PBPurchaseManager.Instance.UpgradeButtonText);
		}

		public void OnCloseButtonPressed() {
			PBAudioManager.Instance.PlayUIClickSFX();
			if (onPopupClosedCallback != null)
				onPopupClosedCallback();

			TrackEvents(GAME_INFO_POPUP_CLOSED);
			Destroy(gameObject);
			PBAudioManager.Instance.SetBackgroundVolume(1);
		}

		public void OnSubscriptionButtonPressed() {
			if (onPopupClosedCallback != null)
				onPopupClosedCallback();
			
			TrackEvents(GAME_INFO_POPUP_CLICKED);
			PBAudioManager.Instance.SetBackgroundVolume(1);
			PBStore.ShowStore();
		}

		void TrackEvents(string eventName) {
			Dictionary<string, string> props = new Dictionary<string, string>();
			props.Add(PBAnalytics.GAME_PROP_KEY, gameInfoPopupConfig.gameNameAnalytics);

			if(!string.IsNullOrEmpty(gameInfoPopupConfig.subGameNameAnalytics)) {
				props.Add(PBAnalytics.SUB_GAME_PROP_KEY, gameInfoPopupConfig.subGameNameAnalytics);
			}
			props.Add("PopupType" , popupType.ToString());
			PBAnalytics.Instance.TrackEventWithProps(eventName, props);
		}

		public static bool IsVideoAdSupported (string gameName, GameInfoPopupConfig config, out string selectedGameName) {
			selectedGameName = gameName.ToLower();
			if(!PBAppConfig.Instance.IsVideoInfoPopupEnabled())
				return false;
			if(selectedGameName == "jrchef" || selectedGameName == "arcadia") { 
				// check subgame Name
				selectedGameName = string.IsNullOrEmpty(config.subGameNameAnalytics) ? selectedGameName : config.subGameNameAnalytics.ToLower();
			}
			if(Enum.IsDefined(typeof(VideoSupportedPopup), selectedGameName)){
				return true;
			}else{
				selectedGameName = gameName.ToLower();
				return false;
			}
		}

		public static void OpenStorePage(OnPopUpClosedCallback popupClosedCallback) {
			PBStore.ShowStoreWithVO();
			if (popupClosedCallback is not null)
				popupClosedCallback();
		}
#endif

		protected void PlayVO() {
			PBAudioManager.Instance.SetBackgroundVolume(0.1f);
			string basePath = "Assets/KiddopiaResources/HomeScreen/" + PBLocalizationManager.Instance.GetCurrentLanguageCODE() + "/vo/";
			audioList = new List<AudioSource>();
			string curLang = PBLocalizationManager.Instance.GetCurrentLanguageCODE();
			string[] englishVOs = new string[] { "arcadia", "candytown", "funnycammy", "jrchef", "ktown", "lingoland", "mathwhiz", "mypetbuddy", "pixiedust", "littlecoders", "stylecity", "zacnzoey", "musictime", "mycaptainkid", "communityhelpers", "kiddopiatv", "littleangel" };
			string[] germanVOs = new string[] { "arcadia", "funnycammy", "jrchef", "ktown", "mypetbuddy", "pixiedust", "littlecoders", "stylecity", "musictime", "mycaptainkid", "communityhelpers" };
			string[] frenchVOs = new string[] { "arcadia", "funnycammy", "jrchef", "mypetbuddy", "pixiedust", "littlecoders", "stylecity", "musictime", "mycaptainkid", "communityhelpers" };
			string[] othersVO = new string[] { "arcadia", "funnycammy", "jrchef", "littlecoders", "stylecity", "musictime", "mycaptainkid", "communityhelpers" };

			string[] gameInfoVOs;
			if (curLang == "en") {
				gameInfoVOs = englishVOs;
			} else if (curLang == "de") {
				gameInfoVOs = germanVOs;
			} else if (curLang == "fr") {
				gameInfoVOs = frenchVOs;
			} else {//Japanese, Chinese, Espanol
				gameInfoVOs = othersVO;
			}

			bool adultHelpVO = true;
			string gameForVO = gameInfoPopupConfig.gameNameAnalytics.ToLower();
			foreach (string gname in gameInfoVOs) {
				if (gameForVO == gname) {
					adultHelpVO = false;
					break;
				}
			}
			if (adultHelpVO) {
				GetAudioSource(basePath + localiseStoreVO[PBPurchaseManager.Instance.StorePageVO]);
			} else {
				Debug.Log("Play GameInfo VO");
				if (curLang == "de" && gameForVO == "ktown") {
					GetAudioSource(basePath + "ktown_info1.mp3");
					GetAudioSource(basePath + "ktown_info2.mp3");
				} else {
					GetAudioSource(basePath + gameForVO + "_info.mp3");
				}
			}

			double nextEventTime = AudioSettings.dspTime;
			foreach (var audioSource in audioList) {
				audioSource.PlayScheduled(nextEventTime);
				nextEventTime += audioSource.clip.length;
			}
			StartCoroutine(ResumeBGMusic(nextEventTime - AudioSettings.dspTime));
		}

		protected virtual IEnumerator ResumeBGMusic(double seconds) {
			yield return new WaitForSeconds((float)seconds);
			PBAudioManager.Instance.SetBackgroundVolume(1.0f);
		}

		void GetAudioSource(string clipPath) {
			AudioClip clip = (AudioClip)PBAssetBundleManager._Instance.LoadAsset(KConstants.kBaseAppName, KConstants.kBaseBundleName, clipPath);
			if (clip == null) {
				return;
			}
			AudioSource audioSource = gameObject.AddComponent<AudioSource>();
			audioSource.clip = clip;
			audioSource.playOnAwake = false;
			audioSource.loop = false;

			audioList.Add(audioSource);
		}

        protected virtual void OnDestroy() {
			if(audioList is not null) {
				foreach (var audioSource in audioList) {
					audioSource.Stop();
				}
				audioList.Clear();
			}
		}
	}
}