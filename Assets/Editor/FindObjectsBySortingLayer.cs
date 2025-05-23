using UnityEngine;
using UnityEditor;

public class FindObjectsBySortingLayer : EditorWindow
{
    string sortingLayerName = "Default";

    [MenuItem("Tools/Find Sprites by Sorting Layer")]
    public static void ShowWindow()
    {
        GetWindow<FindObjectsBySortingLayer>("Find Sorting Layer");
    }

    void OnGUI()
    {
        GUILayout.Label("Find GameObjects by Sorting Layer", EditorStyles.boldLabel);
        sortingLayerName = EditorGUILayout.TextField("Sorting Layer", sortingLayerName);

        if (GUILayout.Button("Find"))
        {
            FindAllWithSortingLayer(sortingLayerName);
        }
    }

    void FindAllWithSortingLayer(string layerName)
    {
        SpriteRenderer[] allRenderers = GameObject.FindObjectsOfType<SpriteRenderer>();
        int count = 0;

        foreach (var sr in allRenderers)
        {
            if (sr.sortingLayerName == layerName)
            {
                Debug.Log(sr.gameObject.name);
                count++;
            }
        }

        if (count == 0)
        {
            Debug.Log("No GameObjects found ");

        }
    }

}
