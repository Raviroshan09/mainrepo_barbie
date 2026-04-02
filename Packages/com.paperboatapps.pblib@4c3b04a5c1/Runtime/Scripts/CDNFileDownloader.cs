using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Threading.Tasks;
using System.Threading;
using System.IO;

namespace pblib {
	public class CDNFileDownloader : MonoBehaviour
	{
		// Dictionary to track and manage download tasks
		private Dictionary<string, DownloadTask> downloadTasks = new Dictionary<string, DownloadTask>();

		// Structure to hold information and control for a single download
		private struct DownloadTask
		{
			public string filename;
			public string fileUrl;
			public float downloadProgress; // Callback to update progress
			public CancellationTokenSource cancellationTokenSource; // To signal cancellation
			public PBODRDownloadStatus downloadStatus;
		}

		// Function to check available disk space before downloading
		private bool HasEnoughDiskSpace(long requiredSpace)
		{
			DriveInfo drive = new DriveInfo(Path.GetPathRoot(Application.persistentDataPath));
			return drive.AvailableFreeSpace > requiredSpace;
		}

		// Function to check internet connectivity (simplified)
		private bool IsInternetAvailable()
		{
			return Application.internetReachability != NetworkReachability.NotReachable;
		}

		// Coroutine to manage the download process of a single file
		IEnumerator _DownloadFile(BundleInfo bundleInfo,string url, string savePath, CancellationToken cancellationToken = default)
		{
			string filename = bundleInfo.Name;
			// Prevent duplicate downloads for the same file
			if (downloadTasks.ContainsKey(filename))
			{
				Debug.LogWarningFormat("[CDNFileDownloader::_DownloadFile] Download for file {0} already in progress.", filename);
				if(!(downloadTasks[filename].downloadStatus == PBODRDownloadStatus.FAILED || downloadTasks[filename].downloadStatus == PBODRDownloadStatus.CANCELLED))
					yield break; // End the coroutine
				downloadTasks.Remove(filename); // Restart Download if failed or cancelled
			}

			DownloadTask downloadTask = new DownloadTask() {
				filename = filename,
				fileUrl = url,
				downloadStatus = PBODRDownloadStatus.UNKNOWN,
				cancellationTokenSource = new CancellationTokenSource()
			};
			downloadTasks.Add(filename, downloadTask);

			// Check if the device has an internet connection
			// if (!IsInternetAvailable())
			// {
			// 	Debug.LogError("[CDNFileDownloader::_DownloadFile] No internet connection.");
			// 	downloadTask.downloadStatus = PBODRDownloadStatus.FAILED;
			// 	downloadTasks[filename] = downloadTask;
			// 	yield break;
			// }

			// Estimate file size using a HEAD request (can be inaccurate)
			// var headRequest = UnityWebRequest.Head(url);
			// yield return headRequest.SendWebRequest();
			// long fileSize = long.Parse(headRequest.GetResponseHeader("Content-Length"));

			// // Ensure there's enough disk space to store the file
			// if (!HasEnoughDiskSpace(fileSize))
			// {
			// 	Debug.LogError("[CDNFileDownloader::_DownloadFile] Not enough disk space.");
			// 	yield break;
			// }

			// Start the download with a new cancellation token source


			PBLogger.log($"[CDNFileDownloader::_DownloadFile] url : {url}");

			using (var request = UnityWebRequest.Get(url))
			{
				PBAnalytics.Instance.TrackEventWithProps("CDNPackageDownloadStarted", new Dictionary<string, string> {
							{ "package",downloadTask.filename}});
				request.SendWebRequest();
				downloadTask.downloadStatus = PBODRDownloadStatus.DOWNLOADING;

				while (!request.isDone)
				{
					if (cancellationToken.IsCancellationRequested)
					{
						request.Abort();
						downloadTask.downloadStatus = PBODRDownloadStatus.CANCELLED;
						PBAnalytics.Instance.TrackEventWithProps("CDNPackageDownloadCancelled", new Dictionary<string, string> {
							{ "package",downloadTask.filename}});
						yield break;
					}
					downloadTask.downloadProgress = request.downloadProgress;
					downloadTasks[filename] = downloadTask;
					yield return null; // Avoid extremely tight loops
				}

				// Check for successful download
				if (request.result == UnityWebRequest.Result.Success)
				{
					// Save the file to your desired location
					string fullPath = $"{Application.persistentDataPath}/{bundleInfo.StreamingAssetsSubFolder}/{BundleManager.Instance.Platform}/{bundleInfo.Name}";
					if(!Directory.Exists($"{Application.persistentDataPath}/{bundleInfo.StreamingAssetsSubFolder}/{BundleManager.Instance.Platform}"))
						Directory.CreateDirectory($"{Application.persistentDataPath}/{bundleInfo.StreamingAssetsSubFolder}/{BundleManager.Instance.Platform}");
					File.WriteAllBytes(fullPath, request.downloadHandler.data);

					// Delete the cached file
					File.Delete(request.uri.LocalPath);
					downloadTask.downloadStatus = PBODRDownloadStatus.SUCCESSFULL;
					PBAnalytics.Instance.TrackEventWithProps("CDNPackageDownloadSuccessful", new Dictionary<string, string> {
							{ "package",downloadTask.filename}});
					PBPlayerPrefs.SetString($"{bundleInfo.StreamingAssetsSubFolder}_{bundleInfo.Name}", bundleInfo.Version);
					Debug.Log($"[CDNFileDownloader::DownloadFileInternal] success");
				}
				else
				{
					downloadTask.downloadStatus = PBODRDownloadStatus.FAILED;
					PBAnalytics.Instance.TrackEventWithProps("CDNPackageDownloadFailed", new Dictionary<string, string> {
							{ "package",downloadTask.filename},
							{ "error",request.error} });
					Debug.LogErrorFormat("[CDNFileDownloader::DownloadFileInternal] Failed to download file {0}: {1}", downloadTask.filename, request.error);
				}
				downloadTasks[filename] = downloadTask;
			}

			//downloadTasks.Remove(filename); // Remove the task once done
		}

