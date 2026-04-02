using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using AYellowpaper.SerializedCollections;

namespace pblib {
    public class PBFileDownloader : MonoBehaviour {
        public static PBFileDownloader Instance { get; private set; }
    	[SerializeField] SerializedDictionary<string, Task> activeDownloads = new();
        private int maxConcurrentDownloads;
        private readonly object lockObject = new object();

		private string persistentDataPath = "";

        private void Awake() {
            if (Instance == null) {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                maxConcurrentDownloads = SystemInfo.processorCount * 2;
				persistentDataPath = Application.persistentDataPath;
				PBLogger.log($"[PBFileDownloader::DownloadFile] Max concurrent downloads: {maxConcurrentDownloads}");
            } else {
                Destroy(gameObject);
            }
        }

        public void DownloadFile(string url) {
            try {
                if (IsDownloaded(url)) {
                    return;
                }

                lock (lockObject) {
                    if (activeDownloads.ContainsKey(url)) {
                        PBLogger.log($"[PBFileDownloader::DownloadFile] Download already in progress for: {url}");
                        return;
                    }

                    if (activeDownloads.Count >= maxConcurrentDownloads) {
                        PBLogger.log($"[PBFileDownloader::DownloadFile] Max concurrent downloads reached. Queuing download for: {url}");
                        _ = QueueDownload(url);
                        return;
                    }

                    Task downloadTask = DownloadData(url);
                    activeDownloads[url] = downloadTask;
                    _ = RemoveCompletedTask(url, downloadTask);
                }
            } catch (Exception ex) {
                PBLogger.log($"[PBFileDownloader::DownloadFile] Error: {ex.Message}");
            }
        }

        private async Task QueueDownload(string url) {
            while (activeDownloads.Count >= maxConcurrentDownloads) {
                await Task.Delay(1000);
            }
            DownloadFile(url);
        }

        private async Task RemoveCompletedTask(string url, Task task) {
            try {
                await task;
                lock (lockObject) {
                    activeDownloads.Remove(url);
                }
            } catch (Exception ex) {
                PBLogger.log($"[PBFileDownloader::RemoveCompletedTask] Error: {ex.Message}");
            }
        }

        private async Task DownloadData(string url) {
            try {
				PBLogger.log($"[PBFileDownloader::DownloadFile] Downloading file from: {url}");
                using (UnityWebRequest request = UnityWebRequest.Get(url)) {
                    var operation = request.SendWebRequest();
                    while (!operation.isDone) {
                        await Task.Yield();
                    }

                    if (request.result == UnityWebRequest.Result.Success) {
                        byte[] data = request.downloadHandler.data;
                        await SaveFileToDisk(data, url);
                        byte[] fileData = File.ReadAllBytes(GetFilePath(url));
                        if (ValidateFile(fileData)) {
                            PBLogger.log($"[PBFileDownloader::DownloadData] File downloaded successfully: {url}");
                        } else {
                            PBLogger.log($"[PBFileDownloader::DownloadData] File validation failed for {url}. Retrying...");
                            File.Delete(GetFilePath(url));
                            DownloadFile(url);
                        }
                    } else {
                        PBLogger.log($"[PBFileDownloader::DownloadData] Failed to download file from {url}: {request.error}");
                    }
                }
            } catch (Exception ex) {
                PBLogger.log($"[PBFileDownloader::DownloadData] Error: {ex.Message}");
            }
        }

        private async Task SaveFileToDisk(byte[] data, string url) {
            try {
                string filePath = await GetFilePathAsync(url);
                await File.WriteAllBytesAsync(filePath, data);
            } catch (Exception ex) {
                PBLogger.log($"[PBFileDownloader::SaveFileToDisk] Error: {ex.Message}");
            }
        }

        private void LoadFileFromDisk(string url) {
            Task.Run(async () => {
                try {
                    string filePath = await GetFilePathAsync(url);
                    byte[] fileData = File.ReadAllBytes(filePath);
                    if (ValidateFile(fileData)) {
                        PBLogger.log($"[PBFileDownloader::LoadFileFromDisk] File loaded successfully: {url}");
                    } else {
                        PBLogger.log($"[PBFileDownloader::LoadFileFromDisk] File validation failed for {url}. Retrying...");
                        File.Delete(filePath);
                        DownloadFile(url);
                    }
                } catch (Exception ex) {
                    PBLogger.log($"[PBFileDownloader::LoadFileFromDisk] Error: {ex.Message}");
                }
            });
        }

        public bool IsDownloaded(string url) {
            try {
                string filePath = GetFilePath(url);
                return File.Exists(filePath);
            } catch (Exception ex) {
                PBLogger.log($"[PBFileDownloader::IsDownloaded] Error: {ex.Message}");
                return false;
            }
        }

        public string GetFilePath(string url) {
            try {
                string fileName = Path.GetFileName(new Uri(url).AbsolutePath);
                return Path.Combine(persistentDataPath, fileName);
            } catch (Exception ex) {
                PBLogger.log($"[PBFileDownloader::GetFilePath] Error: {ex.Message}");
                return string.Empty;
            }
        }

        private async Task<string> GetFilePathAsync(string url) {
            return await Task.Run(() => {
                try {
                    string fileName = Path.GetFileName(new Uri(url).AbsolutePath);
                    return Path.Combine(persistentDataPath, fileName);
                } catch (Exception ex) {
                    PBLogger.log($"[PBFileDownloader::GetFilePath] Error: {ex.Message}");
                    return string.Empty;
                }
            });
        }

        private bool ValidateFile(byte[] fileData) {
            try {
                return fileData.Length > 0;
            } catch (Exception ex) {
                PBLogger.log($"[PBFileDownloader::ValidateFile] Error: {ex.Message}");
                return false;
            }
        }

		public void DeleteFile(string url) {
			string filePath = GetFilePath(url);
			if (File.Exists(filePath)) {
				File.Delete(filePath);
				PBLogger.log($"[PBFileDownloader::DeleteFile] File deleted: {filePath}");
			} else {
				PBLogger.log($"[PBFileDownloader::DeleteFile] File not found: {filePath}");
			}
		}
    }
}
