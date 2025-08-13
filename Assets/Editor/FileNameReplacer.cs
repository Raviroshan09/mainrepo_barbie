using UnityEngine;
using UnityEditor;
using System.IO;

public class FileNameReplacer : EditorWindow
{
    private string folderPath = "";
    private string findText = "Multiply";
    private string replaceText = "Shadow";

    [MenuItem("Tools/Rename Part of File Name")]
    private static void ShowWindow()
    {
        GetWindow<FileNameReplacer>("Rename Part of File Name");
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

        GUILayout.Space(10);

        findText = EditorGUILayout.TextField("Find Text", findText);
        replaceText = EditorGUILayout.TextField("Replace With", replaceText);

        GUILayout.Space(10);

        if (GUILayout.Button("Rename Files"))
        {
            if (Directory.Exists(folderPath))
            {
                int renamedCount = 0;
                RenameFilesRecursively(folderPath, ref renamedCount);
                AssetDatabase.Refresh();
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
        // Process files
        foreach (string filePath in Directory.GetFiles(directory))
        {
            string fileName = Path.GetFileName(filePath);
            if (fileName.Contains(findText))
            {
                string newFileName = fileName.Replace(findText, replaceText);
                string newPath = Path.Combine(Path.GetDirectoryName(filePath), newFileName);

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

        // Process subdirectories
        foreach (string subDir in Directory.GetDirectories(directory))
        {
            RenameFilesRecursively(subDir, ref renamedCount);
        }
    }
}
