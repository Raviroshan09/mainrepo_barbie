using System;
using System.IO;
using UnityEngine;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Loads and provides externalized game configuration from JSON files
    /// in StreamingAssets. Loaded once at startup, cached for the session.
    ///
    /// Config files:
    ///   StreamingAssets/bfd_timing_config.json  — delays, durations
    ///   StreamingAssets/bfd_gameplay_config.json — probabilities, pool sizes, counts
    /// </summary>
    public class BFDGameConfig
    {
        private static BFDGameConfig _instance;
        public static BFDGameConfig Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new BFDGameConfig();
                }
                return _instance;
            }
        }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance()
        {
            _instance = null;
        }

        public BFDTimingConfig Timing { get; private set; }
        public BFDGameplayConfig Gameplay { get; private set; }

        public BFDGameConfig()
        {
            Timing = LoadConfig<BFDTimingConfig>("bfd_timing_config.json") ?? new BFDTimingConfig();
            Gameplay = LoadConfig<BFDGameplayConfig>("bfd_gameplay_config.json") ?? new BFDGameplayConfig();
        }

        private T LoadConfig<T>(string fileName) where T : class
        {
            string json = null;

            // Try StreamingAssets first (works in Editor and standalone builds)
            string path = Path.Combine(Application.streamingAssetsPath, fileName);
            if (!path.Contains("://") && File.Exists(path))
            {
                try
                {
                    json = File.ReadAllText(path);
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[BFDGameConfig] StreamingAssets read failed for {fileName}: {e.Message}");
                }
            }

            // Fallback to Resources (works on Android where StreamingAssets are inside APK)
            if (json == null)
            {
                string resourceName = Path.GetFileNameWithoutExtension(fileName);
                TextAsset textAsset = Resources.Load<TextAsset>(resourceName);
                if (textAsset != null)
                {
                    json = textAsset.text;
                    Resources.UnloadAsset(textAsset);
                }
            }

            if (json == null)
            {
                Debug.Log($"[BFDGameConfig] Config file not found: {fileName}. Using defaults.");
                return null;
            }

            try
            {
                return JsonUtility.FromJson<T>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[BFDGameConfig] Failed to parse config {fileName}: {e.Message}");
                return null;
            }
        }
    }

    [Serializable]
    public class BFDTimingConfig
    {
        public float curtainCloseDelay = 0.7f;
        public float screenBlockerWait = 0.2f;
        public float cameraZoomDuration = 0.5f;
        public float selectionAnimWait = 1.5f;
        public float buttonAnimDelay = 0.2f;
        public float tutorialShowDelay = 0.5f;
        public float tutorialPatternWait = 0.75f;
        public float curtainOpenDelay = 0.2f;
        public float popupBarbieDelay = 0.5f;
        public float colorPelletTutorialWait = 0.5f;
        public float clickPictureMinTime = 0.6f;
        public float flashWait = 0.1f;
        public float dontForgetSaveWait = 7.0f;
        public float playClickAfterWait = 5.0f;
        public float randomOutfitFlagReset = 0.5f;
        public float scrollAnimDelay = 0.05f;
        public float idleAnimOffset = 0.1f;
        public float exitGameCurtainWait = 0.5f;
        public float ethnicitySelectWait = 0.7f;
        public float bodyTypeSelectAnimWait = 1.5f;
        public float timeSinceLevelLoadGuard = 0.5f;
    }

    [Serializable]
    public class BFDGameplayConfig
    {
        public RandomOutfitConfig randomOutfit = new RandomOutfitConfig();
        public UIPoolConfig uiPools = new UIPoolConfig();
        public StickerConfig stickers = new StickerConfig();
        public ScrapbookConfig scrapbook = new ScrapbookConfig();
    }

    [Serializable]
    public class RandomOutfitConfig
    {
        public float hatChance = 0.8f;
        public float glassesChance = 0.8f;
        public float jacketChance = 0.6f;
        public float themeMixChance = 0.4f;
    }

    [Serializable]
    public class UIPoolConfig
    {
        public int patternButtons = 10;
        public int clothButtons = 10;
    }

    [Serializable]
    public class StickerConfig
    {
        public int freeCount = 2;
    }

    [Serializable]
    public class ScrapbookConfig
    {
        public int initialPictureCount = 10;
        public int dottedBoxCount = 10;
    }
}
