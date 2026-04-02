using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using System.IO.Compression;
using SimpleDiskUtils;
using pingak9;
using UnityEditor;

/// <summary>
/// PBAssetBundle namespace to handle the Asset Bundle related operation.
/// </summary>
namespace pblib
{
	public delegate void OnBundleLoadCompleteCallback(bool status);
	public delegate void OnAssetLoadCompleteCallback(object assetObj);
	/// <summary>
	/// Asset Bundle Manager class.
	/// </summary>
	public class PBAssetBundleManager : MonoBehaviour
	{
		#region Singleton
		/// <summary>
		/// Static Member variable for PBAssetBundleManager.
		/// </summary>
		private static PBAssetBundleManager _Manager;
		/// <summary>
		/// Getter Method to access the PBAssetBundle instance.
		/// </summary>
		public static PBAssetBundleManager _Instance
		{
			get
			{
				return _Manager;
			}
		}
		#endregion

		#region Feature Implementation
		Dictionary<string, AssetBundle> loadedBundleList;
		AssetBundleCreateRequest bundleReq;

		private void Awake()
		{
			if (_Manager == null)
			{
				DontDestroyOnLoad(this);
				_Manager = this;

				loadedBundleList = new Dictionary<string, AssetBundle>();
			}
			else
			{
				Destroy(gameObject);
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="gameName"></param>
		/// <param name="bundleName"></param>
		/// <returns></returns>
		public bool IsAssetBundleLoaded(string gameName, string bundleName)
		{
			return loadedBundleList.ContainsKey(gameName + "_" + bundleName);
		}

		public void UnloadAssetBundle(string gameName, string bundleName, bool unloadAllLoadedObjects = true)
		{
			bundleName = bundleName.ToLower();
			string key = gameName + "_" + bundleName;
			if (loadedBundleList.ContainsKey(key))
			{
				loadedBundleList[key].Unload(unloadAllLoadedObjects);
				loadedBundleList.Remove(key);
				Debug.Log($"[PBAssetBundleManager::UnloadAssetBundle] {bundleName} bundle unloaded for game {gameName}");
			}
			Resources.UnloadUnusedAssets();
		}

		public AssetBundle GetBundleFromLoadedList(string gameName, string bundleName)
		{
			if (IsAssetBundleLoaded(gameName, bundleName))
			{
				return loadedBundleList[gameName + "_" + bundleName];
			}
			return null;
		}


		/// <summary>
		/// Remove the particular set of bundle
		/// </summary>
		/// <param name="game"></param>
		public void UnloadAllBundlesForGame(string game)
		{
			List<string> keysToRemove = new List<string>();
			foreach (string key in loadedBundleList.Keys)
			{
				if (key.StartsWith(game))
				{
					loadedBundleList[key].Unload(false);
					keysToRemove.Add(key);
				}
			}

			Debug.Log($"{keysToRemove.Count} bundles unloaded for game : {game}");
			foreach (var key in keysToRemove)
				loadedBundleList.Remove(key);
		}

		void AddBundleToList(string gameName, string key, AssetBundle bundle)
		{
			loadedBundleList.Add(key, bundle);
		}

		public IEnumerator LoadBundleFromStreamingAsset(string gameName, string packName, string path, OnBundleLoadCompleteCallback callback)
		{
			packName = packName.ToLower();
			string bundlePath = Application.streamingAssetsPath + "/" + gameName + "/" + path;
			Debug.Log(bundlePath);
			bundleReq = AssetBundle.LoadFromFileAsync(bundlePath);
			yield return bundleReq;
			AddBundleToList(gameName, gameName + "_" + packName, bundleReq.assetBundle);
			if (bundleReq.assetBundle != null)
				callback(true);
			else
				callback(false);
		}

		public IEnumerator LoadBundleFromStreamingAsset(string gameName, string packName, OnBundleLoadCompleteCallback callback)
		{
			packName = packName.ToLower();
			string platformName = "Android";
#if UNITY_IOS
			platformName = "iOS";
#endif
			string bundlePath = Application.streamingAssetsPath + "/" + gameName + "/" + platformName + "/" + packName;
			Debug.Log($"[PBAssetBundleManager::LoadBundleFromStreamingAsset] bundlePath : {bundlePath}");
			bundleReq = AssetBundle.LoadFromFileAsync(bundlePath);
			yield return bundleReq;
			AddBundleToList(gameName, gameName + "_" + packName, bundleReq.assetBundle);
			if (bundleReq.assetBundle != null)
				callback(true);
			else
				callback(false);
		}

		public IEnumerator LoadBundleFromPath(string basePath, string gameName, string packName, string path, OnBundleLoadCompleteCallback callback)
		{
			string bundlePath = basePath + "/" + gameName + "/" + path;
			Debug.Log(bundlePath);
			bundleReq = AssetBundle.LoadFromFileAsync(bundlePath);
			yield return bundleReq;
			AddBundleToList(gameName, gameName + "_" + packName, bundleReq.assetBundle);
			if (bundleReq.assetBundle != null)
				callback(true);
			else
				callback(false);
		}

		public IEnumerator LoadBundleFromPath(string path, string gameName, string packName, OnBundleLoadCompleteCallback callback)
		{
			string platformName = "Android";
#if UNITY_IOS
			platformName = "iOS";
#endif
			string bundlePath = path + "/" + gameName + "/" + platformName + "/" + packName;
			PBLogger.log($"[PBAssetBundleManager::LoadBundleFromPath] path : {bundlePath}");
			bundleReq = AssetBundle.LoadFromFileAsync(bundlePath);
			yield return bundleReq;
			AddBundleToList(gameName, gameName + "_" + packName, bundleReq.assetBundle);
			if (bundleReq.assetBundle != null)
				callback(true);
			else
				callback(false);
		}

		public IEnumerator LoadBundleFromWWW(string path, string gameName, string packName, OnBundleLoadCompleteCallback callback)
		{
			string platformName = "Android";
#if UNITY_IOS
			platformName = "iOS";
#endif
			string bundlePath = path + "/" + gameName + "/" + platformName + "/" + packName;
			PBLogger.log($"[PBAssetBundleManager::LoadBundleFromWWW] path : {bundlePath}");
			WWW wWW = new WWW(bundlePath);
			yield return wWW;
			if (wWW.error is null)
			{
				AddBundleToList(gameName, gameName + "_" + packName, wWW.assetBundle);
				callback(true);
			}
			else
			{
				PBLogger.log($"[PBAssetBundleManager::LoadBundleFromWWW] failed to load bundle error : {wWW.error}");
				callback(false);
			}
		}

		public IEnumerator LoadBundleFromAndroidAssets(string gameName, string packName, OnBundleLoadCompleteCallback callback)
		{
			string platformName = "Android";
			string bundlePath = gameName + "/" + platformName + "/" + packName;
			PBLogger.log($"[PBAssetBundleManager::LoadBundleFromAndroidAssets] path : {bundlePath}");
			byte[] assetData = UnityActivity.ReadAssetPackFile(bundlePath);
			if (assetData is null)
			{
				PBLogger.log($"[PBAssetBundleManager::LoadBundleFromAndroidAssets] assetData is null");
				callback(false);
				yield break;
			}
			bundleReq = AssetBundle.LoadFromMemoryAsync(assetData);
			yield return bundleReq;
			if (bundleReq.assetBundle != null)
			{
				AddBundleToList(gameName, gameName + "_" + packName, bundleReq.assetBundle);
				callback(true);
			}
			else
				callback(false);
		}

#if UNITY_IOS
		public IEnumerator LoadBundleFromODR(string gameName, string packName, string bundleName, OnBundleLoadCompleteCallback callback) {
			bundleName = bundleName.ToLower();
			Debug.Log(bundleName);
			bundleReq = AssetBundle.LoadFromFileAsync("res://" + bundleName);
			yield return bundleReq;
			AddBundleToList(gameName, gameName + "_" + packName, bundleReq.assetBundle);
			if (bundleReq.assetBundle != null)
				callback(true);
			else
				callback(false);
		}

		public IEnumerator LoadBundleFromODR(string gameName, string packName, OnBundleLoadCompleteCallback callback) {
			Debug.Log(packName);
			bundleReq = AssetBundle.LoadFromFileAsync("res://" + packName);
			yield return bundleReq;
			if (bundleReq.assetBundle != null) {
				AddBundleToList(gameName, gameName + "_" + packName, bundleReq.assetBundle);
				callback(true);
			} else
				callback(false);
		}
#endif

#if UNITY_ANDROID
		public IEnumerator LoadBundleFromPAD(string gameName, string padTag, string bundleName, OnBundleLoadCompleteCallback callback) {
			string platformName = "Android";
#if UNITY_IOS
			platformName = "iOS";
#endif
			string filePath = $"{PBODRManager.Instance.GetResourcesPath(padTag)}/{gameName}/{platformName}/{bundleName}";
			PBLogger.log($"[PBAssetBundleManager::LoadBundleFromPAD] gameName : {gameName} bundleName : {bundleName} path : {filePath}");
			bundleReq = AssetBundle.LoadFromFileAsync(filePath);
			yield return bundleReq;
			if (bundleReq.assetBundle != null) {
				AddBundleToList(gameName, gameName + "_" + bundleName, bundleReq.assetBundle);
				callback(true);
			} else
				callback(false);
		}
#endif
		/// <summary>
		/// OnBundleLoadCompleteCallback callback. this method is used for kiddopia lite.
		/// </summary>
		/// <param name="absolutePath">Direct path of the bundle</param>
		/// <param name="gameName">Game Name</param>
		/// <param name="bundleName">Bundle name</param>
		/// <param name="callback">callback on status of bundle loading</param>
		/// <returns></returns>
		public IEnumerator LoadBundleFromAbsolutePath(string absolutePath, string gameName, string bundleName, OnBundleLoadCompleteCallback callback)
		{
			var bundleReq = AssetBundle.LoadFromFileAsync(absolutePath);
			yield return bundleReq;
			if (bundleReq.assetBundle != null)
			{
				AddBundleToList(gameName, gameName + "_" + bundleName, bundleReq.assetBundle);
				callback(true);
			}
			else
				callback(false);

		}

		public IEnumerator LoadBundlesForGame(string game, AssetBundlesInfo.BundleInfo[] bundleInfos)
		{
			if (bundleInfos is null || bundleInfos.Length <= 0)
			{
				Debug.LogError($"[PBAssetBundleManager::LoadBundlesForGame] Empty bundle info or null");
				yield break;
			}
			Debug.Log($"[PBAssetBundleManager::LoadBundlesForGame] Loading bundles for {game}");
			for (int i = 0; i < bundleInfos.Length; ++i)
			{
				AssetBundlesInfo.BundleInfo bundleInfo = bundleInfos[i];
				if (!IsAssetBundleLoaded(game, bundleInfo.assetBundleName))
				{
					if (bundleInfo.isBundled || DeviceInfo.IsAppleAppStore())
					{
						// Load bundle from StreamingAssets
						yield return LoadBundleFromStreamingAsset(game, bundleInfo.assetBundleName, (success) =>
						{
							Debug.Log($"[PBAssetBundleManager::LoadBundlesForGame] {bundleInfo.assetBundleName} status : {success}");
						});
					}
					else
					{
#if UNITY_EDITOR
						string editorPath = string.IsNullOrEmpty(bundleInfo.editorPath) ? game : bundleInfo.editorPath;
						string filePath = $"{Application.dataPath}/ODR/{editorPath}/{EditorUserBuildSettings.activeBuildTarget}/{bundleInfo.assetBundleName}";
						Debug.Log($"[PBAssetBundleManager::LoadBundlesForGame] filePath : {filePath}");
						yield return LoadBundleFromAbsolutePath(filePath, game, bundleInfo.assetBundleName, (success) => {
							Debug.Log($"[PBAssetBundleManager::LoadBundlesForGame] {bundleInfo.assetBundleName} status : {success}");
						});
#elif USE_IOS_ODR
						yield return LoadBundleFromODR(game,bundleInfo.assetBundleName,(success) => {
							Debug.Log($"[PBAssetBundleManager::LoadBundlesForGame] {bundleInfo.assetBundleName} status : {success}");
						});
#else
#if USE_GOOGLE_PAD
						yield return LoadBundleFromPAD(game, bundleInfo.padTag, bundleInfo.assetBundleName,(success) => {
							Debug.Log($"[PBAssetBundleManager::LoadBundlesForGame] {bundleInfo.assetBundleName} status : {success}");
						});
#endif
#endif
					}
				}
				else
				{
					Debug.Log($"[PBAssetBundleManager::LoadBundlesForGame] bundle {bundleInfo.assetBundleName} already loaded");
				}
			}
			yield return 0;

		}

		public object LoadAsset(string gameName, string bundleName, string assetName)
		{
			bundleName = bundleName.ToLower();
			AssetBundle currentBundle = loadedBundleList[gameName + "_" + bundleName];

			var obj = currentBundle.LoadAsset(assetName);

			if (obj != null)
				return obj;
			else
				return null;
		}

		/// <summary>
		/// Templated Load asset method.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="gameName"></param>
		/// <param name="bundleName"></param>
		/// <param name="assetName"></param>
		/// <returns></returns>
		public T LoadAsset<T>(string gameName, string bundleName, string assetName) where T : UnityEngine.Object
		{
			bundleName = bundleName.ToLower();
			AssetBundle currentBundle = loadedBundleList[gameName + "_" + bundleName];
			Debug.Log($"[PBAssetBundleManager::LoadAsset] gameName : {gameName} bundleName : {bundleName} assetName : {assetName} exist : {currentBundle.Contains(assetName)}");
			return (currentBundle != null) ? currentBundle.LoadAsset<T>(assetName) : null;
		}

		public IEnumerator LoadAssetAsync(string gameName, string bundleName, string assetName, OnAssetLoadCompleteCallback onAssetLoadCompleteCallback)
		{
			bundleName = bundleName.ToLower();
			AssetBundle currentBundle = loadedBundleList[gameName + "_" + bundleName];

			AssetBundleRequest bundleRequest = currentBundle.LoadAssetAsync(assetName);
			yield return bundleRequest;
			onAssetLoadCompleteCallback(bundleRequest.asset);
		}

		/// <summary>
		///	Returns true if asset bundle contains entry
		/// </summary>
		/// <param name="gameName"> Name of the Game</param>
		/// <param name="bundleName"> Bundle name </param>
		/// <param name="assetName"> Asset path</param>
		/// <returns>true or false</returns> <summary>
		public bool ContainsAsset(string gameName, string bundleName, string assetName)
		{
			bundleName = bundleName.ToLower();
			if (loadedBundleList.ContainsKey(gameName + "_" + bundleName))
			{
				AssetBundle currentBundle = loadedBundleList[gameName + "_" + bundleName];
				if (currentBundle is not null)
				{
					Debug.Log($"[PBAssetBundleManager::ContainsAsset] bundle : {bundleName} {assetName} exist : {currentBundle.Contains(assetName)}");
					return currentBundle.Contains(assetName);
				}
			}
			return false;
		}

		#endregion
	}
}

