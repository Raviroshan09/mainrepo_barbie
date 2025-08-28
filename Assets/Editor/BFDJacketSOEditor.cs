using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using BarbieFashionDesigner;

[CustomEditor(typeof(BFDJacket_SO))]
public class BFDJacketSOEditor : Editor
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
            BFDJacket_SO myTarget = (BFDJacket_SO)target;
            myTarget.CopyOriginalDataToAll();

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
