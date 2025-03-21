using System.Collections;
using System.Collections.Generic;
using pblib;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public static class PlayerPrefManager
    {
        //Int
        public static void SetInt(string key, int value)
        {
            PBPlayerPrefs.SetInt(Constants.prefPrefix + key, value);
        }

        public static int GetInt(string key, int defaultValue = 0)
        {
            return PBPlayerPrefs.GetInt(Constants.prefPrefix + key, defaultValue);
        }


        //String
        public static void SetString(string key, string value)
        {
            PBPlayerPrefs.SetString(Constants.prefPrefix + key, value);
        }

        public static string GetString(string key, string defaultValue = "")
        {
            return PBPlayerPrefs.GetString(Constants.prefPrefix + key, defaultValue);
        }


        //Float
        public static void SetFloat(string key, float value)
        {
            PBPlayerPrefs.SetFloat(Constants.prefPrefix + key, value);
        }

        public static float GetFloat(string key, float defaultValue = 0f)
        {
            return PBPlayerPrefs.GetFloat(Constants.prefPrefix + key, defaultValue);
        }
    }
}
