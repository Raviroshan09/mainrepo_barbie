using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Components;
using System;
using System.Globalization;
using pblib;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

public delegate void OnLanguageDidChange(string language);

namespace pblib {
	public class PBLocalizationManager : MonoBehaviour {
		public Dictionary<string, string> tableData;
		public string[] tableCollectionNames;

		const string LANGUAGE_KEY = "Localization.LangCode";
		const string DEFAULT_LANGUAGE = "en";

		public string currentStringTableReference;

		//private static PBLocalizationManager _sharedInstance;
		public static PBLocalizationManager Instance;

		/// <summary>
		/// Initialise Localiation Settings
		/// Sets Language Locale
		/// Loads Table
		/// Unloads Table
		/// Localizes String
		/// Localizes Assets
		/// </summary>

		string currentLanguage;

		private void Awake() {
			if (Instance == null) {
				Instance = this;
			} else {
				Destroy(this);
			}
		}

		public OnLanguageDidChange onLanguageDidChange;

		// <summary>
		/// Initialization of Localization settings.
		/// </summary>
		/// <returns></returns>
		public IEnumerator InitializeSettings() {
			// Wait for the localization system to initialize, loading Locales, preloading etc.
			var operation = LocalizationSettings.InitializationOperation;
			yield return operation;
			Debug.Log("PBLocalizationManger : Initialised");
			/* INITIAL LANGUAGE:
            *
            *
            * If the device Language is set to German,
            * the default language will be German, otherwise English.
            */
			//PBPlayerPrefs.SetString(LANGUAGE_KEY, DEFAULT_LANGUAGE);

			currentLanguage = PBPlayerPrefs.GetString("Localization.LangCode", "");
			if (currentLanguage != string.Empty) {
				if (currentLanguage.Equals("zh"))
					currentLanguage = "zh-Hans";
				else if (currentLanguage.Equals("pt"))
					currentLanguage = "pt-BR";

				PBLogger.log("SetLanguage from PlayerPrefs : " + currentLanguage);
				LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(currentLanguage);
			} else {
				PBLogger.log("Application.systemLanguage : " + Application.systemLanguage);

				var cultureInfo = DEFAULT_LANGUAGE;
				var locale = LocalizationSettings.AvailableLocales.GetLocale(cultureInfo);
				Debug.Log("Locale from CultureInfo : " + locale.Identifier);

				List<SystemLanguage> supportedLanguages = new List<SystemLanguage> {
					SystemLanguage.English,
					SystemLanguage.German,
					SystemLanguage.ChineseSimplified,
					SystemLanguage.Spanish,
					SystemLanguage.Japanese,
					SystemLanguage.French,
					SystemLanguage.Portuguese
				};
				if (supportedLanguages.Contains(Application.systemLanguage)) {
					PBLogger.log("SetLanguage from Application.systemLanguage : " + Application.systemLanguage);
					//LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("pt-BR");
					LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(Application.systemLanguage);
				} else if (locale != null) {
					PBLogger.log("SetLanguage from CultureInfo : " + locale.Identifier);
					LocalizationSettings.SelectedLocale = locale;
				}
				currentLanguage = LocalizationSettings.SelectedLocale.Identifier.Code;
			}
			PBPlayerPrefs.SetString("UnityLanguage", LocalizationSettings.SelectedLocale.Identifier.Code);
			Debug.Log("Current Locale : " + LocalizationSettings.SelectedLocale.Identifier.Code);

			onLanguageDidChange?.Invoke(currentLanguage);
		}

		public IEnumerator LoadTable(string _tableEntryReference) {
			var tableOp = LocalizationSettings.StringDatabase.GetTableAsync(_tableEntryReference);
			yield return tableOp;

			Debug.Log(tableOp.Result);
			if (tableOp.IsDone) {
				//Debug.Log("Table Loaded!.");

			}
			currentStringTableReference = _tableEntryReference;
		}


		/// <summary>
		/// Gives you the current Locale saved in PlayerPref.
		/// </summary>
		/// <returns></returns>
		public string GetCurrentLanguageCODE() {
			if (currentLanguage == "pt-BR")
				return "en";
			return currentLanguage;
		}

		public string GetOverridedCurrentLanguageCODE() {
			return currentLanguage;
		}

		public string CurrentStandardLanguageCode {
			get {
				if (currentLanguage == "zh-Hans")
					return "zh";
				return currentLanguage;
			}
		}

