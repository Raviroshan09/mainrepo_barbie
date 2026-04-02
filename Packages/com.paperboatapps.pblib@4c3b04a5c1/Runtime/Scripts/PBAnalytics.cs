using System.Text;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using Defective.JSON;

namespace pblib {
	public class PBAnalytics : MonoBehaviour {

		/// <summary>
		/// Refers to when a user clicks on games visible on the KiddopiaHomeScreen like JrChef,ABCAnimals,StyleCity
		/// </summary>
		public const string GAME_SELECTED_EVENT = "GameSelected";
		/// <summary>
		/// Refers to when a user exits a game to go back to the KiddopiaHomeScreen
		/// </summary>
		public const string GAME_EXITED_EVENT = "GameExited";
		/// <summary>
		/// Refers to when users click on sub-games within games like Ice Cream, Cake inside JrChef
		/// </summary>
		public const string SUB_GAME_SELECTED_EVENT = "SubGameSelected";
		/// <summary>
		/// Refers to when a user exits the sub-game to go back to Game Home Screen like quitting Cake to go back to JrChef Home Screen
		/// </summary>
		public const string SUB_GAME_EXITED_EVENT = "SubGameExited";

		/// <summary>
		/// GAME_PROP_KEY is the key to be passed for parameter in an analytics event. Will be used for GAME_SELECTED_EVENT and GAME_EXITED_EVENT
		/// </summary>
		public const string GAME_PROP_KEY = "Game";
		/// <summary>
		/// SUB_GAME_PROP_KEY is the key to be passed for parameter in an analytics event. Will be used for SUB_GAME_SELECTED_EVENT and SUB_GAME_EXITED_EVENT
		/// </summary>
		public const string SUB_GAME_PROP_KEY = "SubGame";

		/// <summary>
		/// Attribute key for PushNotification.
		/// </summary>
		public const string PUSH_NOTIFICATION_ATTRIBUTE = "PushNotificationEnabled";

		/// <summary>
		/// Attribute key for Trial reminder.
		/// </summary>
		public const string TRIAL_REMINDER_NOTIFICATION_ATTRIBUTE = "TrialNotificationEnabled";

		/// <summary>
		/// NOT_ENOUGH_COINS_POPUP_SHOWN_EVENT is the event to be tracked when the NotEnoughCoinsPopUp is shown
		/// </summary>
		public const string NOT_ENOUGH_COINS_POPUP_SHOWN_EVENT = "NotEnoughCoinsPopUpShown";
		/// <summary>
		/// NOT_ENOUGH_COINS_POPUP_CLICKED_EVENT is the event to be tracked when the NotEnoughCoinsPopUp is clicked
		/// </summary>
		public const string NOT_ENOUGH_COINS_POPUP_CLICKED_EVENT = "NotEnoughCoinsPopUpClicked";
		/// <summary>
		/// NOT_ENOUGH_COINS_POPUP_CLOSED_EVENT is the event to be tracked when the NotEnoughCoinsPopUp is closed
		/// </summary>
		public const string NOT_ENOUGH_COINS_POPUP_CLOSED_EVENT = "NotEnoughCoinsPopUpClosed";

		private static PBAnalytics _sharedInstance;

		//The string dll should match the name of your plugin
#if UNITY_IOS
		const string dll = "__Internal";
#else
		private const string className = "com.paperboatapps.KiddopiaAnalytics";
#endif

		private void Awake() {
			if (_sharedInstance == null) {
				_sharedInstance = this;
#if UNITY_EDITOR
				Debug.Log("Launch Count:" + PBPlayerPrefs.GetInt("AppLaunchCount", 0));
				PBPlayerPrefs.SetInt("AppLaunchCount", PBPlayerPrefs.GetInt("AppLaunchCount", 0) + 1);
#endif
			}
		}

		public static PBAnalytics Instance {
			get {
				return _sharedInstance;
			}

		}

