#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using AYellowpaper.SerializedCollections;


namespace ContentDelivery
{
    [InitializeOnLoadAttribute]
    [CustomEditor(typeof(ContentInfoCollection))]
    public class ContentInfoCollectionEditor : Editor
    {
        static ContentInfoCollectionEditor()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            // Find the ContentInfoEditor instance and invoke the OnRefreshButtonClick method
            string[] guids = AssetDatabase.FindAssets("t:ContentInfoCollection");

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                Debug.Log($"[ContentInfoCollectionEditor::OnRefreshButtonClick] Found ContentInfo at path: {assetPath}");
                ContentInfoCollection collection = AssetDatabase.LoadAssetAtPath<ContentInfoCollection>(assetPath);
                if (collection != null)
                {
                    OnRefreshButtonClick(collection);
                }
                else
                {
                    Debug.LogWarning("ContentInfoCollectionEditor instance not found. Ensure the editor window is open.");
                }
            }
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            ContentInfoCollection collection = (ContentInfoCollection)target;

            if (GUILayout.Button("Refresh Content Info"))
            {
                OnRefreshButtonClick(collection);
            }
        }

        private static void OnRefreshButtonClick(ContentInfoCollection collection)
        {
            collection.contentInfos.Clear();
            string[] guids = AssetDatabase.FindAssets("t:ContentInfo");

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                Debug.Log($"[ContentInfoCollectionEditor::OnRefreshButtonClick] Found ContentInfo at path: {assetPath}");
                ContentInfo contentInfo = AssetDatabase.LoadAssetAtPath<ContentInfo>(assetPath);
                AddContentInfo(collection, contentInfo);
            }
            EditorUtility.SetDirty(collection);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[ContentInfoCollectionEditor::OnRefreshButtonClick] Added {collection.contentInfos.Count} items to the list.");
        }

        private static void AddContentInfo(ContentInfoCollection collection, ContentInfo info)
        {
            if (!collection.contentInfos.ContainsKey(info.ContentName))
            {
                collection.contentInfos[info.ContentName] = info;
            }
        }
    }
}
#endif