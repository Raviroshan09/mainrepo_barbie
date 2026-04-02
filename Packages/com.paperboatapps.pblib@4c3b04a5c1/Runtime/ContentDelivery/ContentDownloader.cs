using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using pblib;
using System;
using System.Text;

namespace ContentDelivery {
    public class ContentDownloader : MonoBehaviour
    {
        private static ContentDownloader instance;
        public static ContentDownloader Instance {
            get {
                if (instance == null)
                {
                    instance = FindObjectOfType<ContentDownloader>();
                    if (instance == null) {
                        GameObject singletonObject = new GameObject();
                        instance = singletonObject.AddComponent<ContentDownloader>();
                        singletonObject.name = typeof(ContentDownloader).ToString() + " (Singleton)";
                        DontDestroyOnLoad(singletonObject);
                    }
                }
                return instance;
            }
        }

        private void Awake() {
            if (instance == null) {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (instance != this) {
                Destroy(gameObject);
            }
        }
        private readonly Dictionary<string, DownloadTask> downloadTasks = new();
        private readonly SemaphoreSlim semaphore = new(4); // Limit to 3 concurrent downloads

        private struct DownloadTask
        {
            public string filename;
            public string fileUrl;
            public float downloadProgress;
            public CancellationTokenSource cancellationTokenSource;
            public PBODRDownloadStatus downloadStatus;

			public CDNSettings cdnSettings;
        }

        private bool HasEnoughDiskSpace(long requiredSpace)
        {
            DriveInfo drive = new(Path.GetPathRoot(Application.persistentDataPath));
            return drive.AvailableFreeSpace > requiredSpace;
        }

        private bool IsInternetAvailable()
        {
            return Application.internetReachability != NetworkReachability.NotReachable;
        }

        private async Task DownloadFileAsync(ContentInfo contentInfo, CDNSettings settings, CancellationToken cancellationToken)
        {
            string filename = contentInfo.GetConfig().Tag;
			string url = $"{settings.GetBaseURL()}{contentInfo.GetConfig().Tag}.zip";

            if (downloadTasks.ContainsKey(filename))
            {
                Debug.LogWarningFormat("[ContentDownloader::DownloadFileAsync] Download for file {0} already in progress.", filename);
                if (!(downloadTasks[filename].downloadStatus == PBODRDownloadStatus.FAILED || downloadTasks[filename].downloadStatus == PBODRDownloadStatus.CANCELLED))
                    return;
                downloadTasks.Remove(filename);
            }

            DownloadTask downloadTask = new DownloadTask()
            {
                filename = filename,
                fileUrl = url,
                downloadStatus = PBODRDownloadStatus.UNKNOWN,
                cancellationTokenSource = new CancellationTokenSource(),
				cdnSettings = settings
            };
            downloadTasks.Add(filename, downloadTask);

            PBLogger.log($"[ContentDownloader::DownloadFileAsync] url : {url}");

            await semaphore.WaitAsync();
            try
            {
                using (var request = UnityWebRequest.Get(url))
                {
                    PBAnalytics.Instance.TrackEventWithProps("CDNPackageDownloadStarted", new Dictionary<string, string> {
                        { "package", downloadTask.filename } });

					string accessToken = settings.GetAccessToken();
					if (!string.IsNullOrEmpty(accessToken)) {
						PBLogger.log($"[ContentDownloader::DownloadFileAsync] Add Authorization header : {Convert.ToBase64String(Encoding.UTF8.GetBytes(accessToken))}");
						request.SetRequestHeader("Authorization", $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes(accessToken))}");
					}

                    string tempPath = $"{Application.temporaryCachePath}/{filename}.zip";
                    Debug.Log("[ContentDownloader::DownloadFileAsync] tempPath : " + tempPath);
                    request.downloadHandler = new DownloadHandlerFile(tempPath);
                    var operation = request.SendWebRequest();

                    downloadTask.downloadStatus = PBODRDownloadStatus.DOWNLOADING;

                    while (!operation.isDone)
                    {
                        if (cancellationToken.IsCancellationRequested)
                        {
                            request.Abort();
                            downloadTask.downloadStatus = PBODRDownloadStatus.CANCELLED;
                            PBAnalytics.Instance.TrackEventWithProps("CDNPackageDownloadCancelled", new Dictionary<string, string> {
                                { "package", downloadTask.filename } });
                            return;
                        }
                        downloadTask.downloadProgress = request.downloadProgress;
                        downloadTasks[filename] = downloadTask;
                        await Task.Yield();
                    }

                    Debug.Log($"[ContentDownloader::DownloadFileAsync] result : {request.result}");
                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        try {
                            string folderPath = $"{Application.persistentDataPath}";
                            Debug.Log($"[ContentDownloader::DownloadFileAsync] start unzipping from {tempPath} to {folderPath}");
                            await ZipExtractor.ExtractZipWithOverwriteAsync(tempPath, $"{folderPath}");
                            File.Delete(tempPath);

                            downloadTask.downloadStatus = PBODRDownloadStatus.SUCCESSFULL;
                            PBAnalytics.Instance.TrackEventWithProps("CDNPackageDownloadSuccessful", new Dictionary<string, string> {
                                { "package", downloadTask.filename } });
                            PBPlayerPrefs.SetString($"{contentInfo.ContentName}", contentInfo.Version);
                            Debug.Log($"[ContentDownloader::DownloadFileAsync] success");
                        } catch (Exception e) {
                            downloadTask.downloadStatus = PBODRDownloadStatus.FAILED;
                            PBAnalytics.Instance.TrackEventWithProps("CDNPackageDownloadFailed", new Dictionary<string, string> {
                                { "package", downloadTask.filename },
                                { "error", e.Message } });
                            Debug.LogErrorFormat("[ContentDownloader::DownloadFileAsync] Failed to extract file {0}: {1}", downloadTask.filename, e.Message);
                            Debug.Log($"[ContentDownloader::DownloadFileAsync] Failed : {e.StackTrace}");
                        }

                    }
                    else
                    {
                        downloadTask.downloadStatus = PBODRDownloadStatus.FAILED;
                        PBAnalytics.Instance.TrackEventWithProps("CDNPackageDownloadFailed", new Dictionary<string, string> {
                            { "package", downloadTask.filename },
                            { "error", request.error } });
                        Debug.LogErrorFormat("[ContentDownloader::DownloadFileAsync] Failed to download file {0}: {1}", downloadTask.filename, request.error);
                    }
                    downloadTasks[filename] = downloadTask;
                }
            }
			catch (Exception ex)
			{
				downloadTask.downloadStatus = PBODRDownloadStatus.FAILED;
				PBAnalytics.Instance.TrackEventWithProps("CDNPackageDownloadFailed", new Dictionary<string, string> {
					{ "package", downloadTask.filename },
					{ "error", ex.Message } });
				Debug.LogError($"[ContentDownloader::DownloadFileAsync] Exception caught: {ex.Message}\n{ex.StackTrace}");
			}
            finally
            {
                semaphore.Release();
            }
        }

