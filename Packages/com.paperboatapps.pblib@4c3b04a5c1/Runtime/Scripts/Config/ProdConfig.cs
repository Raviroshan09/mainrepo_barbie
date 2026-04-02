using System;
/*Prod app config bridge class */

using System.Runtime.InteropServices;
using UnityEngine;

namespace pblib {
	public class ProdConfig : AppConfig {

		private const string className = "com.paperboatapps.PBAppConfig";

        public override bool BoolValueForKeyWithDefault(string key, bool defValue)
		{
			bool returnValue = defValue;
#if UNITY_EDITOR
#elif UNITY_IOS
            returnValue = _boolValueForKeyWithDefault(key, defValue);
#elif UNITY_ANDROID
			try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				returnValue = jc.CallStatic<AndroidJavaObject>("getInstance").Call<bool>("boolValueForKey",key,defValue);
			} catch(Exception e) {}
#endif
			//Debug.Log("RemoteConfig Bool Value " + returnValue + " for Key " + key);
			return returnValue;
		}

		public override int IntValueForKeyWithDefault (string key, int defValue)
		{
			int returnValue = defValue;
#if UNITY_EDITOR
#elif UNITY_IOS
            returnValue = _intValueForKeyWithDefault(key, defValue);
#elif UNITY_ANDROID
            try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				returnValue = jc.CallStatic<AndroidJavaObject>("getInstance").Call<int>("intValueForKey",key,defValue);
			} catch(Exception e) {}
#endif
			//Debug.Log("RemoteConfig Int Value " + returnValue + " for Key " + key);
			return returnValue;
		}

		public override float FloatValueForKeyWithDefault (string key, float defValue)
		{
			float returnValue = defValue;
#if UNITY_EDITOR
#elif UNITY_IOS
            returnValue = _floatValueForKeyWithDefault(key, defValue);
#elif UNITY_ANDROID
            try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				returnValue = jc.CallStatic<AndroidJavaObject>("getInstance").Call<float>("floatValueForKey",key,defValue);
			} catch(Exception e) {}
#endif
			//Debug.Log("RemoteConfig Float Value " + returnValue + " for Key " + key);
			return returnValue;
		}

		public override string StringValueForKeyWithDefault (string key, string defValue)
		{
			string returnValue = defValue;
#if UNITY_EDITOR
#elif UNITY_IOS
            returnValue = _stringValueForKeyWithDefault(key, defValue);
#elif UNITY_ANDROID
            try {
				AndroidJavaClass jc = new AndroidJavaClass(className);
				returnValue = jc.CallStatic<AndroidJavaObject>("getInstance").Call<string>("stringValueForKey",key,defValue);
			} catch(Exception e) {}
#endif
			//Debug.Log("RemoteConfig String Value " + returnValue + " for Key " + key);
			return returnValue;
		}

#if UNITY_IOS
		[DllImport ("__Internal")]
		private static extern bool _boolValueForKeyWithDefault (string key, bool defValue);
		[DllImport ("__Internal")]
		private static extern int _intValueForKeyWithDefault (string key, int defValue);
		[DllImport ("__Internal")]
		private static extern float _floatValueForKeyWithDefault (string key, float defValue);
		[DllImport ("__Internal")]
		private static extern string _stringValueForKeyWithDefault (string key, string defValue);
#endif
	}
}