		public void DownloadFile(BundleInfo bundleInfo, string url, string savePath)
		{
			StartCoroutine(_DownloadFile(bundleInfo,url, savePath));
		}

		// Function to get download progress
		public float GetDownloadProgress(BundleInfo bundleInfo)
		{
			if (downloadTasks.ContainsKey(bundleInfo.Name))
			{
				return downloadTasks[bundleInfo.Name].downloadProgress;
			}
			else
			{
				return -1f; // Or any value to indicate no progress
			}
		}

		public PBODRDownloadStatus GetDownloadStatus(BundleInfo bundleInfo)
		{
			if (downloadTasks.ContainsKey(bundleInfo.Name))
			{
				return downloadTasks[bundleInfo.Name].downloadStatus;
			}
			else
			{
				return PBODRDownloadStatus.UNKNOWN; // Or any value to indicate no progress
			}
		}

		// Function to cancel a download
		public void CancelDownload(BundleInfo bundleInfo)
		{
			if (downloadTasks.ContainsKey(bundleInfo.Name))
			{
				downloadTasks[bundleInfo.Name].cancellationTokenSource.Cancel();
				downloadTasks.Remove(bundleInfo.Name);
			}
		}

		// Function to check if the file exists and version matches
		public bool IsDownloaded(BundleInfo bundleInfo)
		{
			string fullPath = $"{Application.persistentDataPath}/{bundleInfo.StreamingAssetsSubFolder}/{BundleManager.Instance.Platform}/{bundleInfo.Name}";
			Debug.Log($"[CDNFileDownloader::IsDownloaded] file : {fullPath} exist : {File.Exists(fullPath)}");

			string currentVersion = PBPlayerPrefs.GetString($"{bundleInfo.StreamingAssetsSubFolder}_{bundleInfo.Name}", "");
			if(!string.IsNullOrEmpty(currentVersion) && currentVersion != bundleInfo.Version && File.Exists(fullPath)) {
				PBLogger.log($"[CDNFileDownloader::IsDownloaded] delete {currentVersion} for {bundleInfo.Name} as new version {bundleInfo.Version} found");
				File.Delete(fullPath);
			}
			return File.Exists(fullPath);
		}

	}
}
