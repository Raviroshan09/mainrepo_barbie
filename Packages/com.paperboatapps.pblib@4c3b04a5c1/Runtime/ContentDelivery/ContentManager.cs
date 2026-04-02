using System.Collections;
using System.Collections.Generic;
using System.IO;
using AYellowpaper.SerializedCollections;
using pblib;
using UnityEngine;
using System.Text;
using System;
using System.Linq;





#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Build;
#endif

namespace ContentDelivery
{
    /// <summary>
    /// Manages the content metadata and provides methods to load content bundles.
    /// Manages the content metadata.
    /// </summary>
    public class ContentManager : MonoBehaviour
    {
        #region Singleton
        public static ContentManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

            if(Application.platform != RuntimePlatform.OSXEditor)
                isEditorMode = false;
        }

        public SerializedDictionary<string, ContentInfo> ContentInfos {
            get => contentInfoCollection?.contentInfos;
        }

        #endregion

        #region Fields
        [SerializeField] private ContentInfoCollection contentInfoCollection; // Link this in the Inspector
        [SerializeField] CDNSettings cdnSettings;
        [SerializeField] private bool isEditorMode = true;
        
        #endregion
        
        public string GetContentPath(string contentName)
        {
            if (ContentInfos.TryGetValue(contentName, out ContentInfo contentInfo))
            {
                var config = contentInfo.GetConfig();
                switch (config.DeliveryType)
                {
                    case ContentInfo.ContentDeliveryType.Bundled:
                        return $"{Application.streamingAssetsPath}/{contentInfo.GameName}";
                    case ContentInfo.ContentDeliveryType.ODR:
                        return $"res://{config.Tag}/";
                    case ContentInfo.ContentDeliveryType.PADDownloadable:
                        return $"pad://{config.Tag}/";
                    case ContentInfo.ContentDeliveryType.CDN:
                        return $"{Application.persistentDataPath}/{contentInfo.GameName}";
                    default:
                        Debug.LogError($"[ContentManager::GetContentPath] Content delivery type not supported: {contentInfo.GetConfig().DeliveryType}");
                    return "";
                }
            }
            else
            {
                Debug.LogError($"[ContentManager::GetContentPath] Content not found: {contentName}");
                return "";
            }
        }

        public void IsContentAvailable(string contentName, System.Action<bool> callback)
        {
            if (ContentInfos.TryGetValue(contentName, out ContentInfo contentInfo))
            {
				if (isEditorMode) {
					callback?.Invoke(true);
				} else {
					var config = contentInfo.GetConfig();
					if (config.DeliveryType == ContentInfo.ContentDeliveryType.Bundled || config.DeliveryType == ContentInfo.ContentDeliveryType.PADBundled) {
						callback?.Invoke(true);
					} else if (config.DeliveryType == ContentInfo.ContentDeliveryType.ODR || config.DeliveryType == ContentInfo.ContentDeliveryType.PADDownloadable) {
						PBODRManager.Instance.CheckIfResourcesAvailable(config.Tag, "", (tag, available) => {
							if (tag == config.Tag) {
								callback?.Invoke(available);
							}
							else {
								Debug.LogError($"[ContentManager::IsContentAvailable] Resources not available or tag mismatch for: {config.Tag}");
								callback?.Invoke(false);
							}
						});
					} else if (config.DeliveryType == ContentInfo.ContentDeliveryType.CDN) {
						callback?.Invoke(ContentDownloader.Instance.IsDownloaded(contentInfo));
					} else {
						Debug.LogError($"[ContentManager::IsContentAvailable] Content delivery type not supported: {contentInfo.GetConfig().DeliveryType}");
						callback?.Invoke(false);
					}
				}
            }
            else {
                Debug.LogError($"[ContentManager::IsContentAvailable] Content entry not found : {contentName}");
                callback?.Invoke(false);
            }
        }

