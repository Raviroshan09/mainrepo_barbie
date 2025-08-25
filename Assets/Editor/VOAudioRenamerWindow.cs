using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BarbieFashionDesigner
{
    public class VOAudioRenamerWindow : EditorWindow
    {
        private Dictionary<VO_Enum, List<AudioClip>> voAudioClips = new();
        private Vector2 scrollPos;
        public string prefix = "en";
        private string searchFilter = "";
        private List<VO_Enum> filteredEnums = new();
        private bool isSearchActive = false;

        [MenuItem("Tools/VO Audio Renamer")]
        public static void ShowWindow()
        {
            GetWindow<VOAudioRenamerWindow>("VO Audio Renamer");
        }

        private void OnEnable()
        {
            // Initialize all enums in the dictionary to prevent null reference issues
            InitializeAllEnums();
            UpdateFilteredEnums();
        }

        private void InitializeAllEnums()
        {
            var allEnums = System.Enum.GetValues(typeof(VO_Enum)).Cast<VO_Enum>().ToList();
            foreach (var voEnum in allEnums)
            {
                if (!voAudioClips.ContainsKey(voEnum))
                {
                    voAudioClips[voEnum] = new List<AudioClip>();
                }
            }
        }

        private void UpdateFilteredEnums()
        {
            var allEnums = System.Enum.GetValues(typeof(VO_Enum)).Cast<VO_Enum>().ToList();

            if (string.IsNullOrEmpty(searchFilter))
            {
                filteredEnums = allEnums;
                isSearchActive = false;
            }
            else
            {
                filteredEnums = allEnums.Where(e =>
                e.ToString().ToLower().Contains(searchFilter.ToLower())
                ).ToList();
                isSearchActive = true;
            }
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Voice Over Audio Mapper", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            // Prefix field
            prefix = EditorGUILayout.TextField("Prefix", prefix);
            EditorGUILayout.Space();

            // Search field
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Search Enums:", GUILayout.Width(100));

            GUI.SetNextControlName("SearchField");
            EditorGUI.BeginChangeCheck();
            searchFilter = EditorGUILayout.TextField(searchFilter);
            if (EditorGUI.EndChangeCheck())
            {
                UpdateFilteredEnums();
            }

            if (GUILayout.Button("Clear", GUILayout.Width(50)))
            {
                searchFilter = "";
                UpdateFilteredEnums();
                GUI.FocusControl(null); // Remove focus from search field
            }
            EditorGUILayout.EndHorizontal();

            // Show search status with total assigned clips info
            int totalAssignedClips = voAudioClips.Values.Sum(clips => clips.Count(clip => clip != null));
            int filteredAssignedClips = filteredEnums.Sum(voEnum =>
            voAudioClips.ContainsKey(voEnum) ? voAudioClips[voEnum].Count(clip => clip != null) : 0);

            if (isSearchActive)
            {
                EditorGUILayout.HelpBox($"Showing {filteredEnums.Count} enum(s) matching '{searchFilter}' " +
                $"(Total clips in project: {totalAssignedClips}, Filtered: {filteredAssignedClips})", MessageType.Info);
            }
            else
            {
                EditorGUILayout.HelpBox($"Showing all {filteredEnums.Count} enum(s) " +
                $"(Total assigned clips: {totalAssignedClips})", MessageType.None);
            }

            EditorGUILayout.Space();

            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            // Show filtered enums
            foreach (VO_Enum voEnum in filteredEnums)
            {
                // Highlight the enum name if it matches search
                GUIStyle enumStyle = EditorStyles.boldLabel;
                if (isSearchActive)
                {
                    // Create a temporary style with background color for highlighted items
                    enumStyle = new GUIStyle(EditorStyles.boldLabel);
                    enumStyle.normal.background = MakeTex(1, 1, new Color(0.3f, 0.7f, 1f, 0.2f));
                }

                // Show enum name with clip count
                int clipCount = voAudioClips[voEnum].Count(clip => clip != null);
                string enumLabel = clipCount > 0 ? $"{voEnum} ({clipCount} clips)" : voEnum.ToString();
                EditorGUILayout.LabelField(enumLabel, enumStyle);

                var clips = voAudioClips[voEnum];
                int removeIndex = -1;

                for (int i = 0; i < clips.Count; i++)
                {
                    EditorGUILayout.BeginHorizontal();
                    clips[i] = (AudioClip)EditorGUILayout.ObjectField($"Clip {i + 1}", clips[i], typeof(AudioClip), false);
                    if (GUILayout.Button("X", GUILayout.Width(20)))
                        removeIndex = i;
                    EditorGUILayout.EndHorizontal();
                }

                if (removeIndex >= 0)
                    clips.RemoveAt(removeIndex);

                EditorGUILayout.Space(5);

                // Enhanced drag-and-drop area
                Rect dropArea = GUILayoutUtility.GetRect(0, 40, GUILayout.ExpandWidth(true));

                // Make the drop area more visible
                Color originalColor = GUI.backgroundColor;
                GUI.backgroundColor = new Color(0.8f, 1f, 0.8f, 0.3f);
                GUI.Box(dropArea, $"📁 Drop audio files here for {voEnum.ToString()}\n({clips.Count(c => c != null)} files assigned)");
                GUI.backgroundColor = originalColor;

                Event evt = Event.current;
                if (evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform)
                {
                    if (dropArea.Contains(evt.mousePosition))
                    {
                        DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                        if (evt.type == EventType.DragPerform)
                        {
                            DragAndDrop.AcceptDrag();

                            foreach (Object dragged in DragAndDrop.objectReferences)
                            {
                                if (dragged is AudioClip clip && !clips.Contains(clip))
                                    clips.Add(clip);
                            }
                            evt.Use();
                        }
                    }
                }

                // Add a button to quickly add empty slots
                if (clips.Count == 0)
                {
                    if (GUILayout.Button("+ Add Audio Clip Slot", GUILayout.Height(20)))
                    {
                        clips.Add(null);
                    }
                }

                EditorGUILayout.Space(15);

                // Add a separator line between enums
                Rect separatorRect = GUILayoutUtility.GetRect(0, 1, GUILayout.ExpandWidth(true));
                EditorGUI.DrawRect(separatorRect, new Color(0.5f, 0.5f, 0.5f, 0.3f));
                EditorGUILayout.Space(10);
            }

            // Show message if no results found
            if (isSearchActive && filteredEnums.Count == 0)
            {
                EditorGUILayout.HelpBox($"No enums found matching '{searchFilter}'", MessageType.Warning);
            }

            EditorGUILayout.EndScrollView();

            GUILayout.Space(10);

            // Show rename button with count info
            int enumsWithClips = voAudioClips.Count(kv => kv.Value.Any(clip => clip != null));
            string buttonText = $"Rename All Audio Files ({enumsWithClips} enums with clips, {totalAssignedClips} total clips)";

            if (GUILayout.Button(buttonText, GUILayout.Height(30)))
            {
                RenameAudioClips();
            }

            // Add additional buttons for convenience
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Clear All Assignments"))
            {
                if (EditorUtility.DisplayDialog("Clear All Assignments",
                "Are you sure you want to clear all audio clip assignments?", "Yes", "Cancel"))
                {
                    foreach (var clips in voAudioClips.Values)
                    {
                        clips.Clear();
                    }
                }
            }

            if (GUILayout.Button("Show Only Assigned"))
            {
                // Filter to show only enums that have clips assigned
                var assignedEnums = voAudioClips.Where(kv => kv.Value.Any(clip => clip != null))
                .Select(kv => kv.Key).ToList();

                if (assignedEnums.Count > 0)
                {
                    filteredEnums = assignedEnums;
                    isSearchActive = true;
                    searchFilter = ""; // Clear search but keep filtered view
                }
            }

            if (GUILayout.Button("Show All"))
            {
                searchFilter = "";
                UpdateFilteredEnums();
            }
            EditorGUILayout.EndHorizontal();

            // Add shortcut info
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("💡 Tip: Use Ctrl+F to focus search field", EditorStyles.miniLabel);
        }

        private void OnDestroy()
        {
            // Clean up the temporary texture
            if (backgroundTex != null)
            {
                DestroyImmediate(backgroundTex);
            }
        }

        // Handle keyboard shortcuts
        private void Update()
        {
            // Handle Ctrl+F to focus search
            if (Event.current != null && Event.current.type == EventType.KeyDown)
            {
                if (Event.current.control && Event.current.keyCode == KeyCode.F)
                {
                    GUI.FocusControl("SearchField");
                    Event.current.Use();
                }
            }
        }

        private static Texture2D backgroundTex;
        private static Texture2D MakeTex(int width, int height, Color col)
        {
            if (backgroundTex == null)
            {
                Color[] pix = new Color[width * height];
                for (int i = 0; i < pix.Length; i++)
                    pix[i] = col;

                backgroundTex = new Texture2D(width, height);
                backgroundTex.SetPixels(pix);
                backgroundTex.Apply();
            }
            return backgroundTex;
        }

        private void RenameAudioClips()
        {
            int renamedCount = 0;
            int totalClips = 0;

            // Process ALL enums that have clips assigned, regardless of search filter
            var enumsToProcess = voAudioClips.Where(kv => kv.Value.Any(clip => clip != null)).ToList();

            foreach (var kvp in enumsToProcess)
            {
                var voEnum = kvp.Key;
                var clips = kvp.Value.Where(clip => clip != null).ToList(); // Only process non-null clips
                totalClips += clips.Count;

                for (int i = 0; i < clips.Count; i++)
                {
                    AudioClip clip = clips[i];
                    if (clip == null) continue;

                    string path = AssetDatabase.GetAssetPath(clip);
                    string nameWithoutExtension = Path.GetFileNameWithoutExtension(path);
                    string extension = Path.GetExtension(path);
                    string directory = Path.GetDirectoryName(path);
                    string baseName = prefix + "__" + voEnum.ToString() + "__" + nameWithoutExtension;

                    string newName = baseName;// (i == 0) ? baseName : $"{baseName}_{i + 1}";
                    string newPath = Path.Combine(directory, newName + extension);

                    if (AssetDatabase.RenameAsset(path, newName) == string.Empty)
                    {
                        renamedCount++;
                    }
                    else
                    {
                        Debug.LogWarning($"Could not rename {clip.name} to {newName}");
                    }
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string message = $"Renamed {renamedCount} out of {totalClips} audio clips across {enumsToProcess.Count} enum categories.";
            Debug.Log(message);
            EditorUtility.DisplayDialog("Rename Complete", message, "OK");
        }
    }

}
