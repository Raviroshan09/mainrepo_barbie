using UnityEngine;
using UnityEditor;
using System.IO;

public class TopKeywordRenamer : EditorWindow
{
    private string keyword = "Top";               // Default keyword
    private DefaultAsset targetFolder = null;     // Drag & drop folder here

    [MenuItem("Tools/Remove front of Files By Keyword")]
    private static void ShowWindow()
    {
        GetWindow<TopKeywordRenamer>("Keyword Renamer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Remove front of Files By Keyword", EditorStyles.boldLabel);

        // Keyword input
        keyword = EditorGUILayout.TextField("Keyword", keyword);

        // Folder drag & drop
        targetFolder = (DefaultAsset)EditorGUILayout.ObjectField("Target Folder", targetFolder, typeof(DefaultAsset), false);

        GUILayout.Space(10);

        if (GUILayout.Button("Rename Files"))
        {
            if (targetFolder == null)
            {
                EditorUtility.DisplayDialog("Error", "Please drag and drop a folder!", "OK");
                return;
            }

            string folderPath = AssetDatabase.GetAssetPath(targetFolder);

            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                EditorUtility.DisplayDialog("Error", "The selected object is not a valid folder!", "OK");
                return;
            }

            int renamedCount = 0;
            RenameFilesRecursively(folderPath, ref renamedCount);
            EditorUtility.DisplayDialog("Done", $"Renamed {renamedCount} file(s).", "OK");
        }
    }

    private void RenameFilesRecursively(string directory, ref int renamedCount)
    {
        // Process all files
        foreach (string filePath in Directory.GetFiles(directory))
        {
            string fileName = Path.GetFileName(filePath);
            int index = fileName.IndexOf(keyword);

            if (index > 0) // Found keyword but not at the start
            {
                string newFileName = fileName.Substring(index);
                string newPath = Path.Combine(Path.GetDirectoryName(filePath), newFileName);

                if (!File.Exists(newPath))
                {
                    File.Move(filePath, newPath);
                    renamedCount++;
                }
                else
                {
                    Debug.LogWarning($"Skipped: {newFileName} already exists in {directory}");
                }
            }
        }

        // Process all subdirectories
        foreach (string subDir in Directory.GetDirectories(directory))
        {
            RenameFilesRecursively(subDir, ref renamedCount);
        }
    }
}