        public void DownloadFile(ContentInfo contentInfo, CDNSettings settings)
        {
            var cancellationTokenSource = new CancellationTokenSource();
            _ = DownloadFileAsync(contentInfo, settings, cancellationTokenSource.Token);
        }

        public float GetDownloadProgress(ContentInfo contentInfo)
        {
            if (downloadTasks.ContainsKey(contentInfo.GetConfig().Tag))
            {
                return downloadTasks[contentInfo.GetConfig().Tag].downloadProgress;
            }
            else
            {
                return -1f;
            }
        }

        public PBODRDownloadStatus GetDownloadStatus(ContentInfo contentInfo)
        {
            if (downloadTasks.ContainsKey(contentInfo.GetConfig().Tag))
            {
                return downloadTasks[contentInfo.GetConfig().Tag].downloadStatus;
            }
            else
            {
                return PBODRDownloadStatus.UNKNOWN;
            }
        }

        public void CancelDownload(ContentInfo contentInfo)
        {
            if (downloadTasks.ContainsKey(contentInfo.GetConfig().Tag))
            {
                downloadTasks[contentInfo.GetConfig().Tag].cancellationTokenSource.Cancel();
                downloadTasks.Remove(contentInfo.GetConfig().Tag);
            }
        }

        public bool IsDownloaded(ContentInfo contentInfo)
        {
            string fullPath = $"{Application.persistentDataPath}/{contentInfo.ContentName}";
            Debug.Log($"[ContentDownloader::IsDownloaded] Folder : {fullPath} exist : {Directory.Exists(fullPath)}");

            string currentVersion = PBPlayerPrefs.GetString($"{contentInfo.GetConfig().Tag}", "");
            if (!string.IsNullOrEmpty(currentVersion) && currentVersion != contentInfo.Version && Directory.Exists(fullPath))
            {
                PBLogger.log($"[ContentDownloader::IsDownloaded] delete {currentVersion} for {contentInfo.ContentName} as new version {contentInfo.Version} found");
                Directory.Delete(fullPath, true);
            }
            return Directory.Exists(fullPath);
        }
    }
}