using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ScriptableObject), true)]
[CanEditMultipleObjects]
public class ScriptableObjectLocationPing : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        // Only show button if exactly one asset is selected
        if (targets.Length == 1)
        {
            GUILayout.Space(20);
            if (GUILayout.Button("Locate in Project"))
            {
                // Ping the asset location in the Project window
                Object target = targets[0];
                PingAssetLocation(target);
            }

        }
        else if (targets.Length > 1)
        {
            // Optional: Display a helpful note (or remove this block if not needed)
            EditorGUILayout.HelpBox("Select only one asset to use 'Show in Project'.", MessageType.Info);
        }
    }

    private void PingAssetLocation(Object obj)
    {
        string path = AssetDatabase.GetAssetPath(obj);
        if (!string.IsNullOrEmpty(path))
        {
            EditorGUIUtility.PingObject(obj);
            Debug.Log($"Asset Path: {path}", obj);
        }
        else
        {
            Debug.LogWarning("Could not find asset path.");
        }
    }
}
