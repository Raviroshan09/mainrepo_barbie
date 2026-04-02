namespace pblib {
	public class ThemeManager {
		public static readonly string kSummerTheme = "summer";
		public static readonly string kEasterTheme = "easter";
		public static readonly string kHalloweenTheme = "halloween";
		public static readonly string kChristmasTheme = "christmas";
		public static readonly string kCandyTheme = "candy";
		public static readonly string kUSIndependenceDay = "usindependence";
		public static readonly string kBackToSchool = "backtoschool";
		public static readonly string kDefaultTheme = "default";

		public static readonly string THEME_GAME_HOMESCREEN = "ThemeGame";

		public static string CurrentFestiveTheme = kHalloweenTheme;
		static string DefaultTheme = "";

		static string kThemeConfigKey = "KiddopiaDefaultTheme";
		static string kCurrentTheme = "KiddopiaCurrentTheme";
		static string kThemeAppearCount = "ThemeIntroPopupAppearCount";
		public static string KThemeAppearCountKey {
			get => kThemeAppearCount;
		}
		public static void setThemeConfigVersion(string version) {
			kThemeConfigKey = "KiddopiaDefaultTheme" + version;
			kCurrentTheme = "KiddopiaCurrentTheme" + version;
			kThemeAppearCount += version;
		}

		public static void SetDefaultTheme(string defaultTheme) {
			DefaultTheme = defaultTheme;
		}

		public static void SetCurrentFestiveTheme(string festiveTheme) {
			CurrentFestiveTheme = festiveTheme;
		}

		/// <summary>
		/// Returns the current festive theme
		/// </summary>
		/// <returns>Current festive theme</returns>
		public static string GetCurrentTheme() {
			string remoteTheme = PBAppConfig.Instance.StringValueForKeyWithDefault(kThemeConfigKey, DefaultTheme);
			string currentTheme = PBPlayerPrefs.GetString(kCurrentTheme, remoteTheme);
			PBPlayerPrefs.SetString("CocosTheme", currentTheme);
			return currentTheme;
		}

		/// <summary>
		/// Enable or Disable current theme.
		/// </summary>
		/// <param name="status">true to enable and false to disable to default theme.</param>
		public static void SetFestiveThemeOn(bool status) {
			if (status) {
				PBPlayerPrefs.SetString(kCurrentTheme, CurrentFestiveTheme);
				PBPlayerPrefs.SetString("CocosTheme", CurrentFestiveTheme);
			} else {
				PBPlayerPrefs.SetString(kCurrentTheme, kDefaultTheme);
				PBPlayerPrefs.SetString("CocosTheme", kDefaultTheme);
			}

		}

		public static bool IsFestiveThemeOn {
			get {
				return GetCurrentTheme() == CurrentFestiveTheme;
			}
		}

		public static string GetCurrentThemeHomeScreenSupported() {
			string currentTheme = CurrentFestiveTheme;
			if (currentTheme == kHalloweenTheme) {
				return "SpookyTown";
			} else if (currentTheme == kChristmasTheme) {
				return "WinterWonderland";
			} else {
				return THEME_GAME_HOMESCREEN;
			}
		}
	}
}

