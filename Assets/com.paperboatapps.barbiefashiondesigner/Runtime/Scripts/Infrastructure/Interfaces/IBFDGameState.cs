namespace BarbieFashionDesigner
{
    /// <summary>
    /// Injectable interface for game-wide mutable state.
    /// Replaces direct access to BFDConstants static fields.
    ///
    /// Registered as Singleton in BFDProjectScope (persists across all scenes).
    /// Implemented by BFDGameState which delegates to BFDConstants as backing store.
    /// </summary>
    public interface IBFDGameState
    {
        BFDConstants.Ethnicity CurrentEthnicity { get; set; }
        BFDConstants.BodyType CurrentBodyType { get; set; }
        bool IsFreeUser { get; set; }
        bool IsTestingMode { get; set; }
        BFDConstants.ThemesEnum CurrentTheme { get; set; }
        BFDConstants.CustomLocale CurrentLocale { get; }
        string CurrentLocaleCode { get; }

        void SetCurrentLanguage(string languageCode);
        void SetCurrentTheme(string theme);
    }
}
