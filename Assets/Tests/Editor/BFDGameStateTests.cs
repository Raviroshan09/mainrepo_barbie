using NUnit.Framework;

#pragma warning disable CS0612 // Tests verify facade delegates to BFDConstants obsolete fields
namespace BarbieFashionDesigner.Tests
{
    [TestFixture]
    public class BFDGameStateTests
    {
        private BFDGameState _gameState;

        [SetUp]
        public void SetUp()
        {
            _gameState = new BFDGameState();
        }

        [TearDown]
        public void TearDown()
        {
            // Reset static state to defaults
            BFDConstants.CURRENT_ETHNICITY = default;
            BFDConstants.CURRENT_BODY_TYPE = default;
            BFDConstants.isFreeUser = true;
            BFDConstants.isTestingMode = false;
            BFDConstants.SetCurrentTheme("default");
            BFDConstants.SetCurrentLanguage("en");
        }

        #region Ethnicity

        [Test]
        public void CurrentEthnicity_Get_DelegatesToBFDConstants()
        {
            BFDConstants.CURRENT_ETHNICITY = BFDConstants.Ethnicity.Asian;
            Assert.AreEqual(BFDConstants.Ethnicity.Asian, _gameState.CurrentEthnicity);
        }

        [Test]
        public void CurrentEthnicity_Set_UpdatesBFDConstants()
        {
            _gameState.CurrentEthnicity = BFDConstants.Ethnicity.African;
            Assert.AreEqual(BFDConstants.Ethnicity.African, BFDConstants.CURRENT_ETHNICITY);
        }

        #endregion

        #region BodyType

        [Test]
        public void CurrentBodyType_Get_DelegatesToBFDConstants()
        {
            BFDConstants.CURRENT_BODY_TYPE = BFDConstants.BodyType.Curvy;
            Assert.AreEqual(BFDConstants.BodyType.Curvy, _gameState.CurrentBodyType);
        }

        [Test]
        public void CurrentBodyType_Set_UpdatesBFDConstants()
        {
            _gameState.CurrentBodyType = BFDConstants.BodyType.Original;
            Assert.AreEqual(BFDConstants.BodyType.Original, BFDConstants.CURRENT_BODY_TYPE);
        }

        #endregion

        #region IsFreeUser

        [Test]
        public void IsFreeUser_Get_DelegatesToBFDConstants()
        {
            BFDConstants.isFreeUser = false;
            Assert.IsFalse(_gameState.IsFreeUser);
        }

        [Test]
        public void IsFreeUser_Set_UpdatesBFDConstants()
        {
            _gameState.IsFreeUser = false;
            Assert.IsFalse(BFDConstants.isFreeUser);
        }

        #endregion

        #region IsTestingMode

        [Test]
        public void IsTestingMode_Get_DelegatesToBFDConstants()
        {
            BFDConstants.isTestingMode = true;
            Assert.IsTrue(_gameState.IsTestingMode);
        }

        [Test]
        public void IsTestingMode_Set_UpdatesBFDConstants()
        {
            _gameState.IsTestingMode = true;
            Assert.IsTrue(BFDConstants.isTestingMode);
        }

        #endregion

        #region Theme

        [Test]
        public void CurrentTheme_Get_DelegatesToBFDConstants()
        {
            BFDConstants.SetCurrentTheme("halloween");
            Assert.AreEqual(BFDConstants.ThemesEnum.Halloween, _gameState.CurrentTheme);
        }

        [Test]
        public void CurrentTheme_Set_UpdatesBFDConstants()
        {
            _gameState.CurrentTheme = BFDConstants.ThemesEnum.Christmas;
            Assert.AreEqual(BFDConstants.ThemesEnum.Christmas, BFDConstants.GetCurrentTheme());
        }

        [Test]
        public void SetCurrentTheme_String_DelegatesToBFDConstants()
        {
            _gameState.SetCurrentTheme("summer");
            Assert.AreEqual(BFDConstants.ThemesEnum.Summer, BFDConstants.GetCurrentTheme());
        }

        #endregion

        #region Locale

        [Test]
        public void CurrentLocale_DelegatesToBFDConstants()
        {
            BFDConstants.SetCurrentLanguage("fr");
            Assert.AreEqual(BFDConstants.CustomLocale.French, _gameState.CurrentLocale);
        }

        [Test]
        public void CurrentLocaleCode_DelegatesToBFDConstants()
        {
            BFDConstants.SetCurrentLanguage("ja");
            Assert.AreEqual("ja", _gameState.CurrentLocaleCode);
        }

        [Test]
        public void SetCurrentLanguage_DelegatesToBFDConstants()
        {
            _gameState.SetCurrentLanguage("de");
            Assert.AreEqual(BFDConstants.CustomLocale.German, BFDConstants.GetCurrentLanguage());
            Assert.AreEqual("de", BFDConstants.GetCurrentLanguageCode());
        }

        #endregion

        #region Static Instance

        [Test]
        public void Constructor_SetsStaticInstance()
        {
            Assert.AreSame(_gameState, BFDGameState.Instance);
        }

        #endregion

        #region Interface Contract

        [Test]
        public void ImplementsIBFDGameState()
        {
            Assert.IsInstanceOf<IBFDGameState>(_gameState);
        }

        #endregion
    }
}
#pragma warning restore CS0612
