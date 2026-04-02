using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace pblib
{
	[System.Serializable]
	[CreateAssetMenu(fileName = "GamesBundlesInfo", menuName = "ScriptableObjects/GamesBundlesInfo", order = 1)]
	public class AssetBundlesInfo : ScriptableObject
	{

		static AssetBundlesInfo assetBundlesInfo = null;
		public static AssetBundlesInfo Instance
		{
			get
			{
				if (!assetBundlesInfo)
				{
					assetBundlesInfo = PBAssetBundleManager._Instance.LoadAsset<AssetBundlesInfo>(KConstants.kBaseAppName, KConstants.kBaseBundleName, "Packages/com.paperboatapps.pblib/Runtime/GameData/GamesBundlesInfo.asset");
				}
				return assetBundlesInfo;
			}
		}
		[Serializable]
		public class BundleInfo
		{
			public string assetBundleName;
			public string editorPath;
			public string odrTag;
			public string padTag;
			public bool isBundled;

			public BundleInfo(string bundleName, string editorPath, string odrTag, string padTag, bool _isBundled)
			{
				this.assetBundleName = bundleName;
				this.editorPath = editorPath;
				this.odrTag = odrTag;
				this.padTag = padTag;
				isBundled = _isBundled;

			}

			public bool IsBundled {
				get {
#if USE_GOOGLE_PAD
				return !string.IsNullOrEmpty(padTag);
#else
				return isBundled;
#endif
				}
			}
		}

		[Serializable]
		public class GameInfo
		{
			public string name;
			public string odrTag;
			public string padTag;
			public BundleInfo[] assetBundleInfos;

			public bool IsDownloadable()
			{
				bool isDownloadable = false;
#if UNITY_EDITOR

				isDownloadable = false;
#elif USE_GOOGLE_PAD
				isDownloadable = !string.IsNullOrEmpty(padTag);
#endif
				return isDownloadable;
			}

			public string DownloadTag()
			{
				string tag = "";
#if UNITY_EDITOR
#elif UNITY_IOS
				tag = odrTag;
#elif UNITY_ANDROID
#if USE_GOOGLE_PAD
				tag = padTag;
#endif
#endif
				return tag;
			}
		}

		[SerializeField]
		GameInfo[] gameInfos;

		public Dictionary<string, GameInfo> gamesBundlesInfo = new();

		public void Awake()
		{
			Debug.Log($"[AssetBundlesInfo::Awake] count : {gameInfos.Length}");
			// Copy all values from gameInfos array to Dictionary for easier and faster access
			for (int i = 0; i < gameInfos.Length; ++i)
			{
				gamesBundlesInfo[gameInfos[i].name] = gameInfos[i];
			}
		}

		public IEnumerator LoadBundles(string game)
		{
			if (!gamesBundlesInfo.ContainsKey(game))
			{
				Debug.Log($"[AssetBundlesInfo::LoadBundles] Error key {game} not found in dictionary.");
				yield break;
			}
			var bundlesInfo = gamesBundlesInfo[game];
			yield return PBAssetBundleManager._Instance.LoadBundlesForGame(game, bundlesInfo.assetBundleInfos);

		}

		public GameInfo BundleInfoForGame(string game)
		{
			if (gamesBundlesInfo is not null && gamesBundlesInfo.ContainsKey(game))
			{
				return gamesBundlesInfo[game];
			}
			return null;
		}
	}
}
