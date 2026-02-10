using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace BarbieFashionDesigner.EditorTools
{
    public struct PSDExtractionResult
    {
        public bool success;
        public string hatFrontPath; // Extracted PNG path (relative to Assets/)
        public string hatBackPath;  // Extracted PNG path (relative to Assets/)
        public string thumbnailPath; // Extracted thumbnail PNG path (relative to Assets/)

        // Parsed configuration
        public string itemName;     // e.g. "Hat_001"
        public string description;  // e.g. "TopHat"
        public BFDConstants.ThemesEnum theme;
        public BFDConstants.ItemType itemType;
        public Color baseColor;
        public bool hideAfricanHairBun;
    }

    public static class PSDImporter
    {
        private static string FindImageMagick()
        {
            // Check common paths on macOS
            string[] possiblePaths = new[]
            {
                "/usr/local/bin/magick",
                "/opt/homebrew/bin/magick",
                "/usr/local/bin/convert",
                "/opt/homebrew/bin/convert",
            };

            foreach (var path in possiblePaths)
            {
                if (File.Exists(path))
                    return path;
            }

            // Try to find via 'which'
            try
            {
                var psi = new ProcessStartInfo("which", "magick")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                using var proc = Process.Start(psi);
                string output = proc.StandardOutput.ReadToEnd().Trim();
                proc.WaitForExit();
                if (proc.ExitCode == 0 && !string.IsNullOrEmpty(output))
                    return output;
            }
            catch { /* ignored */ }

            // Fallback: try 'convert' (ImageMagick 6)
            try
            {
                var psi = new ProcessStartInfo("which", "convert")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                using var proc = Process.Start(psi);
                string output = proc.StandardOutput.ReadToEnd().Trim();
                proc.WaitForExit();
                if (proc.ExitCode == 0 && !string.IsNullOrEmpty(output))
                    return output;
            }
            catch { /* ignored */ }

            return null;
        }

        public static bool IsImageMagickAvailable(out string magickPath)
        {
            magickPath = FindImageMagick();
            return magickPath != null;
        }

        /// <summary>
        /// Lists all layers in a PSD file with their indices and names.
        /// Returns a list of (index, layerName) tuples.
        /// </summary>
        public static List<(int index, string name)> ListPSDLayers(string psdAbsolutePath, string magickPath)
        {
            var layers = new List<(int, string)>();

            string args = $"identify -format \"%[scene]:%[label]\\n\" \"{psdAbsolutePath}\"";
            string output = RunProcess(magickPath, args);

            if (string.IsNullOrEmpty(output))
            {
                // Fallback: use verbose identify to get layer info
                args = $"identify \"{psdAbsolutePath}\"";
                output = RunProcess(magickPath, args);

                if (!string.IsNullOrEmpty(output))
                {
                    string[] lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < lines.Length; i++)
                        layers.Add((i, $"layer_{i}"));
                }
                return layers;
            }

            string[] labelLines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < labelLines.Length; i++)
            {
                string line = labelLines[i].Trim();
                int colonIdx = line.IndexOf(':');
                string name = colonIdx >= 0 ? line.Substring(colonIdx + 1).Trim() : $"layer_{i}";
                if (string.IsNullOrEmpty(name)) name = $"layer_{i}";
                layers.Add((i, name));
            }

            return layers;
        }

        /// <summary>
        /// Extracts hat layers from a PSD file using ImageMagick.
        /// PSD naming: Hat_[ID]_[Description].psd
        /// Expected layers: hat_front, hat_back (identified by name or index)
        /// </summary>
        public static PSDExtractionResult ExtractHat(
            string psdAbsolutePath,
            string outputDir, // Absolute path to output directory
            string magickPath,
            ValidationReporter reporter,
            // Allow overrides from UI
            BFDConstants.ThemesEnum? themeOverride = null,
            BFDConstants.ItemType? itemTypeOverride = null,
            Color? baseColorOverride = null,
            bool? hideAfricanHairBunOverride = null)
        {
            var result = new PSDExtractionResult();

            // Parse filename: Hat_001_TopHat.psd
            string fileName = Path.GetFileNameWithoutExtension(psdAbsolutePath);
            ParseHatFilename(fileName, out string itemName, out string description);
            result.itemName = itemName;
            result.description = description;

            reporter.Success($"Parsing PSD: {fileName}");

            // Ensure output directory exists
            Directory.CreateDirectory(outputDir);

            // List layers in the PSD
            var layers = ListPSDLayers(psdAbsolutePath, magickPath);
            reporter.Success($"Found {layers.Count} layers in PSD");

            if (layers.Count < 2)
            {
                reporter.Error("PSD must have at least 2 layers (hat_front and hat_back). " +
                    $"Found {layers.Count} layers.");
                result.success = false;
                return result;
            }

            // Find hat_front and hat_back layers by name
            int hatFrontIndex = -1;
            int hatBackIndex = -1;
            int configIndex = -1;
            int thumbnailIndex = -1;

            for (int i = 0; i < layers.Count; i++)
            {
                string name = layers[i].name.ToLower().Trim();
                if (name.Contains("hat_front") || name == "front")
                    hatFrontIndex = layers[i].index;
                else if (name.Contains("hat_back") || name == "back")
                    hatBackIndex = layers[i].index;
                else if (name.Contains("config"))
                    configIndex = layers[i].index;
                else if (name.Contains("thumbnail") || name.Contains("thumb"))
                    thumbnailIndex = layers[i].index;
            }

            // Fallback: If we can't find layers by name, use index convention:
            // Layer 0 = flattened composite, Layer 1 = hat_front, Layer 2 = hat_back
            if (hatFrontIndex < 0 && hatBackIndex < 0 && layers.Count >= 3)
            {
                reporter.Warning("Could not identify layers by name. Using index convention: " +
                    "[0]=composite, [1]=hat_front, [2]=hat_back");
                hatFrontIndex = 1;
                hatBackIndex = 2;
            }
            else if (hatFrontIndex < 0 && hatBackIndex < 0 && layers.Count == 2)
            {
                reporter.Warning("Could not identify layers by name. Using index convention: " +
                    "[0]=hat_front, [1]=hat_back");
                hatFrontIndex = 0;
                hatBackIndex = 1;
            }

            // Extract hat_front
            if (hatFrontIndex >= 0)
            {
                string frontPng = Path.Combine(outputDir, "hat_front.png");
                bool extracted = ExtractLayer(psdAbsolutePath, hatFrontIndex, frontPng, magickPath);
                if (extracted)
                {
                    result.hatFrontPath = AbsoluteToAssetPath(frontPng);
                    reporter.Success($"Extracted hat_front → {result.hatFrontPath}");
                }
                else
                {
                    reporter.Error("Failed to extract hat_front layer");
                }
            }
            else
            {
                reporter.Error("hat_front layer not found in PSD");
            }

            // Extract hat_back
            if (hatBackIndex >= 0)
            {
                string backPng = Path.Combine(outputDir, "hat_back.png");
                bool extracted = ExtractLayer(psdAbsolutePath, hatBackIndex, backPng, magickPath);
                if (extracted)
                {
                    result.hatBackPath = AbsoluteToAssetPath(backPng);
                    reporter.Success($"Extracted hat_back → {result.hatBackPath}");
                }
                else
                {
                    reporter.Warning("Failed to extract hat_back layer (hat will have front only)");
                }
            }
            else
            {
                reporter.Warning("hat_back layer not found — hat will be front-only");
            }

            // Extract thumbnail if present
            if (thumbnailIndex >= 0)
            {
                string thumbPng = Path.Combine(outputDir, "thumbnail.png");
                bool extracted = ExtractLayer(psdAbsolutePath, thumbnailIndex, thumbPng, magickPath);
                if (extracted)
                {
                    result.thumbnailPath = AbsoluteToAssetPath(thumbPng);
                    reporter.Success($"Extracted thumbnail → {result.thumbnailPath}");
                }
            }

            // Apply overrides or defaults
            result.theme = themeOverride ?? BFDConstants.ThemesEnum.Default;
            result.itemType = itemTypeOverride ?? BFDConstants.ItemType.Free;
            result.baseColor = baseColorOverride ?? Color.white;
            result.hideAfricanHairBun = hideAfricanHairBunOverride ?? false;

            result.success = !string.IsNullOrEmpty(result.hatFrontPath);
            return result;
        }

        /// <summary>
        /// Extracts a single PSD layer to PNG using ImageMagick.
        /// </summary>
        private static bool ExtractLayer(string psdPath, int layerIndex, string outputPng, string magickPath)
        {
            // ImageMagick indexes PSD layers as psdfile.psd[N]
            string args = $"\"{psdPath}[{layerIndex}]\" -strip PNG32:\"{outputPng}\"";
            string output = RunProcess(magickPath, args, out int exitCode);

            if (exitCode != 0)
            {
                Debug.LogError($"[PSDImporter] ImageMagick failed (exit {exitCode}): {output}");
                return false;
            }

            if (!File.Exists(outputPng))
                return false;

            // Validate file is not empty/corrupt (a valid PNG is at least ~67 bytes for header)
            var fileInfo = new FileInfo(outputPng);
            if (fileInfo.Length < 67)
            {
                Debug.LogWarning($"[PSDImporter] Extracted PNG appears empty or corrupt: {outputPng} ({fileInfo.Length} bytes)");
                return false;
            }

            return true;
        }

        private static void ParseHatFilename(string fileName, out string itemName, out string description)
        {
            // Expected: Hat_001_TopHat or Hat_001
            // Also accept: Hat 1, Hat 2, etc. (existing naming)
            var match = Regex.Match(fileName, @"^(Hat[_\s]?\d+)(?:[_\s](.+))?$", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                itemName = match.Groups[1].Value.Replace(" ", "_");
                description = match.Groups[2].Success ? match.Groups[2].Value : "";
            }
            else
            {
                itemName = fileName.Replace(" ", "_");
                description = "";
            }
        }

        private static string AbsoluteToAssetPath(string absolutePath)
        {
            string dataPath = Application.dataPath; // ends with /Assets
            if (absolutePath.StartsWith(dataPath))
                return "Assets" + absolutePath.Substring(dataPath.Length);
            return absolutePath;
        }

        private static string RunProcess(string command, string args, out int exitCode)
        {
            try
            {
                var psi = new ProcessStartInfo(command, args)
                {
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                using var proc = Process.Start(psi);
                string stdout = proc.StandardOutput.ReadToEnd();
                string stderr = proc.StandardError.ReadToEnd();
                proc.WaitForExit();
                exitCode = proc.ExitCode;
                return string.IsNullOrEmpty(stdout) ? stderr : stdout;
            }
            catch (Exception e)
            {
                Debug.LogError($"[PSDImporter] Process error: {e.Message}");
                exitCode = -1;
                return e.Message;
            }
        }

        private static string RunProcess(string command, string args)
        {
            return RunProcess(command, args, out _);
        }
    }
}