        public IEnumerator LoadBundlesForContent(string contentName) {
            if (ContentInfos.TryGetValue(contentName, out ContentInfo contentInfo)) {
                Debug.Log($"[ContentManager::LoadBundlesForContent] Loading required bundles for content: {contentName}");
                List<ContentInfo.AssetBundleInfo> loadAndWaitBundles = contentInfo.GetBundlesForLoadMode(ContentInfo.BundleLoadMode.LoadAndWait);
                for(int i = 0; i < loadAndWaitBundles.Count; i++) {
                    yield return LoadBundle(contentName, loadAndWaitBundles[i].bundleName, null);
                }
                Debug.Log($"[ContentManager::LoadBundlesForContent] Loading async bundles for content: {contentName}");
                List<ContentInfo.AssetBundleInfo> loadAsyncBundles = contentInfo.GetBundlesForLoadMode(ContentInfo.BundleLoadMode.LoadAsync);
                for(int i = 0; i < loadAsyncBundles.Count; i++) {
                    StartCoroutine(LoadBundle(contentName, loadAsyncBundles[i].bundleName, null));
                }
            }
        }

        public IEnumerator LoadBundle(string contentName, string bundleName, System.Action<bool> callback) {
            if (ContentInfos.TryGetValue(contentName, out ContentInfo contentInfo)) {
				if (PBAssetBundleManager._Instance.IsAssetBundleLoaded(contentInfo.GameName, bundleName)) {
					callback?.Invoke(true);
					yield break;
				}

                var config = contentInfo.GetConfig();
                string platform = "iOS";
#if UNITY_ANDROID
                platform = "Android";
#endif
                string path = "";

                if(isEditorMode) {
#if UNITY_EDITOR
                    string contentInfoPath = AssetDatabase.GetAssetPath(contentInfo);
					contentInfoPath = Path.GetDirectoryName(contentInfoPath);
					path = $"{contentInfoPath}/{contentInfo.GameName}/{platform}/{bundleName}";
#endif
                }
                else {
                    if (config.DeliveryType == ContentInfo.ContentDeliveryType.Bundled ||
                        config.DeliveryType == ContentInfo.ContentDeliveryType.ODR ||
                        config.DeliveryType == ContentInfo.ContentDeliveryType.PADBundled ||
                        config.DeliveryType == ContentInfo.ContentDeliveryType.PADDownloadable) {
                            // For Bundled/ODR/PAD, load from ContentDelivery folder
                            if(Application.platform == RuntimePlatform.OSXEditor) {
#if UNITY_EDITOR
								string contentInfoPath = AssetDatabase.GetAssetPath(contentInfo);
                                contentInfoPath = Path.GetDirectoryName(contentInfoPath);
								path = $"{contentInfoPath}/{contentInfo.GameName}/{platform}/{bundleName}";
#endif
                            } else {
                                if (config.DeliveryType == ContentInfo.ContentDeliveryType.Bundled || config.DeliveryType == ContentInfo.ContentDeliveryType.PADBundled) {
                                    path = $"{Application.streamingAssetsPath}/{contentInfo.ContentName}/{contentInfo.GameName}/{platform}/{bundleName}";
                                } else if (config.DeliveryType == ContentInfo.ContentDeliveryType.ODR || config.DeliveryType == ContentInfo.ContentDeliveryType.PADDownloadable) {
#if UNITY_IOS
                                    path = $"res://{bundleName}";
#else
                                    path = $"{PBODRManager.Instance.GetResourcesPath(config.Tag)}/{contentInfo.ContentName}/{contentInfo.GameName}/Android/{bundleName}";
#endif
                                }
                            }
                    } else if (config.DeliveryType == ContentInfo.ContentDeliveryType.CDN) {
                        path = $"{Application.persistentDataPath}/{config.Tag}/{contentInfo.GameName}/{platform}/{bundleName}";
                    } else {
                        Debug.LogError($"[ContentManager::LoadBundle] Content delivery type not supported: {contentInfo.GetConfig().DeliveryType}");
                    }
                }

                bool success = false;
                if(!string.IsNullOrEmpty(path)) {
                    Debug.Log($"[ContentManager::LoadBundle] Loading bundle from path: {path}");
                    // bundle = AssetBundle.LoadFromFile(path);
                    yield return PBAssetBundleManager._Instance.LoadBundleFromAbsolutePath(path,contentInfo.GameName,bundleName, (isSuccess) => {
                        success = isSuccess;
                        Debug.Log($"[ContentManager::LoadBundle] {bundleName} loaded : {success}");
                    });
                }

                callback?.Invoke(success);
            } else {
                Debug.LogError($"[ContentManager::GetContentPath] Content not found: {contentName}");
                callback?.Invoke(false);
            }
        }

