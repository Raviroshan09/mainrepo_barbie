namespace pblib {
	public class PBAppConfig {
		private static bool isDev;
		public static bool isDevMode {
			get {
				return isDev;
			}
			set {
				isDev = value;
			}
		}

		static PBAppConfig pBAppConfig;
		static AppConfig config;

		public static PBAppConfig Instance {
			get {
				if (pBAppConfig == null) {
					pBAppConfig = new PBAppConfig();
				}

				return pBAppConfig;
			}
		}

		#region Implementation

		private PBAppConfig() {
			if (config == null) {
				if (isDev) {
					config = new AppConfig();
				} else {
					config = new ProdConfig();
				}
			}
		}

		public string StringValueForKeyWithDefault(string key, string defaultValue) {
			//PBLogger.log($"[PBAppConfig::GetString] key : {key} defaultValue : ${defaultValue}");
			return config.StringValueForKeyWithDefault(key, defaultValue);
		}

		public int IntValueForKeyWithDefault(string key, int defaultValue) {
			return config.IntValueForKeyWithDefault(key, defaultValue);
		}

		public bool BoolValueForKeyWithDefault(string key, bool defaultValue) {
			return config.BoolValueForKeyWithDefault(key, defaultValue);
		}

		public float FloatValueForKeyWithDefault(string key, float defaultValue) {
			return config.FloatValueForKeyWithDefault(key, defaultValue);
		}

		#endregion
	}
}

