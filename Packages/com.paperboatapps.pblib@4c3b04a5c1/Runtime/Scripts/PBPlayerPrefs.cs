using System;
using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace pblib {
	public class PBPlayerPrefs {
#if UNITY_ANDROID
		static string className = "com.paperboatapps.PBSharedPreferences";
#endif
		public static int GetInt(string key, int defaultValue = 0) {

#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				return jc.CallStatic<AndroidJavaObject>("getInstance").Call<int>("getIntForKey", key, defaultValue);
			} catch(Exception e) {}

#endif
			return PlayerPrefs.GetInt(key, defaultValue);
		}

		public static bool HasKey(string key) {
			return PlayerPrefs.HasKey(key);
		}

		public static bool GetBool (string key, bool defaultValue = false) {
#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				return jc.CallStatic<AndroidJavaObject>("getInstance").Call<bool>("getBoolForKey", key, defaultValue);
			} catch(Exception e) {}
#endif
			return PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) > 0;
		}

		public static string GetString(string key, string defaultValue = "") {
#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				return jc.CallStatic<AndroidJavaObject>("getInstance").Call<string>("getStringForKey", key, defaultValue);
			} catch(Exception e) {}
#endif
			return PlayerPrefs.GetString(key, defaultValue);
		}

		public static float GetFloat(string key, float defaultValue = 0.0f) {

#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				if(jc != null) return jc.CallStatic<AndroidJavaObject>("getInstance").Call<float>("getFloatForKey", key, defaultValue);
			} catch(Exception e) {}
#endif
			return PlayerPrefs.GetFloat(key, defaultValue);
		}

		public static void SetInt(string key, int value) {
#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				if(jc != null) jc.CallStatic<AndroidJavaObject>("getInstance").Call("setIntForKey", key, value);
			} catch(Exception e) {}
#endif
			PlayerPrefs.SetInt(key, value);
			PlayerPrefs.Save();
		}

		public static void SetBool(string key, bool value) {
#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				if(jc != null) jc.CallStatic<AndroidJavaObject>("getInstance").Call("setBoolForKey", key, value);
			} catch(Exception e) {}
#endif
			PlayerPrefs.SetInt(key, value ? 1 : 0);
			PlayerPrefs.Save();
		}

		public static void SetString(string key, string value) {
#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				if(jc != null) jc.CallStatic<AndroidJavaObject>("getInstance").Call("setStringForKey", key, value);
			} catch(Exception e) {}
#endif
			PlayerPrefs.SetString(key, value);
			PlayerPrefs.Save();
		}

		public static void SetFloat(string key, float value) {
#if UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				if(jc != null) jc.CallStatic<AndroidJavaObject>("getInstance").Call("setFloatForKey", key, value);
			} catch(Exception e) {}
#endif
			PlayerPrefs.SetFloat(key, value);
			PlayerPrefs.Save();
		}

		public static int GetCoins() {
			return GetInt("tot_kiddopia_coins", 0);
		}

		public static void SetCoins(int coinsToAdd) {
			SetInt("tot_kiddopia_coins", GetCoins() + coinsToAdd);
		}
	}
}