        public void DownloadContent(string contentName) {
            if (ContentInfos.TryGetValue(contentName, out ContentInfo contentInfo)) {
                var config = contentInfo.GetConfig();
                if (config.DeliveryType == ContentInfo.ContentDeliveryType.ODR || config.DeliveryType == ContentInfo.ContentDeliveryType.PADDownloadable) {
                    PBODRManager.Instance.StartDownload(config.Tag);
                } else {
                    ContentDownloader.Instance.DownloadFile(contentInfo, cdnSettings);
                }
            } else {
                Debug.LogError($"[ContentManager::DownloadContent] Content entry not found: {contentName}");
            }
        }
 
        public float GetDownloadProgress(string contentName){
            if (ContentInfos.TryGetValue(contentName, out ContentInfo contentInfo)) {
                var config = contentInfo.GetConfig();
                if (config.DeliveryType == ContentInfo.ContentDeliveryType.ODR || config.DeliveryType == ContentInfo.ContentDeliveryType.PADDownloadable) {
                    return PBODRManager.Instance.DownloadProgress(config.Tag);
                } else {
                    return ContentDownloader.Instance.GetDownloadProgress(contentInfo);
                }
            } else {
                Debug.LogError($"[ContentManager::GetDownloadProgress] Content entry not found: {contentName}");
                return -1f;
            }
        }

        public PBODRDownloadStatus GetDownloadStatus(string contentName) {
            if (ContentInfos.TryGetValue(contentName, out ContentInfo contentInfo)) {
                var config = contentInfo.GetConfig();
                if (config.DeliveryType == ContentInfo.ContentDeliveryType.ODR || config.DeliveryType == ContentInfo.ContentDeliveryType.PADDownloadable) {
                    return (PBODRDownloadStatus)PBODRManager.Instance.DownloadStatus(config.Tag);
                } else {
                    return ContentDownloader.Instance.GetDownloadStatus(contentInfo);
                }
            } else {
                Debug.LogError($"[ContentManager::GetDownloadStatus] Content entry not found: {contentName}");
                return PBODRDownloadStatus.UNKNOWN;
            }
        }

		public string GetDownloadError(string contentName) {
			if (ContentInfos.TryGetValue(contentName, out ContentInfo contentInfo)) {
				var config = contentInfo.GetConfig();
				if (config.DeliveryType == ContentInfo.ContentDeliveryType.ODR || config.DeliveryType == ContentInfo.ContentDeliveryType.PADDownloadable) {
					return PBODRManager.Instance.DownloadError(config.Tag);
				} else {
					return "Please re-install the app to fix this issue. If the problem persists, please contact support@kiddopia.com.";
					//ContentDownloader.Instance.GetDownloadError(contentInfo);
				}
			} else {
				Debug.LogError($"[ContentManager::GetDownloadError] Content entry not found: {contentName}");
				return "";
			}
		}

        #if UNITY_EDITOR
        public void GenerateContentInfoZip()
        {
//             string platform = "iOS";
// #if UNITY_ANDROID
//             platform = "Android";
// #endif
//             string contentDeliveryPath = $"{Application.dataPath}/../ContentDelivery/{platform}";
//             if (!System.IO.Directory.Exists(contentDeliveryPath))
//             {
//                 System.IO.Directory.CreateDirectory(contentDeliveryPath);
//             }

//             foreach (var contentInfo in ContentInfos.Values)
//             {
//                 string assetPath = AssetDatabase.GetAssetPath(contentInfo);
//                 string bundlePath = $"{contentDeliveryPath}";
//                 if (!System.IO.Directory.Exists(bundlePath))
//                 {
//                     System.IO.Directory.CreateDirectory(bundlePath);
//                 }
//                 System.IO.File.Copy(assetPath, $"{bundlePath}/{System.IO.Path.GetFileName(assetPath)}", true);
//             }

//             string zipFilePath = $"{contentDeliveryPath}/ContentInfo.zip";
//             using (var zip = new System.IO.Compression.ZipArchive(System.IO.File.Create(zipFilePath), System.IO.Compression.ZipArchiveMode.Create))
//             {
//                 foreach (var contentInfo in ContentInfos.Values)
//                 {
//                     string assetPath = AssetDatabase.GetAssetPath(contentInfo);
//                     var entry = zip.CreateEntry(System.IO.Path.GetFileName(assetPath));
//                     using (var entryStream = entry.Open())
//                     using (var fileStream = System.IO.File.OpenRead(assetPath))
//                     {
//                         fileStream.CopyTo(entryStream);
//                     }
//                 }
//             }
//                 foreach (var contentInfo in ContentInfos.Values)
//                 {
//                     string assetPath = AssetDatabase.GetAssetPath(contentInfo);
//                     zip.AddFile(assetPath, "");
//                 }
//                 zip.Save(zipFilePath);
//             }

//             Debug.Log($"[ContentManager::GenerateContentInfoZip] ContentInfo zip generated at: {zipFilePath}");
        }
        #endif

