using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using BarbieFashionDesigner;

public class WearableThumbnailAssigner : EditorWindow
{
    private DefaultAsset scriptableFolder; // Folder containing SOs
    private DefaultAsset thumbnailFolder;  // Folder containing sprites

    [MenuItem("Tools/Wearables/Thumbnail Assigner")]
    private static void ShowWindow()
    {
        var window = GetWindow<WearableThumbnailAssigner>();
        window.titleContent = new GUIContent("Thumbnail Assigner");
        window.Show();
    }

    private void OnGUI()
    {
        GUILayout.Label("Assign Thumbnails to Wearables", EditorStyles.boldLabel);

        scriptableFolder = (DefaultAsset)EditorGUILayout.ObjectField("Scriptable Folder", scriptableFolder, typeof(DefaultAsset), false);
        thumbnailFolder = (DefaultAsset)EditorGUILayout.ObjectField("Thumbnail Folder", thumbnailFolder, typeof(DefaultAsset), false);

        if (GUILayout.Button("Assign Thumbnails"))
        {
            AssignThumbnails();
        }
    }

    private void AssignThumbnails()
    {
        if (scriptableFolder == null || thumbnailFolder == null)
        {
            Debug.LogError("Please assign both folders.");
            return;
        }

        string soPath = AssetDatabase.GetAssetPath(scriptableFolder);
        string thumbPath = AssetDatabase.GetAssetPath(thumbnailFolder);

        // Load all SOs
        var soGUIDs = AssetDatabase.FindAssets("t:ScriptableObject", new[] { soPath });
        var soList = soGUIDs
            .Select(g => AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(g)))
            .OfType<BFDWearableBaseSO>()
            .OrderBy(o => o.name) // Keep consistent order
            .ToList();

        // Load all Sprites
        var spriteGUIDs = AssetDatabase.FindAssets("t:Sprite", new[] { thumbPath });
        var spriteList = spriteGUIDs
            .Select(g => AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(g)))
            .OrderBy(o => o.name) // Keep consistent order
            .ToList();

        if (soList.Count != spriteList.Count)
        {
            Debug.LogError($"Count mismatch! SOs: {soList.Count}, Sprites: {spriteList.Count}");
            return;
        }

        Undo.RecordObjects(soList.ToArray(), "Assign Thumbnails");

        for (int i = 0; i < soList.Count; i++)
        {
            soList[i].Set_Thumbnail_Sprite(spriteList[i]);
            EditorUtility.SetDirty(soList[i]);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"✅ Assigned {soList.Count} thumbnails successfully!");
    }
}
