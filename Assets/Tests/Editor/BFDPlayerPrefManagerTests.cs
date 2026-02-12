using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace BarbieFashionDesigner.Tests
{
    [TestFixture]
    public class BFDPlayerPrefManagerTests
    {
        [SetUp]
        public void SetUp()
        {
            // Reset the static persistence instance so each test gets a fresh start
            BFDPlayerPrefManager.ResetForTesting();

            // Clean up any leftover JSON file from previous test runs
            string jsonPath = Path.Combine(Application.persistentDataPath, "bfd_save.json");
            if (File.Exists(jsonPath))
                File.Delete(jsonPath);

            // Clear PlayerPrefs to ensure clean migration state
            PlayerPrefs.DeleteAll();
        }

        [TearDown]
        public void TearDown()
        {
            BFDPlayerPrefManager.ResetForTesting();

            string jsonPath = Path.Combine(Application.persistentDataPath, "bfd_save.json");
            if (File.Exists(jsonPath))
                File.Delete(jsonPath);

            PlayerPrefs.DeleteAll();
        }

        #region Int Tests

        [Test]
        public void SetInt_GetInt_RoundTrips()
        {
            BFDPlayerPrefManager.SetInt("testKey", 42);
            Assert.AreEqual(42, BFDPlayerPrefManager.GetInt("testKey"));
        }

        [Test]
        public void GetInt_DefaultValue_WhenKeyMissing()
        {
            Assert.AreEqual(99, BFDPlayerPrefManager.GetInt("missingKey", 99));
        }

        #endregion

        #region String Tests

        [Test]
        public void SetString_GetString_RoundTrips()
        {
            BFDPlayerPrefManager.SetString("testKey", "hello");
            Assert.AreEqual("hello", BFDPlayerPrefManager.GetString("testKey"));
        }

        [Test]
        public void GetString_DefaultValue_WhenKeyMissing()
        {
            Assert.AreEqual("default", BFDPlayerPrefManager.GetString("missingKey", "default"));
        }

        #endregion

        #region Float Tests

        [Test]
        public void SetFloat_GetFloat_RoundTrips()
        {
            BFDPlayerPrefManager.SetFloat("testKey", 3.14f);
            Assert.AreEqual(3.14f, BFDPlayerPrefManager.GetFloat("testKey"), 0.001f);
        }

        [Test]
        public void GetFloat_DefaultValue_WhenKeyMissing()
        {
            Assert.AreEqual(1.5f, BFDPlayerPrefManager.GetFloat("missingKey", 1.5f), 0.001f);
        }

        #endregion

        #region Tutorial Tests

        [Test]
        public void Get_IsTutorialShown_ReturnsFalse_WhenNotSet()
        {
            Assert.IsFalse(BFDPlayerPrefManager.Get_IsTutorialShown("someTutorial"));
        }

        [Test]
        public void Set_IsTutorialShown_True_ThenGet_ReturnsTrue()
        {
            BFDPlayerPrefManager.Set_IsTutorialShown_True("someTutorial");
            Assert.IsTrue(BFDPlayerPrefManager.Get_IsTutorialShown("someTutorial"));
        }

        #endregion

        #region Launch Count Tests

        [Test]
        public void IncrementLaunchCount_IncrementsFromZero()
        {
            BFDPlayerPrefManager.IncrementLaunchCount();
            Assert.AreEqual(1, BFDPlayerPrefManager.GetLaunchCount());
        }

        [Test]
        public void IncrementLaunchCount_MultipleTimes()
        {
            BFDPlayerPrefManager.IncrementLaunchCount();
            BFDPlayerPrefManager.IncrementLaunchCount();
            BFDPlayerPrefManager.IncrementLaunchCount();
            Assert.AreEqual(3, BFDPlayerPrefManager.GetLaunchCount());
        }

        #endregion

        #region Default Image Deletion Tests

        [Test]
        public void IsDefaultImageDeleted_ReturnsFalse_WhenNotSet()
        {
            Assert.IsFalse(BFDPlayerPrefManager.IsDefaultImageDeleted("img1"));
        }

        [Test]
        public void SetDefaultImageAsDeleted_ThenCheck_ReturnsTrue()
        {
            BFDPlayerPrefManager.SetDefaultImageAsDeleted("img1");
            Assert.IsTrue(BFDPlayerPrefManager.IsDefaultImageDeleted("img1"));
        }

        #endregion

        #region JSON Backend Tests

        [Test]
        public void SetInt_WritesToJsonFile()
        {
            BFDPlayerPrefManager.SetInt("myKey", 1);
            BFDPlayerPrefManager.FlushToDisk();
            // Data should be in JSON file, not PlayerPrefs
            string jsonPath = Path.Combine(Application.persistentDataPath, "bfd_save.json");
            Assert.IsTrue(File.Exists(jsonPath), "bfd_save.json should exist after FlushToDisk");
        }

        [Test]
        public void Data_SurvivesResetAndReload()
        {
            BFDPlayerPrefManager.SetInt("persistKey", 77);
            BFDPlayerPrefManager.SetString("persistStr", "world");
            BFDPlayerPrefManager.FlushToDisk();

            // Reset the static instance to simulate app restart
            BFDPlayerPrefManager.ResetForTesting();

            // Re-access should reload from JSON file
            Assert.AreEqual(77, BFDPlayerPrefManager.GetInt("persistKey"));
            Assert.AreEqual("world", BFDPlayerPrefManager.GetString("persistStr"));
        }

        #endregion

        #region DeleteAll Tests

        [Test]
        public void DeleteAll_ClearsAllData()
        {
            BFDPlayerPrefManager.SetInt("intKey", 1);
            BFDPlayerPrefManager.SetString("strKey", "val");
            BFDPlayerPrefManager.SetFloat("floatKey", 1.0f);

            BFDPlayerPrefManager.DeleteAll();

            Assert.AreEqual(0, BFDPlayerPrefManager.GetInt("intKey", 0));
            Assert.AreEqual("", BFDPlayerPrefManager.GetString("strKey", ""));
            Assert.AreEqual(0f, BFDPlayerPrefManager.GetFloat("floatKey", 0f), 0.001f);
        }

        [Test]
        public void DeleteAll_DoesNotReMigrateOnRestart()
        {
            // Pre-populate PlayerPrefs with data (simulating pre-migration build)
            string fullKey = BFDConstants.prefPrefix + BFDPlayerPrefManager.pref_LaunchCount;
            PlayerPrefs.SetInt(fullKey, 10);
            PlayerPrefs.Save();

            // First access triggers migration — launch count = 10
            Assert.AreEqual(10, BFDPlayerPrefManager.GetLaunchCount());

            // User erases game data
            BFDPlayerPrefManager.DeleteAll();
            Assert.AreEqual(0, BFDPlayerPrefManager.GetLaunchCount());

            // Simulate app restart — reset static instance, reload from JSON
            BFDPlayerPrefManager.ResetForTesting();

            // Should NOT re-migrate from PlayerPrefs (which still has 10)
            Assert.AreEqual(0, BFDPlayerPrefManager.GetLaunchCount(),
                "After DeleteAll + restart, data should stay cleared, not re-migrated from PlayerPrefs");
        }

        #endregion

        #region Theme Item Click Prefs Tests

        [Test]
        public void ActivateThemeItemClickPrefs_SetsAllEnums()
        {
            BFDPlayerPrefManager.ActivateThemeItemClickPrefs();

            int totalEnums = Enum.GetNames(typeof(BFDConstants.SingleClickPref)).Length;
            for (int i = 0; i < totalEnums; i++)
            {
                BFDConstants.SingleClickPref item = (BFDConstants.SingleClickPref)i;
                int value = BFDPlayerPrefManager.GetInt(item.ToString());
                Assert.AreEqual(1, value, $"SingleClickPref {item} should be set to 1");
            }
        }

        #endregion

        #region Migration Tests

        [Test]
        public void Migration_CopiesLaunchCountFromPlayerPrefs()
        {
            // Pre-populate PlayerPrefs with a launch count (simulating pre-migration build)
            string fullKey = BFDConstants.prefPrefix + BFDPlayerPrefManager.pref_LaunchCount;
            PlayerPrefs.SetInt(fullKey, 5);
            PlayerPrefs.Save();

            // First access triggers migration
            int launchCount = BFDPlayerPrefManager.GetLaunchCount();
            Assert.AreEqual(5, launchCount, "Launch count should be migrated from PlayerPrefs");
        }

        [Test]
        public void Migration_CopiesToutorialFlagsFromPlayerPrefs()
        {
            // Pre-populate PlayerPrefs with tutorial flags
            string fullKey = BFDConstants.prefPrefix + BFDPlayerPrefManager.pref_ClickOnTop;
            PlayerPrefs.SetInt(fullKey, 1);
            PlayerPrefs.Save();

            // First access triggers migration
            bool isShown = BFDPlayerPrefManager.Get_IsTutorialShown(BFDPlayerPrefManager.pref_ClickOnTop);
            Assert.IsTrue(isShown, "Tutorial flag should be migrated from PlayerPrefs");
        }

        [Test]
        public void Migration_CopiesThemeIndexFromPlayerPrefs()
        {
            string fullKey = BFDConstants.prefPrefix + BFDPlayerPrefManager.pref_lastThemeIndex;
            PlayerPrefs.SetInt(fullKey, 3);
            PlayerPrefs.Save();

            int themeIndex = BFDPlayerPrefManager.GetInt(BFDPlayerPrefManager.pref_lastThemeIndex);
            Assert.AreEqual(3, themeIndex, "Theme index should be migrated from PlayerPrefs");
        }

        [Test]
        public void Migration_CopiesSingleClickPrefsFromPlayerPrefs()
        {
            // Pre-populate a SingleClickPref key
            string fullKey = BFDConstants.prefPrefix + BFDConstants.SingleClickPref.Hat_SingleClick.ToString();
            PlayerPrefs.SetInt(fullKey, 1);
            PlayerPrefs.Save();

            int value = BFDPlayerPrefManager.GetInt(BFDConstants.SingleClickPref.Hat_SingleClick.ToString());
            Assert.AreEqual(1, value, "SingleClickPref should be migrated from PlayerPrefs");
        }

        [Test]
        public void Migration_OnlyRunsOnce()
        {
            // Pre-populate PlayerPrefs
            string fullKey = BFDConstants.prefPrefix + BFDPlayerPrefManager.pref_LaunchCount;
            PlayerPrefs.SetInt(fullKey, 5);
            PlayerPrefs.Save();

            // First access triggers migration
            BFDPlayerPrefManager.GetLaunchCount();

            // Modify PlayerPrefs after migration
            PlayerPrefs.SetInt(fullKey, 999);
            PlayerPrefs.Save();

            // Reset instance (simulates app restart) — should reload from JSON, not re-migrate
            BFDPlayerPrefManager.ResetForTesting();
            int launchCount = BFDPlayerPrefManager.GetLaunchCount();
            Assert.AreEqual(5, launchCount, "Should read from JSON (5), not re-migrate from PlayerPrefs (999)");
        }

        #endregion
    }
}