		//This method can be customised according to our needs
		public void TrackButtonClick(string btnName, string screen, string section = "") {
			//Debug.Log("Track Button Clicked Called");
			Dictionary<string, string> dict = new Dictionary<string, string>();
			dict.Add("btnName", btnName);
			dict.Add("screen", screen);
			if (section != string.Empty)
				dict.Add("section", section);

			TrackEventWithProps("ButtonClicked", dict);
		}

		string ConvertDictionaryToJSONString(Dictionary<string, string> dict) {
			if (dict == null)
				return "{}";
			JSONObject j = new JSONObject(data => {
				foreach (var prop in dict) {
					string key = prop.Key;
					string value = prop.Value;
					data.AddField(key, value);
				}
			});
			return j.ToString();
		}

		AndroidJavaObject CreateJavaMapFromDictainary(Dictionary<string, string> parameters) {
			AndroidJavaObject javaMap = new AndroidJavaObject("java.util.HashMap");
			IntPtr putMethod = AndroidJNIHelper.GetMethodID(
				javaMap.GetRawClass(), "put",
				"(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;");

			object[] args = new object[2];
			foreach (KeyValuePair<string, string> kvp in parameters) {

				using (AndroidJavaObject k = new AndroidJavaObject(
					"java.lang.String", kvp.Key)) {
					using (AndroidJavaObject v = new AndroidJavaObject(
						"java.lang.String", kvp.Value)) {
						args[0] = k;
						args[1] = v;
						AndroidJNI.CallObjectMethod(javaMap.GetRawObject(),
							putMethod, AndroidJNIHelper.CreateJNIArgArray(args));
					}
				}
			}

			return javaMap;
		}

		public void TrackEventWithProps(string eventname, Dictionary<string, string> properties = null) {
			//Debug.Log("Event Name : " + eventname);
#if UNITY_EDITOR
#elif UNITY_IOS
            _trackEventWithProps(eventname, ConvertDictionaryToJSONString(properties));
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				if(properties != null)
					jc.CallStatic<AndroidJavaObject>("getInstance").Call("trackEvent",eventname,CreateJavaMapFromDictainary(properties));
				else
					jc.CallStatic<AndroidJavaObject>("getInstance").Call("trackEvent",eventname);
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
		}

		public void TrackContentSelection(string contentName, string contentType) {
#if UNITY_IOS && !UNITY_EDITOR
            _trackContentSelection(contentName, contentType);
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("trackContentSelection",contentName,contentType);
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
		}

		public void TrackScreen(string screenName) {
#if UNITY_IOS && !UNITY_EDITOR
            _trackScreen(screenName);
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("trackScreen",screenName);
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
		}

		public ulong GetLaunchCount() {
			ulong returnVal = 0;
#if UNITY_EDITOR
			returnVal = (ulong)PBPlayerPrefs.GetInt("AppLaunchCount", 0);
#elif UNITY_IOS
			returnVal = _getLaunchCount();
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				returnVal = (ulong) jc.CallStatic<AndroidJavaObject>("getInstance").Call<int>("getLaunchCount");
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
			return returnVal;
		}

		public ulong GetNumSecondsSinceInstall() {
			ulong returnVal = 0;
#if UNITY_IOS && !UNITY_EDITOR
            returnVal = _getNumSecondsSinceInstall();
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				returnVal = (ulong) jc.CallStatic<AndroidJavaObject>("getInstance").Call<long>("getNumberOfSecondsSinceInstall");
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
			return returnVal;
		}

		public void SetUserProperty(string property, string value) {
#if UNITY_IOS && !UNITY_EDITOR
            _setUserProperty(property, value);
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("setUserProperty",property,value);
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
		}

		public void SetUserId(string userId) {
#if UNITY_IOS && !UNITY_EDITOR
            _setUserId(userId);
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("setUserId",userId);
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
		}

		public void SetUserName(string userName) {
#if UNITY_IOS && !UNITY_EDITOR
			if (!string.IsNullOrEmpty(userName))
            	_setUserName(userName);
#elif UNITY_ANDROID
			if (!string.IsNullOrEmpty(userName))
				SetUserProperty("name",userName);
#endif
		}

