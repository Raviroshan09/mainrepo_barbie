using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using ContentDelivery;
using pblib;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public enum VO_Enum
    {
        Amazing,
        AndClickClickClick,
        AndShesCameraReadyLetsgoToThePhotoBooth,
        BarbieFashionDesigner,
        Bottoms,
        DontForgetToSaveYourNewLook,
        Eyewear,
        FashionDesigner,
        FashionDesignerBarbie,
        Footwear,
        GetSetStyle,
        GoodJob,
        GreatChoice,
        Headwear,
        HmmLetsChangeTheBGPickNewOne,
        Jackets,
        KeepStylingToCreateYourVeryOwnLookBook,
        LookingGood,
        Nice,
        NowPickTheColorYouLikeMost,
        OooLetsTrySomethingFunTapTap,
        Perfect,
        PlayWithPatternsPickTheCutest,
        SoPretty,
        ThatLooksGreat,
        ThatLooksLovely,
        TimeToAddStickers,
        Tops,
        WelcomeToBFDPickYourFavorite,
        WhomeDoYouWantToStyleChooseOne,
        WowSoManyCuteOptionsTakeYourPick
    }

    public class BFDVOManager : MonoBehaviour, IBFDVOService
    {

        [System.Obsolete("Phase 5: Use IBFDVOService via DI. Instance retained for BFDEthnicitySelection exit cleanup only.")]
        public static BFDVOManager instance;

        [SerializedDictionary("VO Language", "Bundle Name")]
        [SerializeField] SerializedDictionary<BFDConstants.CustomLocale, string> voiceBundleDictionary;

        [Header("Runtime")]
        [SerializeField] SerializedDictionary<VO_Enum, AudioClip[]> voiceClips;

        AudioSource audioSource;

#pragma warning disable CS0612 // Suppress obsolete warning for internal instance management
        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                Debug.LogError("AudioSource component is missing on BFDVOManager.");
            }

            // Initialize the voiceClips dictionary
            voiceClips = new SerializedDictionary<VO_Enum, AudioClip[]>();
            lastEncouragement = Random.Range(0, 4);

            // Subscribe to audio events
            BFDGameEvents.OnVORequested += Play_VoiceOver;
            BFDGameEvents.OnEncouragementVORequested += PlayRandomEncouragementVO_NonFrequent;
            BFDGameEvents.OnEncouragementVOAlwaysRequested += PlayRandomEncouragementVO;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                BFDGameEvents.OnVORequested -= Play_VoiceOver;
                BFDGameEvents.OnEncouragementVORequested -= PlayRandomEncouragementVO_NonFrequent;
                BFDGameEvents.OnEncouragementVOAlwaysRequested -= PlayRandomEncouragementVO;
            }
        }
#pragma warning restore CS0612

#if UNITY_EDITOR
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                StartCoroutine(LoadBundlesForTesting());//Testing
                Invoke(nameof(LoadAll_AudioClips), 1f);

            }
        }
