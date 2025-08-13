using UnityEngine;
using UnityEditor;
using System.IO;

public class TopKeywordRenamer : EditorWindow
{
    private string folderPath = "";

    [MenuItem("Tools/Rename Files Containing 'Top'")]
    private static void ShowWindow()
    {
        GetWindow<TopKeywordRenamer>("Rename 'Top' Files");
    }

    private void OnGUI()
    {
        GUILayout.Label("Folder Path", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        folderPath = EditorGUILayout.TextField(folderPath);
        if (GUILayout.Button("Browse", GUILayout.Width(70)))
        {
            string selected = EditorUtility.OpenFolderPanel("Select Folder", "", "");
            if (!string.IsNullOrEmpty(selected))
                folderPath = selected;
        }
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("Rename Files"))
        {
            if (Directory.Exists(folderPath))
            {
                int renamedCount = 0;
                RenameFilesRecursively(folderPath, ref renamedCount);
                EditorUtility.DisplayDialog("Done", $"Renamed {renamedCount} file(s).", "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Error", "Invalid folder path!", "OK");
            }
        }
    }

    private void RenameFilesRecursively(string directory, ref int renamedCount)
    {
        // Process all files
        foreach (string filePath in Directory.GetFiles(directory))
        {
            string fileName = Path.GetFileName(filePath);
            int index = fileName.IndexOf("Top");

            if (index > 0) // Found "Top" but not at the start
            {
                string newFileName = fileName.Substring(index);
                string newPath = Path.Combine(Path.GetDirectoryName(filePath), newFileName);

                // Only rename if the new name is different
                if (!File.Exists(newPath))
                {
                    File.Move(filePath, newPath);
                    renamedCount++;
                }
                else
                {
                    Debug.LogWarning($"Skipped: {newFileName} already exists.");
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
