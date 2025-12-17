#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Audio;

public class AudioSourceAutoAssigner : EditorWindow
{
    private AudioMixerGroup defaultMixerGroup;

    [MenuItem("Tools/AudioSource Auto Assigner")]
    private static void ShowWindow()
    {
        GetWindow<AudioSourceAutoAssigner>("AudioSource Auto Assigner");
    }

    private void OnGUI()
    {
        GUILayout.Label("Assign MixerGroups to Unassigned AudioSources", EditorStyles.boldLabel);

        defaultMixerGroup = (AudioMixerGroup)EditorGUILayout.ObjectField("Default MixerGroup", defaultMixerGroup,
            typeof(AudioMixerGroup), false);

        if (GUILayout.Button("Process Scene & Prefabs"))
        {
            if (defaultMixerGroup == null)
            {
                Debug.LogError("Please assign both MixerGroups.");
                return;
            }

            ProcessScene();
            ProcessPrefabs();
            Debug.Log("<color=green>AudioSources processed successfully.</color>");
        }
    }

    private void ProcessScene()
    {
        AudioSource[] audioSources = FindObjectsOfType<AudioSource>(true);
        int count = 0;

        foreach (AudioSource audioSource in audioSources)
        {
            if (audioSource.outputAudioMixerGroup != null)
                continue;

            AssignMixerGroup(audioSource);
            count++;
        }

        Debug.Log($"Processed {count} AudioSources in Scene.");
    }

    private void ProcessPrefabs()
    {
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        int count = 0;

        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(path);

            bool prefabModified = false;
            AudioSource[] audioSources = prefabRoot.GetComponentsInChildren<AudioSource>(true);

            foreach (AudioSource audioSource in audioSources)
            {
                if (audioSource.outputAudioMixerGroup != null)
                    continue;

                AssignMixerGroup(audioSource);
                prefabModified = true;
                count++;
            }

            if (prefabModified)
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);

            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        Debug.Log($"Processed {count} AudioSources in Prefabs.");
    }

    private void AssignMixerGroup(AudioSource audioSource)
    {
        Undo.RecordObject(audioSource, "Assign Audio Mixer Group");


            audioSource.outputAudioMixerGroup = defaultMixerGroup;
        

        EditorUtility.SetDirty(audioSource);
    }
}
#endif