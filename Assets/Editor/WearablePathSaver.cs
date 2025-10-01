using UnityEngine;
using UnityEditor;
using System.IO;
using BarbieFashionDesigner;

public class WearablePathSaver : EditorWindow
{
    private DefaultAsset mainFolder; // Folder you drag & drop

    [MenuItem("Tools/BFD/Save Wearable Asset Paths")]
    public static void ShowWindow()
    {
        GetWindow<WearablePathSaver>("Wearable Path Saver");
    }

    private void OnGUI()
    {
        GUILayout.Label("Save Asset Paths for Wearables", EditorStyles.boldLabel);

        mainFolder = (DefaultAsset)EditorGUILayout.ObjectField("Main SO Folder", mainFolder, typeof(DefaultAsset), false);

        if (GUILayout.Button("Process ScriptableObjects"))
        {
            if (mainFolder != null)
            {
                ProcessFolder(mainFolder);
            }
            else
            {
                EditorUtility.DisplayDialog("Error", "Please assign a folder first.", "OK");
            }
        }
    }

    private void ProcessFolder(DefaultAsset folder)
    {
        string folderPath = AssetDatabase.GetAssetPath(folder);

        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            EditorUtility.DisplayDialog("Error", "The selected object is not a folder!", "OK");
            return;
        }

        // Search for all assets under this folder
        string[] guids = AssetDatabase.FindAssets("t:BFDWearableBaseSO", new[] { folderPath });

        int processedCount = 0;

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            BFDWearableBaseSO so = AssetDatabase.LoadAssetAtPath<BFDWearableBaseSO>(assetPath);

            if (so != null)
            {
                so.SaveAssetsPath(); // Call your function
                EditorUtility.SetDirty(so); // Mark asset dirty for saving
                processedCount++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Done", $"Processed {processedCount} ScriptableObjects.", "OK");
    }
}
