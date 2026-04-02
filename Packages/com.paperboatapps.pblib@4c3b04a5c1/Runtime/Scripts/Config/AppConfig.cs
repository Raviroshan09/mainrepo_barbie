/* Dummy App config manager */
using UnityEngine;

namespace pblib
{
    public class AppConfig
	{
		public AppConfig()
		{
			//SetStringForKeyWithDefault(KConstants.kStoreLayout, KConstants.kSinglePlan);
		}

		public virtual string StringValueForKeyWithDefault(string key, string defaultValue)
		{
			return PlayerPrefs.GetString(key, defaultValue);
		}

		public virtual int IntValueForKeyWithDefault(string key, int defaultValue)
		{
			return PlayerPrefs.GetInt(key, defaultValue);
		}

		public virtual bool BoolValueForKeyWithDefault(string key, bool defaultValue)
		{
			int defValue = defaultValue == true ? 1 : 0;

			int result = PlayerPrefs.GetInt(key, defValue);
			return result == 1 ? true : false;
		}

		public virtual float FloatValueForKeyWithDefault(string key, float defaultValue)
		{
			return PlayerPrefs.GetFloat(key, defaultValue);
		}


		#region Set Player Prefs
		public void SetStringForKeyWithDefault(string key, string value)
		{
			PlayerPrefs.SetString(key, value);
			PlayerPrefs.Save();
		}

		public void SetIntForKeyWithDefault(string key, int value)
		{
			PlayerPrefs.SetInt(key, value);
			PlayerPrefs.Save();
		}

		public void SetBoolForKeyWithDefault(string key, bool value)
		{
			PlayerPrefs.SetInt(key, value == true ? 1 : 0);
			PlayerPrefs.Save();
		}

		public void SetFloatForKeyWithDefaut(string key, float value)
		{
			PlayerPrefs.SetFloat(key, value);
			PlayerPrefs.Save();
		}
		#endregion
	}
}

