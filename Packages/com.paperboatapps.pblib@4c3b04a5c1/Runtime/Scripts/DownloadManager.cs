using pblib;
using UnityEngine;

public class DownloadManager : MonoBehaviour {
	private static DownloadManager downloadManager;
	public static DownloadManager Instance {
		get { return downloadManager;}
	}

	public PBODRManager odrManager;
	public CDNFileDownloader cdnManager;

	void Awake() {
		if(!downloadManager) {
			downloadManager = this;
			DontDestroyOnLoad(gameObject);
		} else {
			DestroyImmediate(gameObject);
		}
	}

	public void StartDownload(BundleInfo bundleInfo, CDNSettings cdnSettings = null) {
		if (bundleInfo.Type == BundleInfo.BundleType.CDN) {
			string url = $"{cdnSettings.GetBaseURL()}{bundleInfo.Name}";
			cdnManager.DownloadFile(bundleInfo,url, bundleInfo.StreamingAssetsSubFolder);
		} else {
			odrManager.StartDownload(bundleInfo.ODRTag);
		}

	}

	public float GetDownloadProgress(BundleInfo bundleInfo) {
		if (bundleInfo.Type == BundleInfo.BundleType.CDN)
			return cdnManager.GetDownloadProgress(bundleInfo);
		else
			return odrManager.DownloadProgress(bundleInfo.ODRTag);
	}

	public void CheckIfResourcesAvailable(BundleInfo bundleInfo,ResourceAvailableCallback callback) {
		if (bundleInfo.Type == BundleInfo.BundleType.CDN)
			callback(bundleInfo.Name,cdnManager.IsDownloaded(bundleInfo));
		else
			odrManager.CheckIfResourcesAvailable(bundleInfo.ODRTag,"",callback);
	}

	public PBODRDownloadStatus GetDownloadStatus(BundleInfo bundleInfo) {
		if(bundleInfo.Type == BundleInfo.BundleType.CDN) {
			return cdnManager.GetDownloadStatus(bundleInfo);
		}
		return (PBODRDownloadStatus)odrManager.DownloadStatus(bundleInfo.ODRTag);
	}
}