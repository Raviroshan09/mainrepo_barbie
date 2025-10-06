using UnityEngine;
using UnityEditor;
using System.Reflection;
using BarbieFashionDesigner;
public class ExecuteSetBundleNameWindow : EditorWindow
{
    [MenuItem("Tools/Execute SetBundleName on All Wearables")]
    public static void ShowWindow()
    {
        GetWindow<ExecuteSetBundleNameWindow>("Set Bundle Names");
    }

    private void OnGUI()
    {
        GUILayout.Label("Execute 'SetBundleName' on all derived Wearables", EditorStyles.boldLabel);

        if (GUILayout.Button("Execute on All Derived SOs"))
        {
            ExecuteSetBundleNameOnAll();
        }
    }

    private void ExecuteSetBundleNameOnAll()
    {
        // Find all assets of type BFDWearableBaseSO
        string[] guids = AssetDatabase.FindAssets("t:BFDWearableBaseSO");

        int count = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var so = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);

            if (so == null) continue;

            // Only derived types (skip base class itself if needed)
            if (so.GetType() == typeof(BFDWearableBaseSO)) continue;

            // Call SetBundleName() via reflection
            MethodInfo method = so.GetType().GetMethod("SetBundleName", BindingFlags.Public | BindingFlags.Instance);
            if (method != null)
            {
                method.Invoke(so, null);
                count++;
            }
        }

        Debug.Log($"✅ Executed 'SetBundleName' on {count} derived ScriptableObjects.");
    }
}
