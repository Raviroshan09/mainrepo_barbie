using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using pblib;
using AYellowpaper.SerializedCollections;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace pblib
{
	public delegate void BundleLoadCompleteCallback(AssetBundle bundle);

	public class BundleManager : MonoBehaviour
	{
		private static BundleManager instance = null;
		public static BundleManager Instance
		{
			get => instance;
		}

		public SerializedDictionary<string,CDNSettings> gameCDNSettings;

		[SerializeField]
		private SerializedDictionary<string, BundleInfo> bundles = new SerializedDictionary<string, BundleInfo>();

		private string gameName = "";
		public string GameName {
			get => gameName;
			set {
				gameName = value;
			}
		}

		[SerializeField]
		private SerializedDictionary<string, AssetBundle> loadedBundles = new SerializedDictionary<string, AssetBundle>();

		void Awake()
		{
			if (instance is null) {
				instance = this;
				DontDestroyOnLoad(gameObject);
			} else {
				DestroyImmediate(gameObject);
			}
		}

#if UNITY_EDITOR
	public void OnRefreshButtonClick() {
		bundles.Clear();
		string[] guids = AssetDatabase.FindAssets("t:BundleInfo");
		foreach (string guid in guids)
		{
			string assetPath = AssetDatabase.GUIDToAssetPath(guid);
			Debug.Log($"[BundleManager::OnRefreshButtonClick] Found BundleInfo at path : {assetPath}"); // Example: Access the name of the BundleInfo
			BundleInfo bundleInfo = AssetDatabase.LoadAssetAtPath<BundleInfo>(assetPath);
			AddBundleInfo(bundleInfo);
		}
			// bundles.OnBeforeSerialize();
		Debug.Log($"[BundleManager::OnRefreshButtonClick] Added {bundles.Count} in the list"); // Example: Access the name of the BundleInfo
	}
#endif

		public void AddBundleInfo(BundleInfo info)
		{
			if (!bundles.ContainsKey(info.Name))
			{
				bundles[info.Name] = info;
				// bundles.Add(info.Name, info);
			}
			else
			{
				Debug.LogError($"[BundleManager::AddBundleInfo] bundle info already exist : {info.Name}");
			}
		}

		public BundleInfo GetBundleInfo(string bundleName) {
			return bundles[bundleName];
		}

		public CDNSettings GetCDNSettings() {
			if (gameCDNSettings.ContainsKey(gameName))
				return gameCDNSettings[gameName];
			return null;
		}

		public void LoadBundle(string bundleName, BundleLoadCompleteCallback callback ) {
			if(!bundles.ContainsKey(bundleName)) {
				Debug.Log($"[BundleManager::LoadBundle] {bundleName} not found");
				callback(null);
				return;
			}
			BundleInfo info = bundles[bundleName];
			if(info.Type == BundleInfo.BundleType.Bundled) {
				StartCoroutine(LoadBundleInternal(info,callback));
			} else {
				IsBundleDownloaded(info.Name, (tag, isAvailable) => {
					if (isAvailable) {
						if ((info.Type == BundleInfo.BundleType.ODR && info.ODRTag == tag) || // iOS: Check if ODR matches tag
							(info.Type == BundleInfo.BundleType.PAD && info.PADTag == tag) || // Google : Check if PAD matches tag
							(info.Type == BundleInfo.BundleType.CDN && info.Name == tag)) {   // CDN : Check if bundle name matches tag
								StartCoroutine(LoadBundleInternal(info,callback));
						}
					}
				});
			}
		}

		IEnumerator LoadBundleInternal(BundleInfo info, BundleLoadCompleteCallback callback) {
			if(loadedBundles.ContainsKey($"{gameName}_{info.Name}")) {
				callback(loadedBundles[$"{gameName}_{info.Name}"]);
				yield break;
			}
			string path = "";
			if (info.Type == BundleInfo.BundleType.Bundled) {
				path = $"{Application.streamingAssetsPath}/{info.StreamingAssetsSubFolder}/{Platform}/{info.Name}";
			} else if(info.Type == BundleInfo.BundleType.CDN) {
				path = $"{Application.persistentDataPath}/{info.StreamingAssetsSubFolder}/{Platform}/{info.Name}";
			} else if(info.Type == BundleInfo.BundleType.ODR) {
				path = $"res://{info.Name}";
			}

			// Load Asset bundle from path
			AssetBundleCreateRequest bundleRequest = AssetBundle.LoadFromFileAsync(path);
			yield return bundleRequest;

			// Add asset bundle to loadedBundles list of current active game
			loadedBundles[$"{gameName}_{info.Name}"] = bundleRequest.assetBundle;
			callback(bundleRequest.assetBundle);
		}

		public void LoadBundles(List<string> bundles) {
			for(int i = 0; i < bundles.Count; ++i) {
				LoadBundle(bundles[i], (available) => { });
			}
		}

		public void IsBundleDownloaded(string bundleName,ResourceAvailableCallback result) {
			if(!bundles.ContainsKey(bundleName)) {
				result(bundleName,false);
			}
			BundleInfo bundleInfo = bundles[bundleName];
			if(bundleInfo.Type == BundleInfo.BundleType.Bundled) {
				result(bundleName,true);
			} else if(bundleInfo.Type == BundleInfo.BundleType.CDN) {
				DownloadManager.Instance.CheckIfResourcesAvailable(bundleInfo,result);
			}
		}

		public void UnloadAssetBundleForCurrentGame() {
			UnloadAssetBundleForGame(gameName);
		}

		public void UnloadAssetBundleForGame(string gameName) {
			List<string> keysToRemove = new List<string>();
			foreach (string key in loadedBundles.Keys)
			{
				if (key.StartsWith(gameName))
				{
					loadedBundles[key].Unload(false);
					keysToRemove.Add(key);
				}
			}

			Debug.Log($"{keysToRemove.Count} bundles unloaded for game : {gameName}");
			foreach (var key in keysToRemove)
				loadedBundles.Remove(key);
		}

		public string Platform {
			get {
#if UNITY_IOS
				return "iOS";
#else
				return "Android";
#endif
			}
		}
	}
}
