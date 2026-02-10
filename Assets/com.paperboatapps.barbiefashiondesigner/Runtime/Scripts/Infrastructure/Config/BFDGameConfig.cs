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
        public BFDTimingConfig Timing { get; private set; }
        public BFDGameplayConfig Gameplay { get; private set; }

        public BFDGameConfig()
        {
            Timing = LoadConfig<BFDTimingConfig>("bfd_timing_config.json") ?? new BFDTimingConfig();
            Gameplay = LoadConfig<BFDGameplayConfig>("bfd_gameplay_config.json") ?? new BFDGameplayConfig();
        }

        private T LoadConfig<T>(string fileName) where T : class
        {
            string path = Path.Combine(Application.streamingAssetsPath, fileName);
            if (!File.Exists(path))
            {
                Debug.Log($"[BFDGameConfig] Config file not found: {path}. Using defaults.");
                return null;
            }

            try
            {
                string json = File.ReadAllText(path);
                return JsonUtility.FromJson<T>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[BFDGameConfig] Failed to load config {fileName}: {e.Message}");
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