        #if UNITY_EDITOR
        public class PostBuildProcess : IPostprocessBuildWithReport
        {
            public int callbackOrder => 1;

			public int copyBundledCount = 0;

            public void OnPostprocessBuild(BuildReport report)
            {
                Debug.Log("PostBuildProcess");
				string[] guids = AssetDatabase.FindAssets("t:ContentInfoCollection");
				string assetPath = AssetDatabase.GUIDToAssetPath(guids[0]);
                ContentInfoCollection contentInfoCollection = AssetDatabase.LoadAssetAtPath<ContentInfoCollection>(assetPath);
                string destinationPath = GetPlatformSpecificStreamingAssetsPath(report);
                if (destinationPath != null)
                {
					Debug.Log($"[PostBuildProcess :: OnPostprocessBuild] {contentInfoCollection.contentInfos.Values.Count} contentInfos found ");
                    foreach (var contentInfo in contentInfoCollection.contentInfos.Values)
                    {
						if(contentInfo.BundlesCount() <= 0)
								continue;

                        var config = contentInfo.GetConfig();

                        // Only copy if content delivery type is Bundled
                        if (config.DeliveryType == ContentInfo.ContentDeliveryType.Bundled)
                        {
                            CopyBundledContent(report, contentInfo, destinationPath);
                        } else if (config.DeliveryType == ContentInfo.ContentDeliveryType.PADBundled || config.DeliveryType == ContentInfo.ContentDeliveryType.PADDownloadable) {
                            // Create a PAD module for PADBundled content
                            CreatePADModule(report, contentInfo);
                        } else if(config.DeliveryType == ContentInfo.ContentDeliveryType.CDN) {

						}
                    }
                }
                else
                {
                    Debug.LogError("[PostBuildProcess :: OnPostprocessBuild] Unsupported platform for copying assets.");
                }

				if (report.summary.platform == BuildTarget.Android)
					UpdateAndroidProjectWithPadModules(report, contentInfoCollection);
				Debug.Log($"[PostBuildProcess :: OnPostprocessBuild] Copied {copyBundledCount} bundled assets.");
            }

            private string GetPlatformSpecificStreamingAssetsPath(BuildReport report)
            {
                if (report.summary.platform == BuildTarget.iOS)
                {
                    // iOS: StreamingAssets are placed under the Xcode project's root folder
                    return Path.Combine(report.summary.outputPath, "Data", "Raw");
                }
                else if (report.summary.platform == BuildTarget.Android)
                {
                    // Android: StreamingAssets are located in the `unityLibrary/src/main/assets` folder in Unity 2019+
                    return Path.Combine(report.summary.outputPath, "unityLibrary", "src", "main", "assets");
                }
                return null;
            }

            private void CopyBundledContent(BuildReport report, ContentInfo contentInfo, string destinationPath)
            {
                string platformFolder = report.summary.platform == BuildTarget.iOS ? "iOS" : "Android";
                string skipFolder = report.summary.platform == BuildTarget.iOS ? "Android" : "iOS";

				string contentInfoPath = AssetDatabase.GetAssetPath(contentInfo);
				contentInfoPath = Path.GetDirectoryName(contentInfoPath);
                string sourcePath = Path.Combine(contentInfoPath, contentInfo.GameName, platformFolder);
                string destinationGameFolder = Path.Combine(destinationPath, contentInfo.ContentName, contentInfo.GameName, platformFolder);

                if (Directory.Exists(sourcePath))
                {
                    CleanDestinationDirectory(new DirectoryInfo(destinationGameFolder), new DirectoryInfo(sourcePath));
                    CopyAll(new DirectoryInfo(sourcePath), new DirectoryInfo(destinationGameFolder), skipFolder);
                    Debug.Log($"[PostBuildProcess :: CopyBundledContent] Copied bundled assets for {contentInfo.ContentName} to {destinationGameFolder}");
					copyBundledCount++;
                }
                else
                {
                    Debug.LogError($"[PostBuildProcess :: CopyBundledContent] Source path does not exist for {contentInfo.ContentName}: {sourcePath}");
                }
            }

