using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ContentDelivery {
	public static class ContentInfoZipper {
		private static readonly string[] ExcludedExtensions = { ".meta", ".manifest" };

		[MenuItem("Tools/Generate ZIP Files/iOS")]
		public static void GenerateZipFilesForiOS() {
			GenerateZipFiles("iOS");
		}

		[MenuItem("Tools/Generate ZIP Files/Android")]
		public static void GenerateZipFilesForAndroid() {
			GenerateZipFiles("Android");
		}

		private static void GenerateZipFiles(string platform)
		{
			// Load ContentInfoCollection using the specified logic
			ContentInfoCollection contentInfoCollection = LoadContentInfoCollection();
			if (contentInfoCollection == null || contentInfoCollection.contentInfos.Count == 0)
			{
				Debug.LogError("No ContentInfo found!");
				return;
			}

			// Output folder for ZIP files
			string outputDirectory = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "CDNBundles", platform);
			if (!Directory.Exists(outputDirectory))
			{
				Directory.CreateDirectory(outputDirectory);
			}

			foreach (var contentInfo in contentInfoCollection.contentInfos.Values)
			{
				if(contentInfo.BundlesCount() <= 0)
				{
					Debug.LogWarning($"No bundles found for {contentInfo.ContentName}");
					continue;
				}

				if(contentInfo.GetConfigForPlatform(platform).DeliveryType != ContentInfo.ContentDeliveryType.CDN)
				{
					continue;
				}
				string contentInfoPath = AssetDatabase.GetAssetPath(contentInfo);
				string contentRootPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, Path.GetDirectoryName(contentInfoPath));
				string platformFolderPath = Path.Combine(contentRootPath, contentInfo.GameName, platform);
				string otherPlatformFolderPath = Path.Combine(contentRootPath, contentInfo.GameName, platform == "iOS" ? "Android" : "iOS");

				if (!Directory.Exists(platformFolderPath))
				{
					Debug.LogWarning($"Platform directory not found for {contentInfo.ContentName} at {platformFolderPath}");
					continue;
				}

				string zipFilePath = Path.Combine(outputDirectory, $"{contentInfo.ContentName}.zip");

				try
				{
					// Update or create the ZIP file
					UpdateOrCreateZip(contentRootPath, platformFolderPath, zipFilePath, otherPlatformFolderPath,contentInfo.ContentName);
					Debug.Log($"Generated/Updated ZIP for {contentInfo.ContentName} in {platform} at {zipFilePath}");
				}
				catch (System.Exception ex)
				{
					Debug.LogError($"Failed to create ZIP for {contentInfo.ContentName} in {platform}: {ex.Message}");
				}
			}

			// Refresh the Unity project to show the new ZIP files
			AssetDatabase.Refresh();
			Debug.Log($"Finished generating ZIP files for {platform}.");
		}

		private static void UpdateOrCreateZip(string contentRootPath, string sourceDirectory, string zipFilePath, string excludedDirectory, string contentName)
		{
			string tempZipFilePath = zipFilePath + ".tmp";
			bool isUpdating = File.Exists(zipFilePath);

			// Open the archive in the appropriate mode
			using (var zipArchive = ZipFile.Open(tempZipFilePath, isUpdating ? ZipArchiveMode.Update : ZipArchiveMode.Create))
			{
				foreach (string filePath in Directory.EnumerateFiles(sourceDirectory, "*", SearchOption.AllDirectories))
				{
					// Calculate relative path including ContentName
					string relativePath = Path.Combine(contentName, Path.GetRelativePath(contentRootPath, filePath));

					// Skip excluded files and folders
					if (ExcludedExtensions.Contains(Path.GetExtension(filePath)) ||
						relativePath.StartsWith(".") || relativePath.Contains("/.") ||
						filePath.StartsWith(excludedDirectory))
					{
						continue;
					}

					// In Update mode, delete existing entry if it exists
					if (isUpdating)
					{
						var existingEntry = zipArchive.GetEntry(relativePath);
						existingEntry?.Delete();
					}

					// Add the new file to the ZIP
					zipArchive.CreateEntryFromFile(filePath, relativePath);
				}
			}

			// Replace the old ZIP file if we were in Create mode
			if (File.Exists(tempZipFilePath))
			{
				if (isUpdating)
				{
					File.Delete(zipFilePath); // Delete the old archive
				}
				File.Move(tempZipFilePath, zipFilePath);
			}
		}

		private static ContentInfoCollection LoadContentInfoCollection()
		{
			string[] guids = AssetDatabase.FindAssets("t:ContentInfoCollection");
			if (guids.Length == 0)
			{
				Debug.LogError("ContentInfoCollection asset not found!");
				return null;
			}

			string assetPath = AssetDatabase.GUIDToAssetPath(guids[0]);
			return AssetDatabase.LoadAssetAtPath<ContentInfoCollection>(assetPath);
		}
	}
}