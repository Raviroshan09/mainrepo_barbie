using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;

public class RenameFilesEditor : EditorWindow
{
    private string folderPath = "";

    [MenuItem("Tools/Rename Files by Path")]
    public static void ShowWindow()
    {
        GetWindow<RenameFilesEditor>("Rename Files by Path");
    }

    void OnGUI()
    {
        GUILayout.Label("Rename Files to img1, img2, ...", EditorStyles.boldLabel);

        folderPath = EditorGUILayout.TextField("Folder Path:", folderPath);

        if (GUILayout.Button("Rename Files"))
        {
            if (Directory.Exists(folderPath))
            {
                RenameFiles(folderPath);
            }
            else
            {
                Debug.LogError("Invalid folder path: " + folderPath);
            }
        }
    }

    void RenameFiles(string path)
    {
        string[] files = Directory.GetFiles(path)
            .Where(f => !Path.GetFileName(f).StartsWith("."))
            .OrderBy(f => f) // optional: sort alphabetically
            .ToArray();

        int count = 1;

        // First pass: rename to temporary names to avoid conflicts
        for (int i = 0; i < files.Length; i++)
        {
            string file = files[i];
            string tempName = Path.Combine(path, $"__temp_{i}{Path.GetExtension(file)}");
            File.Move(file, tempName);
            files[i] = tempName;
        }

        // Second pass: rename to final names
        foreach (string tempFile in files)
        {
            string extension = Path.GetExtension(tempFile);
            string newFileName = $"img{count}{extension}";
            string newFilePath = Path.Combine(path, newFileName);

            try
            {
                File.Move(tempFile, newFilePath);
                count++;
            }
            catch (IOException ex)
            {
                Debug.LogError($"Failed to rename: {tempFile} -> {newFilePath} \n{ex.Message}");
            }
        }

        Debug.Log($"Renamed {count - 1} files in: {path}");
    }

}