            private void CreatePADModule(BuildReport report, ContentInfo contentInfo)
            {
                string androidProjectPath = report.summary.outputPath;
                string skipFolder = report.summary.platform == BuildTarget.iOS ? "Android" : "iOS";

                // Define the path for each PAD module based on the content name
                string padModulePath = Path.Combine(androidProjectPath, contentInfo.ContentName);

                // Determine deliveryType based on content configuration
                string deliveryType = contentInfo.GetConfig().DeliveryType == ContentInfo.ContentDeliveryType.PADBundled
                                    ? "install-time"
                                    : "on-demand";

                // Create/Open build.gradle file for the PAD module
                // string buildGradleContent = $@"\napply plugin: 'com.android.asset-pack'\nassetPack {{\n\tpackName = '{contentInfo.ContentName}'\n\tdynamicDelivery {{\n\t\tdeliveryType = 'install-time'\n\t}}\n}}";
                // Prepare the content for build.gradle using StringBuilder
                var buildGradleContent = new StringBuilder();
				buildGradleContent.AppendLine("apply plugin: 'com.android.asset-pack'");
				buildGradleContent.AppendLine("assetPack {");
				buildGradleContent.AppendLine($"\tpackName = '{contentInfo.GetConfig().Tag}'");
				buildGradleContent.AppendLine("\tdynamicDelivery {");
				buildGradleContent.AppendLine($"\t\tdeliveryType = '{deliveryType}'");
				buildGradleContent.AppendLine("\t}");
				buildGradleContent.AppendLine("}");


                Debug.Log($"[PostBuildProcess :: CreatePADModule] buildGradleContent : {buildGradleContent}");

                string gradleFilePath = Path.Combine(padModulePath, "build.gradle");
                if(!Directory.Exists(padModulePath))
                    Directory.CreateDirectory(padModulePath);
                File.WriteAllText(gradleFilePath, buildGradleContent.ToString());

				string contentInfoPath = AssetDatabase.GetAssetPath(contentInfo);
				contentInfoPath = Path.GetDirectoryName(contentInfoPath);
				string sourcePath = $"{contentInfoPath}/{contentInfo.GameName}";

                // Set up the assets folder for the PAD module and copy assets
                string assetsFolderPath = Path.Combine(padModulePath, "src", "main", "assets", contentInfo.ContentName, contentInfo.GameName);
                if(!Directory.Exists(assetsFolderPath))
                    Directory.CreateDirectory(assetsFolderPath);

                // Copy assets using CopyAll
                CopyAll(new DirectoryInfo(sourcePath), new DirectoryInfo(assetsFolderPath),skipFolder);
                
                Debug.Log($"[PostBuildProcess :: CreatePADModule] Created PAD module for {contentInfo.ContentName} at {padModulePath}");
            }

            private void CopyAll(DirectoryInfo source, DirectoryInfo target, string skipFolder = "")
            {
                if (!target.Exists)
                {
                    Debug.Log($"Target directory not found: {target.FullName} creating one");
                    target.Create();
                }
                Debug.Log($"[PostBuildProcess::CopyAll] Copying from {source.FullName} to {target.FullName}");
                foreach (DirectoryInfo dir in source.GetDirectories())
                {
                    if (!dir.Name.StartsWith(".") && dir.Name != skipFolder)
                    {
                        CopyAll(dir, target.CreateSubdirectory(dir.Name));
                    }
                }
                foreach (FileInfo file in source.GetFiles())
                {
                    if (!file.Name.EndsWith(".meta") && !file.Name.StartsWith(".")) // Ignore .meta files and hidden files
                    {
                        string destinationFilePath = Path.Combine(target.FullName, file.Name);

                        // Copy only if file is different or does not exist in the destination
                        if (!File.Exists(destinationFilePath) || !FilesAreEqual(file, new FileInfo(destinationFilePath)))
                        {
                            file.CopyTo(destinationFilePath, true);
                        }
                    }
                }
            }