		public void SetUserEmail(string email) {
#if UNITY_IOS && !UNITY_EDITOR
            if (!string.IsNullOrEmpty(email))
            	_setUserEmail(email);
#elif UNITY_ANDROID
			if (!string.IsNullOrEmpty(email))
				SetUserProperty("email",email);
#endif
		}

		public void SetPhoneNumber(string phoneNumber) {
#if UNITY_IOS && !UNITY_EDITOR
            if (!string.IsNullOrEmpty(phoneNumber))
            	_setPhoneNumber(phoneNumber);
#elif UNITY_ANDROID
			if (!string.IsNullOrEmpty(phoneNumber))
				SetUserProperty("phoneNumber",phoneNumber);
#endif
		}

		public bool IsSandbox() {
#if UNITY_EDITOR
			return true;
#elif UNITY_IOS
			return _isSandbox();
#else
			return false;
#endif
		}

		public void AddDefaultEventParameter(string name, string value) {
#if UNITY_EDITOR
#elif UNITY_IOS
			_addDefaultEventParameter(name, value);
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				jc.CallStatic<AndroidJavaObject>("getInstance").Call("addDefaultEventParameter",name,value);
			} catch(Exception e) {
				PBLogger.log($"error : {e.ToString()}");
			}
#endif
		}

		public string StoreCountry() {
			string storeCountry = "";
#if !UNITY_EDITOR && UNITY_IOS
			storeCountry = _storeCountry();
#endif
			PBLogger.log($"StoreCountry : {storeCountry}");
			return storeCountry;
		}

		public bool IsStoreCountryChina() {
			string storeCountry = StoreCountry();
			return storeCountry.Equals("CHN") || storeCountry.Equals("CNY");
		}

		public bool IsStoreCountryIndia() {
			string storeCountry = StoreCountry();
			return storeCountry.Equals("IND");
		}

		public void SetTrialReminderAttribute(string attributeKey, bool status) {
			PBPurchaseManager.Instance.SetRCAttributes(new Dictionary<string, string>
			{
				{attributeKey, status.ToString()}
			});
		}

		public void SetPushNotificationsAttribute(string attributeKey, bool status) {
			PBPurchaseManager.Instance.SetRCAttributes(new Dictionary<string, string>
			{
				{attributeKey, status.ToString()}
			});
		}

		public void SetNoFreeStuffUserProperty(bool value) {
			SetUserProperty("NoFreeStuff", value.ToString());
			PBPurchaseManager.Instance.SetRCAttributes(new Dictionary<string, string>
			{
				{"NoFreeStuff", value.ToString()}
			});
		}

#if UNITY_IOS
		[DllImport(dll)]
		private static extern void _addDefaultEventParameter(string name, string value);
		[DllImport(dll)]
		private static extern void _trackEventWithProps(string eventname, string properties);
		[DllImport(dll)]
		private static extern void _trackCriticalEventWithProps(string eventname, string properties);
		[DllImport(dll)]
		private static extern void _trackContentSelection(string contentName, string contentType);
		[DllImport(dll)]
		private static extern void _trackScreen(string screenName);
		[DllImport(dll)]
		private static extern ulong _getLaunchCount();
		[DllImport(dll)]
		private static extern ulong _getNumSecondsSinceInstall();
		[DllImport(dll)]
		private static extern void _setUserProperty(string property, string value);
		[DllImport(dll)]
		private static extern void _setUserId(string userId);
		[DllImport(dll)]
		private static extern void _setUserName(string userName);
		[DllImport(dll)]
		private static extern void _setUserEmail(string email);
		[DllImport(dll)]
		private static extern void _setPhoneNumber(string phoneNumber);
		[DllImport(dll)]
		private static extern bool _isSandbox();
		[DllImport(dll)]
		private static extern string _storeCountry();
#endif
	}
}

