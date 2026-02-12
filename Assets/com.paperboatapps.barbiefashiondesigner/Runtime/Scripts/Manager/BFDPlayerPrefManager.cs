using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using pblib;
using UnityEngine;

#if UNITY_EDITOR
[assembly: InternalsVisibleTo("BFD.Tests.Editor")]
#endif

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
        public const string pref_IsDefaultImageDeleted = "BFDPref_IsDefaultImageDeleted";



        public const string pref_lastThemeIndex = "BFDPref_lastThemeIndex";


        private static BFDJsonPersistence _persistence;

        private static void EnsureInitialized()
        {
            if (_persistence != null) return;

            _persistence = new BFDJsonPersistence();

            if (!_persistence.IsMigrated())
            {
                MigrateFromPlayerPrefs();
            }
        }

        private static void MigrateFromPlayerPrefs()
        {
            try
            {
                // Migrate all known static keys
                string[] staticKeys = new string[]
                {
                    pref_ClickOnTop,
                    pref_ClickOnColorPellet,
                    pref_ClickOnPattern,
                    pref_ClickOnChangeBGInStudio,
                    pref_DontForgotToSave_Studio,
                    pref_ClickOnRandomOutfit,
                    pref_LaunchCount,
                    pref_lastThemeIndex
                };

                foreach (string key in staticKeys)
                {
                    string fullKey = BFDConstants.prefPrefix + key;
                    if (PlayerPrefs.HasKey(fullKey))
                    {
                        int value = PlayerPrefs.GetInt(fullKey, 0);
                        _persistence.SetInt(fullKey, value);
                    }
                }

                // Migrate SingleClickPref enum keys
                int totalEnums = Enum.GetNames(typeof(BFDConstants.SingleClickPref)).Length;
                for (int i = 0; i < totalEnums; i++)
                {
                    BFDConstants.SingleClickPref item = (BFDConstants.SingleClickPref)i;
                    string fullKey = BFDConstants.prefPrefix + item.ToString();
                    if (PlayerPrefs.HasKey(fullKey))
                    {
                        int value = PlayerPrefs.GetInt(fullKey, 0);
                        _persistence.SetInt(fullKey, value);
                    }
                }

                // Note: BFDPref_IsDefaultImageDeleted{imageName} keys cannot be enumerated
                // from PlayerPrefs (no key iteration API). These dynamic keys will be set
                // going forward via the JSON backend. Existing image deletion flags may be
                // lost, which is acceptable — default images will reappear and can be
                // re-deleted by the user.

                _persistence.SetMigrated();
                Debug.Log("[BFDPlayerPrefManager] Migration from PlayerPrefs to JSON complete.");
            }
            catch (Exception e)
            {
                Debug.LogError($"[BFDPlayerPrefManager] Migration failed: {e.Message}. Continuing with empty JSON store.");
                _persistence.SetMigrated(); // Prevent re-attempts
            }
        }


        //Int
        public static void SetInt(string key, int value)
        {
            EnsureInitialized();
            Debug.Log("SET--->" + BFDConstants.prefPrefix + key);

            _persistence.SetInt(BFDConstants.prefPrefix + key, value);
        }

        public static int GetInt(string key, int defaultValue = 0)
        {
            EnsureInitialized();
            Debug.Log("GET--->" + BFDConstants.prefPrefix + key);
            return _persistence.GetInt(BFDConstants.prefPrefix + key, defaultValue);
        }


        //String
        public static void SetString(string key, string value)
        {
            EnsureInitialized();
            _persistence.SetString(BFDConstants.prefPrefix + key, value);
        }

        public static string GetString(string key, string defaultValue = "")
        {
            EnsureInitialized();
            return _persistence.GetString(BFDConstants.prefPrefix + key, defaultValue);
        }


        //Float
        public static void SetFloat(string key, float value)
        {
            EnsureInitialized();
            _persistence.SetFloat(BFDConstants.prefPrefix + key, value);
        }

        public static float GetFloat(string key, float defaultValue = 0f)
        {
            EnsureInitialized();
            return _persistence.GetFloat(BFDConstants.prefPrefix + key, defaultValue);
        }


        //Check tutorial
        public static bool Get_IsTutorialShown(string key)
        {
            EnsureInitialized();
            return _persistence.GetInt(BFDConstants.prefPrefix + key, 0) == 1;
        }
        public static void Set_IsTutorialShown_True(string key)
        {
            EnsureInitialized();
            _persistence.SetInt(BFDConstants.prefPrefix + key, 1);
            _persistence.Save(); // Checkpoint: tutorial flags should survive crashes
        }


        //Launch count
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


        //Default Image Delete Logic
        public static bool IsDefaultImageDeleted(string imageName)
        {
            return GetInt(pref_IsDefaultImageDeleted + imageName) == 1;//1 means deleted
        }

        public static void SetDefaultImageAsDeleted(string imageName)
        {
            SetInt(pref_IsDefaultImageDeleted + imageName, 1);
            FlushToDisk(); // Checkpoint: image deletion should survive crashes
        }


        //Delete all BFD game data
        public static void DeleteAll()
        {
            EnsureInitialized();
            _persistence.DeleteAll();
            // Re-set migrated flag so next app launch doesn't re-migrate
            // old PlayerPrefs data back into the cleared JSON store
            _persistence.SetMigrated();
        }


        /// <summary>
        /// Basically whenever new theme is set in the game, then we have to show some theme icon on category items
        /// Those will be single click , once user click on it then it will be disappear
        /// enums are actually the PlayerPref keys
        /// </summary>
        public static void ActivateThemeItemClickPrefs()//Simply telling user to click on items and get rid of those theme icons
        {
            int totalEnums = System.Enum.GetNames(typeof(BFDConstants.SingleClickPref)).Length;

            for (int i = 0; i < totalEnums; i++)
            {
                BFDConstants.SingleClickPref item = (BFDConstants.SingleClickPref)i;
                SetInt(item.ToString(), 1);//1 means not clicked yet
            }
        }

        /// <summary>
        /// Flushes any pending in-memory changes to disk.
        /// Called by lifecycle hooks (OnApplicationPause, OnApplicationQuit)
        /// to ensure data is persisted at logical boundaries.
        /// </summary>
        public static void FlushToDisk()
        {
            EnsureInitialized();
            _persistence.Save();
        }

        /// <summary>
        /// Resets the static persistence reference. Used by unit tests to ensure
        /// a fresh BFDJsonPersistence instance is created between test runs.
        /// </summary>
        internal static void ResetForTesting()
        {
            _persistence = null;
        }

    }
}
