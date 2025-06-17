using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEditor.UIElements;

namespace PBA.Utils.Scene.Switch
{
    public class SceneSwitcher : EditorWindow
    {
        private const string SCENE_SWITCHER = "Scene Switcher";
        private const string PLAY_START_SCENE = "Play Start Scene";
        private const string NONE = "None";
        private static string PlayStartScenePrefKey => $"{Application.dataPath.GetHashCode()}_SceneSwitcher_PlayStartScene";

        private Dictionary<string, string> scenePathDict;
        private List<VisualElement> buttonGroupsList;
        private ScrollView scrollView;
        private DropdownField dropdown;

        [MenuItem("Tools/PBUtils/Scene Switcher &s")]
        private static void ShowWindow()
        {
            var window = GetWindow<SceneSwitcher>();
            window.titleContent = new GUIContent(SCENE_SWITCHER);
            window.Show();
        }

        private void CreateGUI()
        {
            GenerateBuildSettingsSceneButtons();
        }

        private void RefreshGUI()
        {
            rootVisualElement.Clear();
            CreateGUI();
        }

        private void GenerateBuildSettingsSceneButtons()
        {
            AddPaddingToVisualElement(rootVisualElement, 8f);

            dropdown = GetSceneDropDown();
            rootVisualElement.Add(dropdown);
            rootVisualElement.Add(new ToolbarSpacer());

            scrollView = new ScrollView();
            rootVisualElement.Add(scrollView);

            buttonGroupsList = new List<VisualElement>();
            scenePathDict = new Dictionary<string, string>();

            // Only use scenes from Build Settings
            var buildScenes = EditorBuildSettings.scenes;

            foreach (var buildScene in buildScenes)
            {
                string scenePath = buildScene.path;
                var sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
                string displayName = sceneName.Length > 15 ? sceneName.Substring(0, 12) + "..." : sceneName;

                if (!scenePathDict.ContainsKey(displayName)) // Avoid duplicates
                {
                    scenePathDict[displayName] = scenePath;

                    var buttonGroup = new VisualElement { style = { flexDirection = FlexDirection.Row } };

                    var sceneButton = new Button { text = displayName, tooltip = scenePath, userData = scenePath, style = { flexGrow = 4 } };
                    sceneButton.clicked += () => OpenScene(scenePath);

                    var locateButton = new Button { text = "Locate", userData = scenePath, style = { flexGrow = 1 } };
                    locateButton.clicked += () => LocateScene(scenePath);

                    buttonGroup.Add(sceneButton);
                    buttonGroup.Add(locateButton);

                    buttonGroupsList.Add(buttonGroup);
                    scrollView.Add(buttonGroup);

                    dropdown.choices.Add(displayName);
                }
            }

            dropdown.RegisterValueChangedCallback(SetPlayStartScene);
            var savedSceneName = EditorPrefs.GetString(PlayStartScenePrefKey);
            dropdown.value = dropdown.choices.Contains(savedSceneName) ? savedSceneName : NONE;

            UpdateButtonStates();
        }


        private static void AddPaddingToVisualElement(VisualElement visualElement, float paddingValue)
        {
            visualElement.style.paddingTop = paddingValue;
            visualElement.style.paddingBottom = paddingValue;
            visualElement.style.paddingLeft = paddingValue;
            visualElement.style.paddingRight = paddingValue;
        }

        private static DropdownField GetSceneDropDown()
        {
            var dropdown = new DropdownField { label = PLAY_START_SCENE };
            dropdown.choices.Add(NONE);
            return dropdown;
        }

        private void OpenScene(string scenePath)
        {
            EditorSceneManager.SaveOpenScenes();
            EditorSceneManager.OpenScene(scenePath);
            EditorApplication.delayCall += UpdateButtonStates;
        }

        private void LocateScene(string scenePath)
        {
            var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
            EditorGUIUtility.PingObject(sceneAsset);
        }

        private void SetPlayStartScene(ChangeEvent<string> changeEvent = null)
        {
            if (changeEvent == null || changeEvent.newValue == NONE)
            {
                EditorSceneManager.playModeStartScene = null;
                EditorPrefs.DeleteKey(PlayStartScenePrefKey);
                return;
            }

            var sceneName = changeEvent.newValue;
            if (scenePathDict.TryGetValue(sceneName, out var scenePath))
            {
                var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
                EditorSceneManager.playModeStartScene = sceneAsset;
                EditorPrefs.SetString(PlayStartScenePrefKey, sceneName);
            }
        }

        private void UpdateButtonStates()
        {
            string activeScenePath = SceneManager.GetActiveScene().path;
            foreach (var buttonGroup in buttonGroupsList)
            {
                var sceneButton = buttonGroup.ElementAt(0) as Button;
                string buttonScenePath = sceneButton.userData as string;
                bool isActiveScene = buttonScenePath == activeScenePath;

                sceneButton.SetEnabled(!isActiveScene);
                sceneButton.style.opacity = isActiveScene ? 0.5f : 1.0f;
            }
        }
    }
}
