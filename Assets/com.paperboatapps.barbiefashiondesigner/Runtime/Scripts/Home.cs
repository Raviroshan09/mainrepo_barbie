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
        [SerializeField] Button playBarbieBtn;
        [SerializeField] Button playPixiBtn;
        [SerializeField] TMP_Dropdown langSelectDD, themeSelectDD, userSelectDD;
        public static bool firstLaunch = true;

        private void OnEnable()
        {
            playBarbieBtn.onClick.AddListener(LoadBarbie);
            playPixiBtn.onClick.AddListener(LoadPixi);
            langSelectDD.onValueChanged.AddListener(SetLanguage);
            themeSelectDD.onValueChanged.AddListener(SetTheme);
            userSelectDD.onValueChanged.AddListener(SetUser);
        }

        private void OnDisable()
        {
            playBarbieBtn.onClick.RemoveListener(LoadBarbie);
            playPixiBtn.onClick.RemoveListener(LoadPixi);
            langSelectDD.onValueChanged.RemoveListener(SetLanguage);
            themeSelectDD.onValueChanged.RemoveListener(SetTheme);
            userSelectDD.onValueChanged.RemoveListener(SetUser);
        }


        IEnumerator Start()
        {
            if (firstLaunch)
            {
                firstLaunch = false;

                SetLanguage(0);
                SetTheme(0);
                SetUser(0);

                string path = Application.streamingAssetsPath;
                yield return PBAssetBundleManager._Instance.LoadBundleFromPath(path, "Fonts", "fonts", OnFontsLoaded);// (bool isLoaded) => { }
            }
        }

        IEnumerator LoadGameBundle()
        {
            if (BFDConstants.isFreeUser)
            {
                yield return ContentManager.Instance.LoadBundle(BFDConstants.gameName.ToLower() + "_free", BFDConstants.gameName.ToLower() + "_free", OnAssetBundleLoaded);
            }
            else
            {
                yield return ContentManager.Instance.LoadBundle(BFDConstants.gameName.ToLower() + "_free", BFDConstants.gameName.ToLower() + "_free", null);
                yield return ContentManager.Instance.LoadBundle(BFDConstants.gameName.ToLower() + "_free", BFDConstants.gameName.ToLower() + "_paid", OnAssetBundleLoaded);
            }
        }


        AsyncOperation async = null;
        void OnAssetBundleLoaded(bool isLoaded)
        {
            async = SceneManager.LoadSceneAsync(BFDConstants.Scene_Splash);
            if (async != null)
                async.allowSceneActivation = true;
            else
                Debug.LogError("AsyncOperation is null. Did you call LoadMenu()?");
        }

        void OnFontsLoaded(bool isLoaded)
        {
            print("Fonts loaded successfully" + isLoaded);
        }

        void LoadBarbie()
        {
            StartCoroutine(LoadGameBundle());
        }

        void LoadPixi()
        {
            SceneManager.LoadSceneAsync("PD_Nail");
        }

        void SetLanguage(int num)
        {
            if (num == 0)
            {
                BFDConstants.SetCurrentLanguage("en");//English
            }
            else if (num == 1)
            {
                BFDConstants.SetCurrentLanguage("de");//German
            }
            else if (num == 2)
            {
                BFDConstants.SetCurrentLanguage("fr");//French
            }
            else if (num == 3)
            {
                BFDConstants.SetCurrentLanguage("es");//Spanish
            }
            else if (num == 4)
            {
                BFDConstants.SetCurrentLanguage("zh-Hans");//Chinese
            }
            else if (num == 5)
            {
                BFDConstants.SetCurrentLanguage("ja");//Japanese
            }
            else if (num == 6)
            {
                BFDConstants.SetCurrentLanguage("pt-BR");//Portuguese
            }
            else if (num == 7)
            {
                BFDConstants.SetCurrentLanguage("ar");//Arabic
            }
            else
            {
                BFDConstants.SetCurrentLanguage("en");//English
            }
            //SetLocale_Localization(languageCode);
        }

        public void SetLocale_Localization(string localeCode)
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

        void SetTheme(int num)
        {
            if (num == 0)
            {
                BFDConstants.SetCurrentTheme("default");
            }
            else if (num == 1)
            {
                BFDConstants.SetCurrentTheme("halloween");
            }
            else if (num == 2)
            {
                BFDConstants.SetCurrentTheme("christmas");
            }
        }
        public void EraseGameData()
        {
            BFDPlayerPrefManager.DeleteAll();
            Debug.Log("Game data erased.");
        }


        void SetUser(int num)
        {
            if (num == 0)
            {
                BFDConstants.isFreeUser = true;
            }
            else if (num == 1)
            {
                BFDConstants.isFreeUser = false;
            }
        }

    }
}
