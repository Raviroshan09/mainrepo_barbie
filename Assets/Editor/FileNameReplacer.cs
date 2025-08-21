using UnityEngine;
using UnityEditor;
using System.IO;

public class FileNameReplacer : EditorWindow
{
    private string folderPath = "";
    private DefaultAsset folderAsset; // <-- Drag and drop folder here
    private string findText = "Multiply";
    private string replaceText = "Shadow";

    [MenuItem("Tools/Rename Part of File Name")]
    private static void ShowWindow()
    {
        GetWindow<FileNameReplacer>("Rename Part of File Name");
    }

    private void OnGUI()
    {
        GUILayout.Label("Folder Selection", EditorStyles.boldLabel);

        // Drag & Drop field for folder
        folderAsset = (DefaultAsset)EditorGUILayout.ObjectField("Folder", folderAsset, typeof(DefaultAsset), false);

        if (folderAsset != null)
        {
            string assetPath = AssetDatabase.GetAssetPath(folderAsset);
            if (AssetDatabase.IsValidFolder(assetPath))
            {
                folderPath = Path.GetFullPath(assetPath);
            }
            else
            {
                EditorGUILayout.HelpBox("Please select a valid folder.", MessageType.Warning);
            }
        }

        GUILayout.Space(5);
        GUILayout.Label("Or Enter Path Manually", EditorStyles.miniBoldLabel);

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
                AssetDatabase.SaveAssets();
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

                string assetPath = filePath.Replace(Application.dataPath, "Assets");
                string newAssetPath = Path.Combine(Path.GetDirectoryName(assetPath), newFileName);

                // Rename inside Unity if it's a ScriptableObject asset
                Object assetObj = AssetDatabase.LoadAssetAtPath<Object>(assetPath);
                if (assetObj is ScriptableObject)
                {
                    AssetDatabase.RenameAsset(assetPath, Path.GetFileNameWithoutExtension(newFileName));
                    renamedCount++;
                }
                else
                {
                    // If not a ScriptableObject, just rename the file on disk
                    string newDiskPath = Path.Combine(Path.GetDirectoryName(filePath), newFileName);
                    if (!File.Exists(newDiskPath))
                    {
                        File.Move(filePath, newDiskPath);
                        renamedCount++;
                    }
                    else
                    {
                        Debug.LogWarning($"Skipped: {newFileName} already exists.");
                    }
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
