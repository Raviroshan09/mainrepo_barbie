#pragma warning disable CS0612 // Delegates to BFDConstants obsolete fields intentionally
namespace BarbieFashionDesigner
{
    /// <summary>
    /// Injectable game state facade — delegates to BFDConstants static fields.
    /// Registered as Singleton in BFDProjectScope.
    ///
    /// This is a plain C# class (not MonoBehaviour) so VContainer creates it
    /// via constructor. BFDConstants remains the backing store to avoid timing
    /// issues (Home scene accesses state before ProjectScope exists).
    ///
    /// Consumers inject IBFDGameState for testability; BFDConstants fields
    /// are marked [Obsolete] but continue to work for non-injected code paths.
    /// </summary>
    public class BFDGameState : IBFDGameState
    {
        /// <summary>
        /// Static accessor for dual-access pattern fallback.
        /// Eagerly created so it's available before VContainer resolves IBFDGameState.
        /// This is safe because BFDGameState is a pure facade over BFDConstants static fields.
        /// </summary>
        public static BFDGameState Instance { get; private set; } = new BFDGameState();

        public BFDGameState()
        {
            Instance = this;
        }

        public BFDConstants.Ethnicity CurrentEthnicity
        {
            get => BFDConstants.CURRENT_ETHNICITY;
            set => BFDConstants.CURRENT_ETHNICITY = value;
        }

        public BFDConstants.BodyType CurrentBodyType
        {
            get => BFDConstants.CURRENT_BODY_TYPE;
            set => BFDConstants.CURRENT_BODY_TYPE = value;
        }

        public bool IsFreeUser
        {
            get => BFDConstants.isFreeUser;
            set => BFDConstants.isFreeUser = value;
        }

        public bool IsTestingMode
        {
            get => BFDConstants.isTestingMode;
            set => BFDConstants.isTestingMode = value;
        }

        public BFDConstants.ThemesEnum CurrentTheme
        {
            get => BFDConstants.GetCurrentTheme();
            set => BFDConstants.SetCurrentTheme(ThemeEnumToString(value));
        }

        public BFDConstants.CustomLocale CurrentLocale => BFDConstants.GetCurrentLanguage();

        public string CurrentLocaleCode => BFDConstants.GetCurrentLanguageCode();

        public void SetCurrentLanguage(string languageCode)
        {
            BFDConstants.SetCurrentLanguage(languageCode);
        }

        public void SetCurrentTheme(string theme)
        {
            BFDConstants.SetCurrentTheme(theme);
        }

        private static string ThemeEnumToString(BFDConstants.ThemesEnum theme)
        {
            switch (theme)
            {
                case BFDConstants.ThemesEnum.Default: return "default";
                case BFDConstants.ThemesEnum.Summer: return "summer";
                case BFDConstants.ThemesEnum.Easter: return "easter";
                case BFDConstants.ThemesEnum.Halloween: return "halloween";
                case BFDConstants.ThemesEnum.Christmas: return "christmas";
                case BFDConstants.ThemesEnum.Candy: return "candy";
                case BFDConstants.ThemesEnum.USIndependance: return "usindependence";
                case BFDConstants.ThemesEnum.BackToSchool: return "backtoschool";
                default: return "default";
            }
        }
    }
}
#pragma warning restore CS0612
