using System.IO;
using System.IO.Compression;
using UnityEngine;
using System.Threading;
using System.Threading.Tasks;

public class ZipExtractor
{
    /// <summary>
    /// Extracts a zip file, ensuring that existing files/folders are overwritten, and removes macOS metadata files.
    /// </summary>
    /// <param name="zipFilePath">Path to the zip file.</param>
    /// <param name="extractPath">Directory where the content should be extracted.</param>
    public static async Task ExtractZipWithOverwriteAsync(string zipFilePath, string extractPath)
	{
		await Task.Run(() =>
		{
			using (ZipArchive archive = ZipFile.OpenRead(zipFilePath))
			{
				foreach (ZipArchiveEntry entry in archive.Entries)
				{
					// Skip __MACOSX folder and .DS_Store files
					if (entry.FullName.StartsWith("__MACOSX/") || entry.FullName.EndsWith(".DS_Store"))
					{
						continue;
					}

					string destinationPath = Path.Combine(extractPath, entry.FullName);
					string directoryPath = Path.GetDirectoryName(destinationPath);

					// If it's a directory, ensure it exists.
					if (entry.FullName.EndsWith("/"))
					{
						if (!Directory.Exists(destinationPath))
						{
							Directory.CreateDirectory(destinationPath);
						}
						continue;
					}

					// Create the directory if it doesn't exist
					if (!Directory.Exists(directoryPath))
					{
						Directory.CreateDirectory(directoryPath);
					}

					// Force overwrite existing files
					if (File.Exists(destinationPath))
					{
						File.Delete(destinationPath); // Remove the existing file before extraction
						Debug.Log($"[ZipExtractor] Overwriting file: {destinationPath}");
					}

					// Extract the file, overwriting existing content
					entry.ExtractToFile(destinationPath, true);
				}
			}

			Debug.Log("[ZipExtractor] Extraction completed with forced overwrite.");
		});
	}
}