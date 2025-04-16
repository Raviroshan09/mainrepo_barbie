using System.Collections;
using System.Collections.Generic;
using pblib;
using UnityEngine;

namespace BarbieFashionDesinger
{
    public static class BFDPlayerPrefManager
    {
        //Int
        public static void SetInt(string key, int value)
        {
            PBPlayerPrefs.SetInt(BFDConstants.prefPrefix + key, value);
        }

        public static int GetInt(string key, int defaultValue = 0)
        {
            return PBPlayerPrefs.GetInt(BFDConstants.prefPrefix + key, defaultValue);
        }


        //String
        public static void SetString(string key, string value)
        {
            PBPlayerPrefs.SetString(BFDConstants.prefPrefix + key, value);
        }

        public static string GetString(string key, string defaultValue = "")
        {
            return PBPlayerPrefs.GetString(BFDConstants.prefPrefix + key, defaultValue);
        }


        //Float
        public static void SetFloat(string key, float value)
        {
            PBPlayerPrefs.SetFloat(BFDConstants.prefPrefix + key, value);
        }

        public static float GetFloat(string key, float defaultValue = 0f)
        {
            return PBPlayerPrefs.GetFloat(BFDConstants.prefPrefix + key, defaultValue);
        }
    }
}
