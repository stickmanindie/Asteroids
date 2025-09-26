using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace stickin
{
    [CustomEditor(typeof(AppConfig))]
    public class AppDataEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var appData = target as AppConfig;

            if (GUILayout.Button("Set games scenes in Build Settings"))
            {
                SetScenesInSettings(appData);
                
                var scenePath = EditorBuildSettings.scenes[0].path;
                EditorSceneManager.OpenScene(scenePath);
            }
        }

        private void SetScenesInSettings(AppConfig appConfig)
        {
            var scenesPaths = GetScenes(appConfig);

            var editorBuildSettingsScenes = new List<EditorBuildSettingsScene>();
            foreach (var path in scenesPaths)
                editorBuildSettingsScenes.Add(new EditorBuildSettingsScene(path, true));

            EditorBuildSettings.scenes = editorBuildSettingsScenes.ToArray();
            Debug.Log("Set games scenes in Build Settings - SUCCESS");
        }
        
        public static string[] GetScenes(AppConfig appConfig)
        {
            var result = new string[appConfig.ScenesMobile.Length];

            Debug.Log("__________________________________________");
            Debug.Log("SCENES:");
            for (var i = 0; i < result.Length; i++)
            {
                result[i] = AssetDatabase.GetAssetPath(appConfig.ScenesMobile[i]);
                Debug.Log(result[i]);
            }

            Debug.Log("__________________________________________");

            return result;
        }
    }
}