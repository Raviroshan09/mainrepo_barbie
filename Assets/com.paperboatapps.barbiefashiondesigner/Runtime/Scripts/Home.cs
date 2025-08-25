using System.Collections;
using System.Collections.Generic;
using pblib;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
// using UnityEngine.Localization;
// using UnityEngine.Localization.Settings;
using ContentDelivery;

namespace BarbieFashionDesigner
{
    public class Home : MonoBehaviour
    {
        [SerializeField]
        Button playBtn;
        [SerializeField]
        TMP_Dropdown langSelectDD, themeSelectDD;

        public static BFDConstants.CustomLocale currentLocale;
        public static string localizedBundleName = "barbiefashiondesigner";
        public static string gameName = "BarbieFashionDesigner";//Also change in BFDConstants.cs
        public string splashSceneName = "BarbieFashionDesigner";
        public static string languageCode = "en";

        private void OnEnable()
        {
            playBtn.onClick.AddListener(LoadMenu);
            langSelectDD.onValueChanged.AddListener(SelectLanguage);
            themeSelectDD.onValueChanged.AddListener(SelectTheme);
        }

        private void OnDisable()
        {
            playBtn.onClick.RemoveListener(LoadMenu);
            langSelectDD.onValueChanged.RemoveListener(SelectLanguage);
            themeSelectDD.onValueChanged.RemoveListener(SelectTheme);
        }


        IEnumerator Start()
        {
            BFDConstants.gameName = gameName;
            string path = Application.streamingAssetsPath;
            yield return PBAssetBundleManager._Instance.LoadBundleFromPath(path, "Fonts", "fonts", (bool isLoaded) => { });
            //yield return PBAssetBundleManager._Instance.LoadBundleFromPath(path, gameName, localizedBundleName, OnAssetBundleLoaded);
            yield return ContentManager.Instance.LoadBundle("kiddleague", localizedBundleName, OnAssetBundleLoaded);

            //yield return PBAssetBundleManager._Instance.LoadBundleFromPath(path, gameName, "localised_audio", (bool isLoaded)=>{});
        }

        AsyncOperation async = null;
        void OnAssetBundleLoaded(bool isLoaded)
        {
            //if (isLoaded)
            //    GameManager.DebugLog("Asset bundle loaded - scene");
        }
        void LoadMenu()
        {
            async = SceneManager.LoadSceneAsync(splashSceneName);
            async.allowSceneActivation = true;
        }

        void SelectLanguage(int num)
        {
            print("num : " + num);
            currentLocale = (BFDConstants.CustomLocale)num;
            BFDConstants.currentLocale = (BFDConstants.CustomLocale)num;
            switch (currentLocale)
            {
                case BFDConstants.CustomLocale.English:
                    languageCode = "en";
                    break;
                case BFDConstants.CustomLocale.Chinese:
                    languageCode = "zh-Hans";

                    break;
                case BFDConstants.CustomLocale.German:
                    languageCode = "de";

                    break;
                case BFDConstants.CustomLocale.French:
                    languageCode = "fr";

                    break;
                case BFDConstants.CustomLocale.Japanese:
                    languageCode = "ja";

                    break;
                case BFDConstants.CustomLocale.Spanish:
                    languageCode = "es";

                    break;
                default:
                    languageCode = "en";

                    break;
            }
            SetLocale(languageCode);

        }

        public void SetLocale(string localeCode)
        {
            // var selectedLocale = LocalizationSettings.AvailableLocales.Locales.Find(locale => locale.Identifier.Code == localeCode);

            // if (selectedLocale != null)
            // {
            //     LocalizationSettings.SelectedLocale = selectedLocale;
            //     Debug.Log($"Locale set to {localeCode}");
            // }
            // else
            // {
            //     Debug.LogWarning($"Locale {localeCode} not found!");
            // }
        }

        void SelectTheme(int num)
        {
            if (num == 0)
            {
                BFDConstants.currentTheme = BFDConstants.ThemesEnum.Default;
            }
            else if (num == 1)
            {
                BFDConstants.currentTheme = BFDConstants.ThemesEnum.Halloween;
            }
        }

    }
}
