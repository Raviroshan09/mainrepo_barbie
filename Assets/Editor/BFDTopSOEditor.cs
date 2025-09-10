using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using BarbieFashionDesigner;


[CustomEditor(typeof(BFDTop_SO))]
public class BFDTopSOEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Draw the default inspector first
        DrawDefaultInspector();

        // Add some spacing
        GUILayout.Space(10);

        // Add a button
        if (GUILayout.Button("Copy Values from Original to All BodyTypes (except textures)"))
        {
            BFDTop_SO myTarget = (BFDTop_SO)target;
            myTarget.CopyOriginalDataToAll();

            // Mark the object dirty so Unity saves the changes
            EditorUtility.SetDirty(myTarget);
        }
        if (GUILayout.Button("Remove All References"))
        {
            //first show a dialog to confirm the action
            if (!EditorUtility.DisplayDialog("Confirm Remove All References", "Are you sure you want to remove all references? This action cannot be undone.", "Yes", "No"))
            {
                return; // User clicked "No", so exit the method
            }
            BFDTop_SO myTarget = (BFDTop_SO)target;
            myTarget.RemoveAllReferences();

            // Mark the object dirty so Unity saves the changes
            EditorUtility.SetDirty(myTarget);
        }

        GUILayout.Space(10);
        if (GUILayout.Button("Locate in Project"))
        {
            Object target = targets[0];
            PingAssetLocation(target);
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
