using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace BarbieFashionDesinger
{
    [CanEditMultipleObjects]  // ✅ Enables multi-object editing
    [CustomEditor(typeof(BFDSortingLayer))]
    public class BFDSortingLayerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            if (GUILayout.Button("Apply Sorting Order"))
            {
                foreach (Object targetObj in targets)  // ✅ Handle all selected objects
                {
                    BFDSortingLayer sorter = (BFDSortingLayer)targetObj;
                    sorter.Setup_SortingOrder();

                    EditorUtility.SetDirty(sorter.gameObject);
                    EditorSceneManager.MarkSceneDirty(sorter.gameObject.scene);
                }
            }
        }
    }
}