            private void CleanDestinationDirectory(DirectoryInfo target, DirectoryInfo source)
            {
                Debug.Log($"[PostBuildProcess::CleanDestinationDirectory] Cleaning destination directory: {target.FullName}");
                // Ensure the target directory exists before trying to enumerate files and directories
                if (!target.Exists)
                {
                    Debug.LogWarning($"Target directory not found: {target.FullName}");
                    return;
                }
                foreach (FileInfo file in target.GetFiles())
                {
                    if (!file.Name.EndsWith(".meta") && !file.Name.StartsWith("."))
                    {
                        string sourceFilePath = Path.Combine(source.FullName, file.Name);
                        if (!File.Exists(sourceFilePath) || !FilesAreEqual(new FileInfo(sourceFilePath), file))
                        {
                            file.Delete();
                        }
                    }
                }

                foreach (DirectoryInfo dir in target.GetDirectories())
                {
                    if (!dir.Name.StartsWith("."))
                    {
                        string correspondingSourceDirPath = Path.Combine(source.FullName, dir.Name);
                        if (!Directory.Exists(correspondingSourceDirPath))
                        {
                            dir.Delete(true);
                        }
                        else
                        {
                            CleanDestinationDirectory(dir, new DirectoryInfo(correspondingSourceDirPath));
                        }
                    }
                }
            }

            private bool FilesAreEqual(FileInfo file1, FileInfo file2)
            {
                if (file1.Length != file2.Length)
                    return false;

                using (FileStream fs1 = file1.OpenRead())
                using (FileStream fs2 = file2.OpenRead())
                {
                    for (int i = 0; i < file1.Length; i++)
                    {
                        if (fs1.ReadByte() != fs2.ReadByte())
                            return false;
                    }
                }
                return true;
            }

