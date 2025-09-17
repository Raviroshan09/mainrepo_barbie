using System.Collections;
using System.Collections.Generic;
using pblib;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public static class BFDPlayerPrefManager
    {

        public const string pref_ClickOnTop = "BFDPref_ClickOnTop";
        public const string pref_ClickOnColorPellet = "BFDPref_ClickOnColorPellet";
        public const string pref_ClickOnPattern = "BFDPref_ClickOnPattern";
        public const string pref_ClickOnChangeBGInStudio = "BFDPref_ClickOnChangeBGInStudio";
        public const string pref_DontForgotToSave_Studio = "BFDPref_DontForgotToSave_Studio";
        public const string pref_ClickOnRandomOutfit = "BFDPref_ClickOnRandomOutfit";
        public const string pref_LaunchCount = "BFDPref_LaunchCount";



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


        //Check tutorial
        public static bool Get_IsTutorialShown(string key)
        {
            if (PBPlayerPrefs.GetInt(BFDConstants.prefPrefix + key, 0) == 1)
            {
                return true;
            }
            return false;
        }
        public static void Set_IsTutorialShown_True(string key)
        {
            PBPlayerPrefs.SetInt(BFDConstants.prefPrefix + key, 1);
        }


        public static void IncrementLaunchCount()
        {
            int count = GetInt(pref_LaunchCount, 0);
            count++;
            SetInt(pref_LaunchCount, count);
        }

        public static int GetLaunchCount()
        {
            return GetInt(pref_LaunchCount, 0);
        }



    }
}
