using System;
using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using ContentDelivery;
using pblib;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using VContainer;


namespace BarbieFashionDesigner
{
    public class BFDSplashScript : MonoBehaviour
    {
#pragma warning disable CS0612 // Suppress obsolete warning for fallback
        [Inject] private IBFDVOService _voService;

        private IBFDVOService VOService => _voService ?? (IBFDVOService)BFDVOManager.instance;
#pragma warning restore CS0612

        [SerializedDictionary("Language code", "GameObject from scene")]
        [SerializeField] SerializedDictionary<BFDConstants.CustomLocale, GameObject> localisedSplashTitleList;

        [SerializeField] private AudioMixer mixer;
        [SerializeField] private string musicVolumeKey = "music_volume";
        [SerializeField] private float waitTime = 3f;

        [SerializeField] private Animation fadeAnim;

        void Awake()
        {
            Time.timeScale = 1f;

#if !UNITY_EDITOR
            BFDConstants.isTestingMode = false;
#endif
            BFDPlayerPrefManager.IncrementLaunchCount();
        }


        IEnumerator Start()
        {
#if KIDDOPIA
            BFDConstants.isFreeUser = !User.Instance.IsMember;

            //Get Theme from Kiddopia
            string crrTheme = ThemeManager.GetCurrentTheme();
            SetThemeInGame(crrTheme);

            //Get Language from Kiddopia
            string lCode = PBLocalizationManager.Instance.GetCurrentLanguageCODE();
            SetLanguageInGame(lCode);
           
            HandleMusic();
#else
            Application.targetFrameRate = 60;
            mixer.SetFloat(musicVolumeKey, 0f);//music always on
#endif

            //Setting Theme and language is done using 'Home' Scene

            //Load Theme Bundle
            if ((int)BFDConstants.GetCurrentTheme() != 0)
            {
                //print("Splash ------->>>>>>>> :: " + "bfd_" + BFDConstants.GetCurrentTheme().ToString().ToLower());
                yield return ContentManager.Instance.LoadBundle(BFDConstants.gameName.ToLower() + "_free", "bfd_" + BFDConstants.GetCurrentTheme().ToString().ToLower() + "_free", null);
                if (!BFDConstants.isFreeUser)//Paid user
                {
                    yield return ContentManager.Instance.LoadBundle(BFDConstants.gameName.ToLower() + "_free", "bfd_" + BFDConstants.GetCurrentTheme().ToString().ToLower() + "_paid", null);
                }
            }

            //Load Language Bundle
            yield return ContentManager.Instance.LoadBundle(BFDConstants.gameName.ToLower() + "_free", "bfd_" + BFDConstants.GetCurrentLanguage().ToString().ToLower() + "_audio", null);
            //Debug.Log("Language bundle loaded" + "bfd_" + BFDConstants.GetCurrentLanguage().ToString().ToLower() + "_audio");


            //Check theme items 
            BFDConstants.ThemesEnum crrThemeEnum = BFDConstants.GetCurrentTheme();
            int crrThemeIndex = (int)crrThemeEnum;
            if (true)//crrThemeIndex != 0)
            {
                int lastThemeIndex = BFDPlayerPrefManager.GetInt(BFDPlayerPrefManager.pref_lastThemeIndex, 0);
                if (lastThemeIndex != crrThemeIndex) //theme changed
                {
                    BFDPlayerPrefManager.SetInt(BFDPlayerPrefManager.pref_lastThemeIndex, crrThemeIndex);

                    //mark all items of this theme as new
                    BFDPlayerPrefManager.ActivateThemeItemClickPrefs();
                }
            }


            ShowSplashTitle();

            VOService.LoadAll_AudioClips();
            BFDGameEvents.RaiseVO(VO_Enum.BarbieFashionDesigner);//Intro

            StartCoroutine(LoadGameScene());
        }



        IEnumerator LoadGameScene()
        {
            yield return new WaitForSeconds(waitTime);
            //fadeAnim.Play("FadeIn");
            //yield return new WaitForSeconds(.5f);
            print("Loading Scene: " + BFDConstants.Scene_Ethnicity);
            SceneManager.LoadScene(BFDConstants.Scene_Ethnicity);
        }




        #region Helper Methods

        void SetThemeInGame(string _theme)
        {
            BFDConstants.SetCurrentTheme(_theme);
        }

        void SetLanguageInGame(string code)
        {
            BFDConstants.SetCurrentLanguage(code);
        }

        void HandleMusic()
        {
            PBAudioManager.Instance.StopBGMusic();
            if (PBPlayerPrefs.GetBool("PBSetting.MusicOn", true)) //music
            {
                mixer.SetFloat(musicVolumeKey, 0f);
                //float dbVolume = Mathf.Log10(volume) * 20;
                //mixer.SetFloat("MasterVolume", dbVolume);
            }
            else
            {
                mixer.SetFloat(musicVolumeKey, -80f);
            }
        }

        void ShowSplashTitle()
        {
            if (localisedSplashTitleList.TryGetValue(BFDConstants.GetCurrentLanguage(), out GameObject localisedSplashTitle))
            {
                localisedSplashTitle.SetActive(true);
            }
            else
            {
                Debug.LogError("Localised splash title not found for language code: " + BFDConstants.GetCurrentLanguage());
            }
        }



        #endregion
    }
}