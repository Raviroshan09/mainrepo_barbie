using UnityEditor;
using UnityEngine;
using UnityEngine.U2D.Animation;
using System.Collections.Generic;

public class SpriteSkinBoneTransferWindow : EditorWindow
{
    Transform characterBoneRoot;
    Transform clothPrefabRoot;

    [MenuItem("Tools/SpriteSkin Bone Transfer")]
    public static void ShowWindow()
    {
        GetWindow<SpriteSkinBoneTransferWindow>("SpriteSkin Bone Transfer");
    }

    void OnGUI()
    {
        GUILayout.Label("Assign Character & Cloth Prefab Root", EditorStyles.boldLabel);

        characterBoneRoot = (Transform)EditorGUILayout.ObjectField("Character Bone Root", characterBoneRoot, typeof(Transform), true);
        clothPrefabRoot = (Transform)EditorGUILayout.ObjectField("Cloth Prefab Root", clothPrefabRoot, typeof(Transform), true);

        if (GUILayout.Button("Transfer Bones to All SpriteSkins"))
        {
            TransferBones();
        }
    }

    void TransferBones()
    {
        if (characterBoneRoot == null || clothPrefabRoot == null)
        {
            Debug.LogError("Please assign both character bone root and cloth prefab root.");
            return;
        }

        // Create a bone map from character skeleton
        Dictionary<string, Transform> characterBoneMap = new Dictionary<string, Transform>();
        foreach (Transform t in characterBoneRoot.GetComponentsInChildren<Transform>(true))
        {
            if (!characterBoneMap.ContainsKey(t.name))
                characterBoneMap[t.name] = t;
        }

        // Find all SpriteSkin components inside the cloth prefab
        SpriteSkin[] clothSpriteSkins = clothPrefabRoot.GetComponentsInChildren<SpriteSkin>(true);
        if (clothSpriteSkins.Length == 0)
        {
            Debug.LogWarning("No SpriteSkin components found under cloth prefab root.");
            return;
        }

        foreach (SpriteSkin spriteSkin in clothSpriteSkins)
        {
            Debug.Log($"Processing SpriteSkin: {spriteSkin.gameObject.name}");

            Transform[] oldBones = spriteSkin.boneTransforms;
            List<Transform> newBones = new List<Transform>();

            foreach (Transform oldBone in oldBones)
            {
                if (characterBoneMap.TryGetValue(oldBone.name, out var newBone))
                    newBones.Add(newBone);
                else
                {
                    Debug.LogWarning($"Bone '{oldBone.name}' not found in character bones.");
                    newBones.Add(null);
                }
            }

            // SerializedObject to override rootBone and boneTransforms
            SerializedObject so = new SerializedObject(spriteSkin);
            so.FindProperty("m_RootBone").objectReferenceValue = characterBoneRoot;

            SerializedProperty bonesArray = so.FindProperty("m_BoneTransforms");
            bonesArray.arraySize = newBones.Count;
            for (int i = 0; i < newBones.Count; i++)
            {
                bonesArray.GetArrayElementAtIndex(i).objectReferenceValue = newBones[i];
            }

            spriteSkin.autoRebind = true;

            so.ApplyModifiedProperties();
        }

        Debug.Log("✅ All SpriteSkins updated with character bones.");
    }
}