#endif


        public void Play_VoiceOver(VO_Enum voType, int index = -1)
        {
            audioSource.Stop();
            if (voiceClips.ContainsKey(voType) && voiceClips[voType].Length > 0)
            {
                if (index == -1)
                {
                    index = Random.Range(0, voiceClips[voType].Length);
                }

                AudioClip[] clips = voiceClips[voType];
                AudioClip clipToPlay = clips[index];
                audioSource.clip = clipToPlay;
                audioSource.Play();
            }
            else
            {
                print("No VO clips found for: " + voType);
            }
        }

        public int Get_Random_VoiceOver_Index(VO_Enum voType)
        {
            if (voiceClips.ContainsKey(voType) && voiceClips[voType].Length > 0)
            {
                AudioClip[] clips = voiceClips[voType];
                int randomIndex = Random.Range(0, clips.Length);
                return randomIndex;
            }
            else
            {
                print("No VO clips found for: " + voType);
                return -1;
            }
        }

        public float Get_VoiceOver_Length(VO_Enum voType, int index = 0)
        {
            if (voiceClips.ContainsKey(voType) && voiceClips[voType].Length > 0)
            {
                AudioClip[] clips = voiceClips[voType];
                AudioClip clipToCheck = clips[index];
                return clipToCheck.length;
            }
            else
            {
                print("No VO clips found for: " + voType);
                return 0f;
            }
        }

        public void PlayRandomEncouragementVO()
        {
            VO_Enum voToPlay = Get_Random_Encouragement_VO();
            int randomIndex = Get_Random_VoiceOver_Index(voToPlay);
            Play_VoiceOver(voToPlay, randomIndex);
        }


        //1.While adding sticker
        //2.On adding cloths and patterns
        int lastEncouragement;
        public void PlayRandomEncouragementVO_NonFrequent()
        {
            if (lastEncouragement <= 0)
            {
                lastEncouragement = Random.Range(1, 4);

                VO_Enum voToPlay = Get_Random_Encouragement_VO();
                int randomIndex = Get_Random_VoiceOver_Index(voToPlay);
                Play_VoiceOver(voToPlay, randomIndex);

            }
            else
            {
                lastEncouragement--;
            }
        }


        VO_Enum[] voEnums = { VO_Enum.SoPretty, VO_Enum.Nice, VO_Enum.Amazing };
        int lastVoEnum = -1;

        public VO_Enum Get_Random_Encouragement_VO()
        {
            List<int> possibleIndexes = new List<int>();
            possibleIndexes.Clear();
            for (int i = 0; i < voEnums.Length; i++)
            {
                if (i != lastVoEnum)
                {
                    possibleIndexes.Add(i);
                }
            }

            int randomIndex = UnityEngine.Random.Range(0, possibleIndexes.Count);
            lastVoEnum = possibleIndexes[randomIndex];
            return voEnums[lastVoEnum];
        }






        // int lastPriority = 0;
        // public void Play_VoiceOver(VO_Enum voType, int priority = 0)
        // {
        //     //check if audiosource is still playing 
        //     if (audioSource.isPlaying && lastPriority > priority)
        //     {
        //         print("AudioSource is already playing a voiceover with equal or higher priority. Skipping: " + voType);
        //         return;
        //     }
        //     else if (audioSource.isPlaying && lastPriority < priority)
        //     {
        //         print("Stopping current voiceover to play: " + voType);
        //         audioSource.Stop(); // Stop the current voiceover if it's playing
        //     }
        //     // if (voType == VO_Enum.dress_btn_callout || voType == VO_Enum.bag_btn_callout) return;//Temp

        //     if (voiceClips.ContainsKey(voType) && voiceClips[voType].Length > 0)
        //     {
        //         print("Playing VO: " + voType);


        //         AudioClip[] clips = voiceClips[voType];
        //         AudioClip clipToPlay = clips[Random.Range(0, clips.Length)];
        //         audioSource.clip = clipToPlay;
        //         audioSource.Play();
        //     }
        //     else
        //     {
        //         print("No VO clips found for: " + voType);
        //     }
        //     lastPriority = priority;
        // }




        #region loading bundle testing

        IEnumerator LoadBundlesForTesting()
        {
            //yield return ContentManager.Instance.LoadBundle("citydash", "citydash_" + ThemeManager.GetCurrentTheme(), null);
            yield return ContentManager.Instance.LoadBundle(BFDConstants.gameName.ToLower() + "_free", "bfd_english_audio", BundleLoaded);
            if (!BFDConstants.isFreeUser)
            {
                yield return ContentManager.Instance.LoadBundle(BFDConstants.gameName.ToLower() + "_paid", "bfd_english_audio", null);
            }
            // LoadAll_AudioClips();  //Will load by splash script after bundle is loaded
        }

        private void BundleLoaded(bool obj)
        {
            if (obj)
            {
                print("Bundle loaded successfully in VO Manager.");
                LoadAll_AudioClips();
                //Play_VoiceOver(VO_Enum.Amazing);
            }
            else
            {
                print("Failed to load bundle in VO Manager.");
            }
        }
        #endregion

        #region Loading and Initialization

        public AssetBundle audioBundle; // Must be loaded before use

        public void LoadAll_AudioClips()
        {
            print("LoadAll_AudioClips");
            //print("Loading all audio clips for VO...");
            //1. Get current locale
            BFDConstants.CustomLocale currentLocale = BFDConstants.GetCurrentLanguage();
            //currentLocale = BFDConstants.CustomLocale.English;//Testing

            //2. Load the appropriate asset bundle based on the locale
            if (voiceBundleDictionary.ContainsKey(currentLocale))
            {
                if (PBAssetBundleManager._Instance == null)
                {
                    Debug.LogError("PBAssetBundleManager instance is null.");
                    return;
                }

                if (PBAssetBundleManager._Instance.IsAssetBundleLoaded(BFDConstants.gameName, voiceBundleDictionary[currentLocale]))
                {
                    print("LoadAll_AudioClips" + voiceBundleDictionary[currentLocale]);

                    audioBundle = PBAssetBundleManager._Instance.GetBundleFromLoadedList(BFDConstants.gameName, voiceBundleDictionary[currentLocale]);
                }
                else
                {
                    if (PBAssetBundleManager._Instance.IsAssetBundleLoaded(BFDConstants.gameName, voiceBundleDictionary[BFDConstants.CustomLocale.English]))
                    {
                        print("LoadAll_AudioClips Fallback english" + voiceBundleDictionary[BFDConstants.CustomLocale.English]);

                        audioBundle = PBAssetBundleManager._Instance.GetBundleFromLoadedList(BFDConstants.gameName, voiceBundleDictionary[BFDConstants.CustomLocale.English]);
                    }
                    else
                    {
                        print("LoadAll_AudioClips null");

                        return;
                    }
                }
            }
            else
            {
                Debug.LogError("No voice bundle found for locale: " + currentLocale);
                return;
            }

            //3. Load all audio clips from the bundle
            int totalClips = VO_Enum.GetValues(typeof(VO_Enum)).Length;

            for (int i = 0; i < totalClips; i++)
            {
                VO_Enum voType = (VO_Enum)i;
                string baseName = voType.ToString().ToLower(); // Convert to lowercase for matching

                // Load all variants of the voice over
                List<AudioClip> clips = LoadVoiceOverVariants(baseName);

                if (clips.Count > 0)
                {
                    if (!voiceClips.ContainsKey(voType))
                    {
                        voiceClips.Add(voType, clips.ToArray());
                    }
                    else
                    {
                        voiceClips[voType] = clips.ToArray(); // Update if already exists
                    }
                }
                else
                {
                    Debug.LogWarning("No audio clips found for: " + baseName);
                }
            }
        }

        /// <summary>
        /// In this bundle is assumed to be loaded already, weather english or any other language
        /// it just search for perticular VO , like awesome, amazing etc and load all variants of it.
        /// Like in a game there are mulitple type of "Awesome" VO, so all will be loaded and stored in dictionary against that VO_Enum
        /// </summary>
        /// <param name="baseName"></param>
        /// base name for example will be "awesome" , "amazing" etc
        /// <returns></returns>

        List<AudioClip> LoadVoiceOverVariants(string baseName)
        {
            List<AudioClip> matchingClips = new();

            // Get all asset names from the bundle
            string[] allAssetNames = audioBundle.GetAllAssetNames();

            foreach (var assetName in allAssetNames)
            {
                // Check if asset name contains the base name
                if (assetName.Contains(baseName.ToLower())) // AssetBundle names are lowercase
                {
                    AudioClip clip = audioBundle.LoadAsset<AudioClip>(assetName);
                    if (clip != null)
                    {
                        matchingClips.Add(clip);
                    }
                }
            }
            return matchingClips;
        }
        #endregion
    }
}