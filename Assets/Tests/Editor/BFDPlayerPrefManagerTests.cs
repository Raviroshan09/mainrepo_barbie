using System;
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
            PlayerPrefs.DeleteAll();
        }

        [TearDown]
        public void TearDown()
        {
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

        #region Prefix Tests

        [Test]
        public void PrefPrefix_AppliedToKeys()
        {
            BFDPlayerPrefManager.SetInt("myKey", 1);
            // BFDPlayerPrefManager prepends BFDConstants.prefPrefix ("BarbieFashionDesigner_") to all keys
            Assert.IsTrue(PlayerPrefs.HasKey("BarbieFashionDesigner_myKey"));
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
    }
}
