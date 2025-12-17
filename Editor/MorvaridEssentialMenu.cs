using UnityEditor;
using UnityEngine;

namespace MorvaridEssential
{
    public static class MorvaridEssentialMenu
    {
        private const string RootFolder = "Assets";
        private const string ResourcesFolder = RootFolder + "/Resources";

        private const string AssetPath =
            ResourcesFolder + "/MorvaridEssentialSetting.asset";

        [MenuItem("Tools/Morvarid Essentials/Settings")]
        public static void OpenOrCreateSettings()
        {
            var settings =
                AssetDatabase.LoadAssetAtPath<MorvaridEssential.MorvaridSoundSetting>(AssetPath);

            if (settings == null)
            {
                CreateFoldersIfNeeded();

                settings = ScriptableObject.CreateInstance<MorvaridSoundSetting>();
                AssetDatabase.CreateAsset(settings, AssetPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            Selection.activeObject = settings;
            EditorGUIUtility.PingObject(settings);
        }

        private static void CreateFoldersIfNeeded()
        {
            if (!AssetDatabase.IsValidFolder(RootFolder))
                AssetDatabase.CreateFolder("Assets", "MorvaridEssentials");

            if (!AssetDatabase.IsValidFolder(ResourcesFolder))
                AssetDatabase.CreateFolder(RootFolder, "Resources");
        }
    }
}