#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using AYellowpaper.SerializedCollections;
using System.IO;
using System.Collections.Generic;


namespace ContentDelivery
{
    [CustomEditor(typeof(ContentInfo))]
    public class ContentInfoEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

             // Check if multiple ContentInfo objects are selected
            var selectedObjects = Selection.objects;
            List<ContentInfo> selectedContentInfos = new List<ContentInfo>();

            foreach (var obj in selectedObjects)
            {
                if (obj is ContentInfo)
                {
                    selectedContentInfos.Add(obj as ContentInfo);
                }
            }

            if (selectedContentInfos.Count > 0 && GUILayout.Button("Refresh Bundle List for Selected SOs"))
            {
                foreach (var contentInfo in selectedContentInfos)
                {
                    OnRefreshButtonClick(contentInfo);
                }

                Debug.Log($"[ContentInfoEditor] Updated bundle lists for {selectedContentInfos.Count} selected ContentInfo assets.");
            }
        }

        private void OnRefreshButtonClick(ContentInfo contentInfo)
        {
            // contentInfo.bundleInfos.Clear();

            // Get the path to the ContentInfo ScriptableObject
            string assetPath = AssetDatabase.GetAssetPath(contentInfo);
            string directoryPath = Path.GetDirectoryName(assetPath);
            string platformFolder = "iOS";
#if UNITY_ANDROID
            platformFolder = "Android";
#endif

            // Append GameName and platform folder
            string targetFolderPath = Path.Combine(directoryPath, contentInfo.GameName, platformFolder);

            // Check if the target directory exists
            if (Directory.Exists(targetFolderPath))
            {
                // Get all files in the target folder
                string[] files = Directory.GetFiles(targetFolderPath, "*", SearchOption.AllDirectories);

                foreach (string file in files)
                {
                    // Ignore meta files and add other files to bundleInfos
                    if (!file.EndsWith(".meta") &&  !file.EndsWith(".DS_Store") && !file.EndsWith(".manifest"))
                    {
                        string fileName = Path.GetFileName(file);
                        // Add the file path to bundleInfos or handle it as needed
                        if(!contentInfo.ContainsBundle(Path.GetFileName(file))) {
                            contentInfo.AddBundle(fileName,ContentInfo.BundleLoadMode.DontLoad);
                            Debug.Log($"[ContentInfoEditor::OnRefreshButtonClick] Added bundle: {Path.GetFileName(file)}");
                        }
                    }
                }
            }
            else
            {
                Debug.LogWarning($"[ContentInfoEditor::OnRefreshButtonClick] Target folder '{targetFolderPath}' does not exist.");
            }

            // Save any changes to the ContentInfo object
            EditorUtility.SetDirty(contentInfo);
            Debug.Log($"[ContentInfoEditor::OnRefreshButtonClick] Added {contentInfo.bundleInfos.Count} bundles to the list.");
        }
    }
}
#endif