		/// <summary>
		/// For Debugging purposes.
		/// </summary>
		/// <param name="code"></param>
		void SetDebugLanguageCode(string code) {
			SetLanguageTo(code);
		}
		/// <summary>
		/// Changes the language to selected language in the Language PopUp UI.
		/// </summary>
		/// <param name="toLanguage"></param>
		public void SetLanguageTo(String code) {
			var availableLocales = LocalizationSettings.AvailableLocales;
			for (int i = 0; i < availableLocales.Locales.Count; ++i) {
				var locale = availableLocales.Locales[i];
				if (code == locale.Identifier.Code) {
					LocalizationSettings.SelectedLocale = locale;
					Debug.Log("ToggleName : " + code + " SetLanguage : " + LocalizationSettings.SelectedLocale.Identifier.Code);
					currentLanguage = LocalizationSettings.SelectedLocale.Identifier.Code;
					PBPlayerPrefs.SetString(LANGUAGE_KEY, LocalizationSettings.SelectedLocale.Identifier.Code);
					PBPlayerPrefs.SetString("UnityLanguage", LocalizationSettings.SelectedLocale.Identifier.Code);
					onLanguageDidChange?.Invoke(currentLanguage);
				}
			}
		}

		/// <summary>
		/// Localise the String(s).
		/// </summary>
		/// <param name="gObj"></param>
		/// <param name="tableEntryRef"></param>
		public void LocalizeString(GameObject gObj, string tableName, string entryName) {
			var localizedString = new LocalizedString(tableName, entryName);
			//Debug.Log("Localized String : " + localizedString.GetLocalizedString());
			gObj.GetComponentInChildren<LocalizeStringEvent>().StringReference = localizedString;
		}

		/// <summary>
		/// Localizes the Smart String(s).
		/// Dictionary will have 'key' as the variable set as smart string in the table.
		/// And 'value' as the dynamic variable fetched in the code.
		/// </summary>
		/// <param name="gObj"></param>
		/// <param name="tableEntryRef"></param>
		/// <param name="args"></param>
		public void LocalizeString(GameObject gObj, string tableName, string entryName, Dictionary<string, string> args) {
			var localizedString = new LocalizedString(tableName, entryName);
			localizedString.Arguments = new object[] { args };
			Debug.Log("Localized Smart String : " + localizedString.GetLocalizedString());
			gObj.GetComponentInChildren<LocalizeStringEvent>().StringReference = localizedString;
		}

		public string GetLocalizedString(StringTable table, string entryName) {
			// Get the table entry. The entry contains the localized string and Metadata
			var entry = table.GetEntry(entryName);
			return entry.GetLocalizedString(); // We can pass in optional arguments for Smart Format or String.Format here.
		}

		public string GetLocalizedString(StringTable table, string entryName, Dictionary<string, string> args) {
			// Get the table entry. The entry contains the localized string and Metadata
			var entry = table.GetEntry(entryName);
			return entry.GetLocalizedString(new object[] { args }); // We can pass in optional arguments for Smart Format or String.Format here.
		}
		//==================================================== Miscellaneous===================================
		/// <summary>
		/// Loads all the string table asynchronously and adds all translated string in to a Dictionary.
		/// Call this every time a locale is changed
		///
		/// </summary>
		/// <returns></returns>
		public IEnumerator LoadAllTables() {
			tableData = new Dictionary<string, string>();

			//string[] tableCollectionNames = {"HomeScreen", "OnBoarding", "ParentalGate", "RateUs", "Settings", "SignUpLegacy", "SubcriptionPlan", "Arcadia" };

			foreach (var tablename in tableCollectionNames) {
				var tableOp = LocalizationSettings.StringDatabase.GetTableAsync(tablename);
				yield return tableOp;

				foreach (var entry in tableOp.Result) {
					// Get the key name
					var keyName = tableOp.Result.SharedData.GetEntry(entry.Key)?.Key;

					// If its a smart string then we may need to pass some arguments here
					tableData[keyName] = entry.Value.GetLocalizedString();
					//Debug.Log("TABLENAME : " + tablename + " | KEY ENTRY : " + keyName + " | VALUE : " + tableData[keyName]);
				}
			}
		}

		public string GetLocalizedStringForKey(string KeyEntry) {
			if (KeyEntry.Length <= 0)
				return KeyEntry;

			string localizedstring;
			if (!tableData.ContainsKey(KeyEntry) || tableData[KeyEntry] == string.Empty) {
				/*
                * Localization: When String Table not loaded, assign the Key Entry as localized string.
                * NOTE: The KeyEntry has to be same as Localized String Value in English Table. English Table becomes the fallback here.
                */
				//("Table Not Loaded, assign key Entry as fallback");
				localizedstring = KeyEntry;
			} else {
				/* Fetches the translated value from the table data dictionary. */
				localizedstring = tableData[KeyEntry];
			}
			return localizedstring;
		}
	}
}



