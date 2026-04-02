using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ContentDelivery
{
    /// <summary>
    /// Stores metadata about asset bundles.
    /// </summary>
    [CreateAssetMenu(fileName = "ContentInfo", menuName = "ContentInfo/Create")]
    public class ContentInfo : ScriptableObject
    {
        /// <summary>
        /// Gets or sets the name of the content.
        /// </summary>
        [SerializeField] private string contentName;
        public string ContentName
        {
            get => contentName;
            set => contentName = value;
        }

        /// <summary>
        /// Gets or sets the version of the content.
        /// </summary>
        [SerializeField] private string version;
        public string Version { get => version; set => version = value; }

        /// <summary>
        /// Gets or sets the subfolder path within the StreamingAssets directory where the bundle is located.
        /// </summary>
        [SerializeField] private string gameName;
        public string GameName { get => gameName; set => gameName = value; }


        /// <summary>
        /// Struct defining the configuration for a bundle.
        /// </summary>
        [Serializable]
        public struct ContentConfig
        {
            public ContentDeliveryType DeliveryType;
            public string Tag;
        }

        public enum ContentDeliveryType
        {
            Bundled,
            ODR,
            PADBundled,
            PADDownloadable,
            CDN
        }


        [SerializeField] private ContentConfig iOSConfig;
        [SerializeField] private ContentConfig googleConfig;
        [SerializeField] private ContentConfig amazonConfig;

        public ContentConfig GetConfig()
        {
#if !KIDDOPIA
			ContentConfig defaultConfig = new ContentConfig { DeliveryType = ContentDeliveryType.Bundled, Tag = "" };
			return defaultConfig;
#else
#if UNITY_IOS
            return iOSConfig;
#elif UNITY_ANDROID
            string bundleId = Application.identifier;
            if (bundleId != null && bundleId.Contains("amazon"))
            {
                return amazonConfig;
            }
            else
            {
                return googleConfig;
            }
#else
            throw new PlatformNotSupportedException("This platform is not supported.");
#endif
#endif
        }

		#if UNITY_EDITOR
		public ContentConfig GetConfigForPlatform( string platform)
        {
			if(platform == "iOS")
            	return iOSConfig;
			else //if(platform == "Android")
                return googleConfig;
        }
		#endif

        public enum BundleLoadMode {
            DontLoad,        // Don't load the bundle
            LoadAndWait,     // Load synchronously; the system waits until the bundle is fully loaded before proceeding
            LoadAsync,       // Load asynchronously; the system continues while the bundle loads on a separate thread
        }

        [Serializable]
        public struct AssetBundleInfo {
            public string bundleName;
            public BundleLoadMode loadMode;
        }

        public List<AssetBundleInfo> bundleInfos = new();

        public List<AssetBundleInfo> GetBundlesForLoadMode(BundleLoadMode loadMode) {
            List<AssetBundleInfo> bundles = bundleInfos.FindAll(bundleInfo => bundleInfo.loadMode == loadMode);
            return bundles;
        }

        public bool ContainsBundle(string bundleName) {
            return bundleInfos.Exists(bundleInfo => bundleInfo.bundleName == bundleName);
        }

        public void AddBundle(string bundleName, BundleLoadMode loadMode) {
            if(!ContainsBundle(bundleName)) {
                bundleInfos.Add(new AssetBundleInfo { bundleName = bundleName, loadMode = loadMode });
            }
        }

		public int BundlesCount() {
			return bundleInfos.Count;
		}
    }
}