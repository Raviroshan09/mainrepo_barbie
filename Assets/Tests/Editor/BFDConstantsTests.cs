using System;
using NUnit.Framework;

namespace BarbieFashionDesigner.Tests
{
    [TestFixture]
    public class BFDConstantsTests
    {
        [TearDown]
        public void TearDown()
        {
            // Reset static state to defaults to avoid test-order dependencies
            BFDConstants.SetCurrentLanguage("en");
            BFDConstants.SetCurrentTheme("default");
        }

        #region SetCurrentLanguage Tests

        [Test]
        public void SetCurrentLanguage_English_SetsCorrectLocale()
        {
            BFDConstants.SetCurrentLanguage("en");
            Assert.AreEqual(BFDConstants.CustomLocale.English, BFDConstants.GetCurrentLanguage());
        }

        [Test]
        public void SetCurrentLanguage_Chinese_SetsCorrectLocale()
        {
            BFDConstants.SetCurrentLanguage("zh-Hans");
            Assert.AreEqual(BFDConstants.CustomLocale.Chinese, BFDConstants.GetCurrentLanguage());
        }

        [Test]
        public void SetCurrentLanguage_German_SetsCorrectLocale()
        {
            BFDConstants.SetCurrentLanguage("de");
            Assert.AreEqual(BFDConstants.CustomLocale.German, BFDConstants.GetCurrentLanguage());
        }

        [Test]
        public void SetCurrentLanguage_French_SetsCorrectLocale()
        {
            BFDConstants.SetCurrentLanguage("fr");
            Assert.AreEqual(BFDConstants.CustomLocale.French, BFDConstants.GetCurrentLanguage());
        }

        [Test]
        public void SetCurrentLanguage_Japanese_SetsCorrectLocale()
        {
            BFDConstants.SetCurrentLanguage("ja");
            Assert.AreEqual(BFDConstants.CustomLocale.Japanese, BFDConstants.GetCurrentLanguage());
        }

        [Test]
        public void SetCurrentLanguage_Spanish_SetsCorrectLocale()
        {
            BFDConstants.SetCurrentLanguage("es");
            Assert.AreEqual(BFDConstants.CustomLocale.Spanish, BFDConstants.GetCurrentLanguage());
        }

        [Test]
        public void SetCurrentLanguage_Unknown_DefaultsToEnglish()
        {
            BFDConstants.SetCurrentLanguage("xx-unknown");
            Assert.AreEqual(BFDConstants.CustomLocale.English, BFDConstants.GetCurrentLanguage());
        }

        [Test]
        public void SetCurrentLanguage_SetsLanguageCode()
        {
            BFDConstants.SetCurrentLanguage("fr");
            Assert.AreEqual("fr", BFDConstants.GetCurrentLanguageCode());
        }

        #endregion

        #region SetCurrentTheme Tests

        [Test]
        public void SetCurrentTheme_Default_SetsCorrectTheme()
        {
            BFDConstants.SetCurrentTheme("default");
            Assert.AreEqual(BFDConstants.ThemesEnum.Default, BFDConstants.GetCurrentTheme());
        }

        [Test]
        public void SetCurrentTheme_Halloween_SetsCorrectTheme()
        {
            BFDConstants.SetCurrentTheme("halloween");
            Assert.AreEqual(BFDConstants.ThemesEnum.Halloween, BFDConstants.GetCurrentTheme());
        }

        [Test]
        public void SetCurrentTheme_Christmas_SetsCorrectTheme()
        {
            BFDConstants.SetCurrentTheme("christmas");
            Assert.AreEqual(BFDConstants.ThemesEnum.Christmas, BFDConstants.GetCurrentTheme());
        }

        [Test]
        public void SetCurrentTheme_Easter_SetsCorrectTheme()
        {
            BFDConstants.SetCurrentTheme("easter");
            Assert.AreEqual(BFDConstants.ThemesEnum.Easter, BFDConstants.GetCurrentTheme());
        }

        [Test]
        public void SetCurrentTheme_Candy_SetsCorrectTheme()
        {
            BFDConstants.SetCurrentTheme("candy");
            Assert.AreEqual(BFDConstants.ThemesEnum.Candy, BFDConstants.GetCurrentTheme());
        }

        [Test]
        public void SetCurrentTheme_Summer_SetsCorrectTheme()
        {
            BFDConstants.SetCurrentTheme("summer");
            Assert.AreEqual(BFDConstants.ThemesEnum.Summer, BFDConstants.GetCurrentTheme());
        }

        [Test]
        public void SetCurrentTheme_USIndependence_SetsCorrectTheme()
        {
            BFDConstants.SetCurrentTheme("usindependence");
            Assert.AreEqual(BFDConstants.ThemesEnum.USIndependance, BFDConstants.GetCurrentTheme());
        }

        [Test]
        public void SetCurrentTheme_BackToSchool_SetsCorrectTheme()
        {
            BFDConstants.SetCurrentTheme("backtoschool");
            Assert.AreEqual(BFDConstants.ThemesEnum.BackToSchool, BFDConstants.GetCurrentTheme());
        }

        #endregion

        #region Constant Value Tests

        [Test]
        public void PrefPrefix_IsCorrectValue()
        {
            Assert.AreEqual("BarbieFashionDesigner_", BFDConstants.prefPrefix);
        }

        [Test]
        public void ScrapbookFolder_IsCorrectValue()
        {
            Assert.AreEqual("BarbieFashionDesigner_Scrapbook", BFDConstants.ScrapbookFolder);
        }

        [Test]
        public void SceneNames_AreCorrectValues()
        {
            Assert.AreEqual("Home", BFDConstants.Scene_Home);
            Assert.AreEqual("BarbieFashionDesigner", BFDConstants.Scene_Splash);
            Assert.AreEqual("Ethnicity", BFDConstants.Scene_Ethnicity);
            Assert.AreEqual("BodyType", BFDConstants.Scene_BodyType);
            Assert.AreEqual("GamePlayMain", BFDConstants.Scene_GamePlayMain);
            Assert.AreEqual("Studio", BFDConstants.Scene_Studio);
            Assert.AreEqual("ScrapBook", BFDConstants.Scene_ScrapBook);
        }

        [Test]
        public void EnumCounts_MatchExpected()
        {
            Assert.AreEqual(4, Enum.GetValues(typeof(BFDConstants.Ethnicity)).Length);
            Assert.AreEqual(4, Enum.GetValues(typeof(BFDConstants.BodyType)).Length);
            Assert.AreEqual(6, Enum.GetValues(typeof(BFDConstants.CustomizableItemsEnum)).Length);
            Assert.AreEqual(8, Enum.GetValues(typeof(BFDConstants.ThemesEnum)).Length);
            Assert.AreEqual(6, Enum.GetValues(typeof(BFDConstants.CustomLocale)).Length);
            Assert.AreEqual(2, Enum.GetValues(typeof(BFDConstants.ItemType)).Length);
        }

        #endregion
    }
}
