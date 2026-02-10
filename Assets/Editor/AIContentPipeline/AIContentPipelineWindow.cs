using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace BarbieFashionDesigner.EditorTools
{
    public class AIContentPipelineWindow : EditorWindow
    {
        // State
        private string psdFilePath = "";
        private string magickPath = "";
        private bool magickAvailable;
        private BFDConstants.ThemesEnum selectedTheme = BFDConstants.ThemesEnum.Default;
        private BFDConstants.ItemType selectedItemType = BFDConstants.ItemType.Free;
        private bool hideAfricanHairBun = false;
        private bool registerInClothingData = true;

        // Pipeline results
        private ValidationReporter reporter;
        private PSDExtractionResult lastExtraction;
        private BFDHat_SO lastGeneratedSO;
        private bool pipelineCompleted;

        // UI elements
        private Label statusLabel;
        private Label psdPathLabel;
        private Label magickStatusLabel;
        private ScrollView reportScrollView;
        private Button importButton;
        private VisualElement configSection;
        private VisualElement reportSection;

        [MenuItem("Tools/AI Content Pipeline")]
        public static void ShowWindow()
        {
            var window = GetWindow<AIContentPipelineWindow>("AI Content Pipeline");
            window.minSize = new Vector2(500, 600);
        }

        private void OnEnable()
        {
            reporter = new ValidationReporter();
            magickAvailable = PSDImporter.IsImageMagickAvailable(out magickPath);
        }

        private void CreateGUI()
        {
            var root = rootVisualElement;
            root.style.paddingTop = 10;
            root.style.paddingBottom = 10;
            root.style.paddingLeft = 10;
            root.style.paddingRight = 10;

            // Title
            var title = new Label("AI Content Pipeline — Hat Import");
            title.style.fontSize = 18;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.marginBottom = 10;
            root.Add(title);

            var subtitle = new Label("Import PSD files to generate complete hat assets");
            subtitle.style.color = new Color(0.6f, 0.6f, 0.6f);
            subtitle.style.marginBottom = 15;
            root.Add(subtitle);

            // ImageMagick status
            BuildMagickStatus(root);

            // Separator
            root.Add(CreateSeparator());

            // PSD File Selection
            BuildFileSelection(root);

            // Separator
            root.Add(CreateSeparator());

            // Configuration
            BuildConfiguration(root);

            // Separator
            root.Add(CreateSeparator());

            // Import Button
            BuildImportButton(root);

            // Report Section
            BuildReportSection(root);

            UpdateUI();
        }

        private void BuildMagickStatus(VisualElement parent)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.marginBottom = 5;

            var label = new Label("ImageMagick: ");
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            row.Add(label);

            magickStatusLabel = new Label();
            if (magickAvailable)
            {
                magickStatusLabel.text = $"Found at {magickPath}";
                magickStatusLabel.style.color = new Color(0.2f, 0.8f, 0.2f);
            }
            else
            {
                magickStatusLabel.text = "NOT FOUND — Install via: brew install imagemagick";
                magickStatusLabel.style.color = new Color(0.9f, 0.2f, 0.2f);
            }
            row.Add(magickStatusLabel);

            parent.Add(row);

            if (!magickAvailable)
            {
                var helpBtn = new Button(() =>
                {
                    Application.OpenURL("https://imagemagick.org/script/download.php");
                });
                helpBtn.text = "Download ImageMagick";
                helpBtn.style.width = 200;
                helpBtn.style.marginBottom = 5;
                parent.Add(helpBtn);

                var retryBtn = new Button(() =>
                {
                    magickAvailable = PSDImporter.IsImageMagickAvailable(out magickPath);
                    if (magickAvailable)
                    {
                        magickStatusLabel.text = $"Found at {magickPath}";
                        magickStatusLabel.style.color = new Color(0.2f, 0.8f, 0.2f);
                    }
                    UpdateUI();
                });
                retryBtn.text = "Retry Detection";
                retryBtn.style.width = 200;
                retryBtn.style.marginBottom = 5;
                parent.Add(retryBtn);
            }
        }

        private void BuildFileSelection(VisualElement parent)
        {
            var sectionLabel = new Label("1. Select PSD File");
            sectionLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            sectionLabel.style.fontSize = 14;
            sectionLabel.style.marginBottom = 5;
            parent.Add(sectionLabel);

            var helpText = new Label("Expected naming: Hat_001_Description.psd");
            helpText.style.color = new Color(0.6f, 0.6f, 0.6f);
            helpText.style.marginBottom = 5;
            parent.Add(helpText);

            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.marginBottom = 5;

            psdPathLabel = new Label("No file selected");
            psdPathLabel.style.flexGrow = 1;
            psdPathLabel.style.overflow = Overflow.Hidden;
            psdPathLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
            row.Add(psdPathLabel);

            var browseBtn = new Button(() =>
            {
                string path = EditorUtility.OpenFilePanel("Select PSD File", "", "psd");
                if (!string.IsNullOrEmpty(path))
                {
                    psdFilePath = path;
                    psdPathLabel.text = Path.GetFileName(path);
                    pipelineCompleted = false;
                    reporter.Clear();
                    UpdateUI();
                }
            });
            browseBtn.text = "Browse...";
            browseBtn.style.width = 100;
            row.Add(browseBtn);

            parent.Add(row);
        }

        private void BuildConfiguration(VisualElement parent)
        {
            configSection = new VisualElement();

            var sectionLabel = new Label("2. Configuration");
            sectionLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            sectionLabel.style.fontSize = 14;
            sectionLabel.style.marginBottom = 5;
            configSection.Add(sectionLabel);

            var configHelp = new Label("Override defaults or leave as-is:");
            configHelp.style.color = new Color(0.6f, 0.6f, 0.6f);
            configHelp.style.marginBottom = 5;
            configSection.Add(configHelp);

            // Theme
            var themeField = new EnumField("Theme", selectedTheme);
            themeField.RegisterValueChangedCallback(evt =>
                selectedTheme = (BFDConstants.ThemesEnum)evt.newValue);
            configSection.Add(themeField);

            // Item Type
            var itemTypeField = new EnumField("Item Type", selectedItemType);
            itemTypeField.RegisterValueChangedCallback(evt =>
                selectedItemType = (BFDConstants.ItemType)evt.newValue);
            configSection.Add(itemTypeField);

            // Hide African Hair Bun
            var hairBunToggle = new Toggle("Hide African Hair Bun");
            hairBunToggle.value = hideAfricanHairBun;
            hairBunToggle.RegisterValueChangedCallback(evt =>
                hideAfricanHairBun = evt.newValue);
            configSection.Add(hairBunToggle);

            // Register in ClothingData
            var registerToggle = new Toggle("Register in BFDClothingData");
            registerToggle.value = registerInClothingData;
            registerToggle.RegisterValueChangedCallback(evt =>
                registerInClothingData = evt.newValue);
            registerToggle.tooltip = "Automatically add the hat to the clothing data for the selected theme";
            configSection.Add(registerToggle);

            parent.Add(configSection);
        }

        private void BuildImportButton(VisualElement parent)
        {
            importButton = new Button(RunPipeline);
            importButton.text = "Import Hat from PSD";
            importButton.style.height = 40;
            importButton.style.fontSize = 14;
            importButton.style.unityFontStyleAndWeight = FontStyle.Bold;
            importButton.style.marginTop = 10;
            importButton.style.marginBottom = 10;
            importButton.style.backgroundColor = new Color(0.2f, 0.5f, 0.2f);
            importButton.style.color = Color.white;
            parent.Add(importButton);

            statusLabel = new Label("");
            statusLabel.style.marginBottom = 5;
            parent.Add(statusLabel);
        }

        private void BuildReportSection(VisualElement parent)
        {
            reportSection = new VisualElement();
            reportSection.style.display = DisplayStyle.None;

            var sectionLabel = new Label("3. Results");
            sectionLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            sectionLabel.style.fontSize = 14;
            sectionLabel.style.marginBottom = 5;
            reportSection.Add(sectionLabel);

            reportScrollView = new ScrollView(ScrollViewMode.Vertical);
            reportScrollView.style.maxHeight = 300;
            reportScrollView.style.backgroundColor = new Color(0.15f, 0.15f, 0.15f);
            reportScrollView.style.paddingTop = 5;
            reportScrollView.style.paddingBottom = 5;
            reportScrollView.style.paddingLeft = 8;
            reportScrollView.style.paddingRight = 8;
            reportScrollView.style.borderTopLeftRadius = 4;
            reportScrollView.style.borderTopRightRadius = 4;
            reportScrollView.style.borderBottomLeftRadius = 4;
            reportScrollView.style.borderBottomRightRadius = 4;
            reportSection.Add(reportScrollView);

            parent.Add(reportSection);
        }

        private void UpdateUI()
        {
            bool canImport = magickAvailable && !string.IsNullOrEmpty(psdFilePath) && File.Exists(psdFilePath);
            importButton?.SetEnabled(canImport);
        }

        private void RunPipeline()
        {
            reporter.Clear();
            pipelineCompleted = false;
            reportSection.style.display = DisplayStyle.Flex;
            reportScrollView.Clear();

            statusLabel.text = "Processing...";
            statusLabel.style.color = new Color(1f, 0.8f, 0.2f);

            try
            {
                // Determine output directory based on theme
                string themeFolder = GetThemeFolder(selectedTheme);
                string outputDir = Path.Combine(Application.dataPath,
                    $"SO/WearablesSO/{themeFolder}/Cloths/Hat");

                // Parse filename to get item name for subfolder
                string fileName = Path.GetFileNameWithoutExtension(psdFilePath);

                // Step 1: Extract PSD layers
                reporter.Success("--- Step 1: PSD Extraction ---");
                lastExtraction = PSDImporter.ExtractHat(
                    psdFilePath,
                    outputDir,
                    magickPath,
                    reporter,
                    themeOverride: selectedTheme,
                    itemTypeOverride: selectedItemType,
                    hideAfricanHairBunOverride: hideAfricanHairBun
                );

                if (!lastExtraction.success)
                {
                    reporter.Error("PSD extraction failed — aborting pipeline");
                    FinalizePipeline(false);
                    return;
                }

                // Refresh asset database to pick up new files
                AssetDatabase.Refresh();

                // Step 2: Generate/Update Hat SO
                reporter.Success("--- Step 2: ScriptableObject Generation ---");
                string soDir = $"Assets/SO/WearablesSO/{themeFolder}/Cloths/Hat";
                lastGeneratedSO = HatSOGenerator.Generate(lastExtraction, soDir, reporter);

                if (lastGeneratedSO == null)
                {
                    reporter.Error("Hat SO generation failed — aborting pipeline");
                    FinalizePipeline(false);
                    return;
                }

                // Step 3: Register in BFDClothingDataSO
                if (registerInClothingData)
                {
                    reporter.Success("--- Step 3: Registration ---");
                    bool registered = RegistrationHelper.RegisterHat(lastGeneratedSO, reporter);
                    if (!registered)
                        reporter.Warning("Registration skipped or failed — you may need to register manually");
                }
                else
                {
                    reporter.Success("--- Step 3: Registration (Skipped by user) ---");
                }

                FinalizePipeline(!reporter.HasErrors);
            }
            catch (Exception e)
            {
                reporter.Error($"Unexpected error: {e.Message}");
                Debug.LogException(e);
                FinalizePipeline(false);
            }
        }

        private void FinalizePipeline(bool success)
        {
            pipelineCompleted = true;

            // Update status
            if (success)
            {
                statusLabel.text = "Import completed successfully!";
                statusLabel.style.color = new Color(0.2f, 0.8f, 0.2f);
            }
            else
            {
                statusLabel.text = "Import completed with errors";
                statusLabel.style.color = new Color(0.9f, 0.2f, 0.2f);
            }

            // Populate report
            reportScrollView.Clear();
            foreach (var entry in reporter.Entries)
            {
                var entryLabel = new Label(entry.ToString());
                entryLabel.style.whiteSpace = WhiteSpace.Normal;
                entryLabel.style.marginBottom = 2;

                entryLabel.style.color = entry.type switch
                {
                    ReportEntryType.Success => new Color(0.7f, 0.9f, 0.7f),
                    ReportEntryType.Warning => new Color(1f, 0.85f, 0.3f),
                    ReportEntryType.Error => new Color(1f, 0.4f, 0.4f),
                    _ => Color.white
                };

                reportScrollView.Add(entryLabel);
            }

            // Summary line
            var summary = new Label(
                $"\nSummary: {reporter.SuccessCount} success, {reporter.WarningCount} warnings, {reporter.ErrorCount} errors");
            summary.style.unityFontStyleAndWeight = FontStyle.Bold;
            summary.style.marginTop = 5;
            summary.style.color = success ? new Color(0.2f, 0.8f, 0.2f) : new Color(0.9f, 0.2f, 0.2f);
            reportScrollView.Add(summary);

            // Ping generated SO in project
            if (lastGeneratedSO != null)
            {
                var pingBtn = new Button(() =>
                {
                    EditorGUIUtility.PingObject(lastGeneratedSO);
                    Selection.activeObject = lastGeneratedSO;
                });
                pingBtn.text = "Select Generated Hat SO in Project";
                pingBtn.style.marginTop = 10;
                reportScrollView.Add(pingBtn);
            }

            // Log full report
            Debug.Log(reporter.GetSummary());
        }

        private static string GetThemeFolder(BFDConstants.ThemesEnum theme)
        {
            return theme switch
            {
                BFDConstants.ThemesEnum.Default => "_Default Theme",
                BFDConstants.ThemesEnum.Halloween => "Halloween Theme",
                BFDConstants.ThemesEnum.Christmas => "Christmas Theme",
                BFDConstants.ThemesEnum.Easter => "Easter Theme",
                BFDConstants.ThemesEnum.Candy => "Candy Theme",
                BFDConstants.ThemesEnum.Summer => "Summer Theme",
                BFDConstants.ThemesEnum.USIndependance => "USIndependance Theme",
                BFDConstants.ThemesEnum.BackToSchool => "BackToSchool Theme",
                _ => "_Default Theme"
            };
        }

        private static VisualElement CreateSeparator()
        {
            var sep = new VisualElement();
            sep.style.height = 1;
            sep.style.backgroundColor = new Color(0.3f, 0.3f, 0.3f);
            sep.style.marginTop = 8;
            sep.style.marginBottom = 8;
            return sep;
        }
    }
}