			private void UpdateAndroidProjectWithPadModules(BuildReport report, ContentInfoCollection contentInfoCollection)
			{
				Debug.Log("[PostBuildProcess::UpdateAndroidProjectWithPadModules] Updating Android project with PAD modules.");
				string androidProjectPath = report.summary.outputPath;
				UpdateSettingsGradle(androidProjectPath, contentInfoCollection);
				UpdateMainBuildGradle(androidProjectPath, contentInfoCollection);
			}
			private void UpdateSettingsGradle(string androidProjectPath, ContentInfoCollection contentInfoCollection)
			{
				// Path to settings.gradle in the Android project
				string settingsGradlePath = Path.Combine(androidProjectPath, "settings.gradle");
				StringBuilder settingsGradleContent = new StringBuilder(File.ReadAllText(settingsGradlePath));

				foreach (var contentInfo in contentInfoCollection.contentInfos.Values)
				{
					if(contentInfo.BundlesCount() <= 0)
						continue;

					if(contentInfo.GetConfig().DeliveryType != ContentInfo.ContentDeliveryType.PADBundled && contentInfo.GetConfig().DeliveryType != ContentInfo.ContentDeliveryType.PADDownloadable)
						continue;

					string includeLine = $"include ':{contentInfo.ContentName}'";
					string projectLine = $"project(':{contentInfo.ContentName}').projectDir = new File(rootDir, '{contentInfo.ContentName}')";

					// Add include statement if not already present
					if (!settingsGradleContent.ToString().Contains(includeLine))
					{
						settingsGradleContent.AppendLine("\n").AppendLine(includeLine);
					}

					// Add project configuration if not already present
					if (!settingsGradleContent.ToString().Contains(projectLine))
					{
						settingsGradleContent.AppendLine(projectLine);
					}
				}

				File.WriteAllLines(settingsGradlePath, settingsGradleContent.ToString().Split('\n'));
				Debug.Log($"[PostBuildProcess::UpdateSettingsGradle] Updated settings.gradle with PAD modules : \n{settingsGradleContent}");
			}
			private void UpdateMainBuildGradle(string androidProjectPath, ContentInfoCollection contentInfoCollection)
			{
				List<string> preDefinedAssetPacks = new List<string> {
					// Cocos2d
					":KiddopiaResources",
					":ABCAnimalsFree", ":ABCAnimalsPaid",
					":KTown",
					":LingoLand",
					":MathWhiz",
					// Stem
					":RocketRescue", ":PathPuzzle", ":jigsaw", ":colorsort", ":CodeQuest", ":Tangram",
					// Christmas
					":ChristmasSparkle", ":christmasgifttower", ":SnowmanStudio", ":SleighDash",
					// ZnZ
					":bigfoothunt", ":dogshowthief", ":libraryvandal", ":missingreindeer", ":penguinprankster", ":treasurehunt"
				};

				string buildGradlePath = Path.Combine(androidProjectPath, "launcher", "build.gradle");
				var buildGradleContent = new List<string>(File.ReadAllLines(buildGradlePath));

				// Find the start of the `android` block
				int androidBlockStartIndex = buildGradleContent.FindIndex(line => line.Trim().StartsWith("android {"));
				if (androidBlockStartIndex == -1)
				{
					Debug.LogError("[UpdateMainBuildGradle] No `android` block found in build.gradle.");
					return;
				}

				// Find the end of the `android` block by tracking braces
				int androidBlockEndIndex = -1;
				int braceCount = 0;
				for (int i = androidBlockStartIndex; i < buildGradleContent.Count; i++)
				{
					string line = buildGradleContent[i];
					braceCount += line.Count(c => c == '{') - line.Count(c => c == '}');

					if (braceCount == 0)
					{
						androidBlockEndIndex = i;
						break;
					}
				}

				if (androidBlockEndIndex == -1)
				{
					Debug.LogError("[PostBuildProcess::UpdateMainBuildGradle] Could not determine the end of the `android` block.");
					return;
				}

				// Find or create `android.assetPacks` configuration within the `android` block
				int assetPacksIndex = buildGradleContent.FindIndex(androidBlockStartIndex, androidBlockEndIndex - androidBlockStartIndex + 1,
					line => line.Trim().StartsWith("assetPacks"));

				if (assetPacksIndex == -1)
				{
					// Insert assetPacks line if it doesn't exist
					Debug.Log($"[PostBuildProcess::UpdateMainBuildGradle] Inserting assetPacks line in main build.gradle");
					buildGradleContent.Insert(androidBlockEndIndex, "    assetPacks = []");
					assetPacksIndex = androidBlockEndIndex;
					androidBlockEndIndex++; // Adjust end index due to the added line
				}

				// Parse existing asset packs into a HashSet for fast lookups
				var existingPacks = new HashSet<string>();
				string assetPacksLine = buildGradleContent[assetPacksIndex];
				var match = System.Text.RegularExpressions.Regex.Match(assetPacksLine, @"\[(.*?)\]");
				if (match.Success)
				{
					var packs = match.Groups[1].Value.Split(',');
					foreach (var pack in packs)
					{
						string trimmedPack = pack.Trim().Trim('\'', '\"');
						if (!string.IsNullOrEmpty(trimmedPack))
						{
							existingPacks.Add(trimmedPack);
						}
					}
				}

				// Add preDefinedAssetPacks
				foreach (var preDefinedPack in preDefinedAssetPacks)
				{
					existingPacks.Add(preDefinedPack);
				}

				// Add new asset packs based on ContentInfoCollection
				foreach (var contentInfo in contentInfoCollection.contentInfos.Values)
				{
					if (contentInfo.BundlesCount() <= 0)
						continue;
					if (contentInfo.GetConfig().DeliveryType != ContentInfo.ContentDeliveryType.PADBundled &&
						contentInfo.GetConfig().DeliveryType != ContentInfo.ContentDeliveryType.PADDownloadable)
						continue;

					string assetPackName = $":{contentInfo.ContentName}";
					if (!existingPacks.Contains(assetPackName))
					{
						existingPacks.Add(assetPackName);
					}
				}

				// Rebuild the assetPacks line
				var newAssetPacks = string.Join(", ", existingPacks.Select(pack => $"'{pack}'"));
				buildGradleContent[assetPacksIndex] = $"    assetPacks = [{newAssetPacks}]";

				File.WriteAllLines(buildGradlePath, buildGradleContent);
				Debug.Log($"[PostBuildProcess::UpdateMainBuildGradle] Updated main build.gradle with new PAD modules. \n {buildGradleContent[assetPacksIndex]}");
			}
        }
#endif
    }
}