using System.IO;
using MatchThree.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MatchThree.EditorTools
{
    /// <summary>Creates the level assets and a ready-to-play scene from the menu.</summary>
    public static class MatchThreeSetup
    {
        private const string LevelFolder = "Assets/Levels";
        private const string SceneFolder = "Assets/Scenes";
        private const string ScenePath = SceneFolder + "/Match3.unity";

        // Width, height, moves, target score.
        private static readonly int[][] LevelSettings =
        {
            new[] { 7, 7, 18, 1200 },
            new[] { 8, 8, 20, 1700 },
            new[] { 8, 8, 18, 1800 },
            new[] { 7, 9, 18, 2000 },
            new[] { 8, 9, 16, 2200 }
        };

        [MenuItem("Tools/Match-3/Create Game Scene")]
        public static void CreateGameScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Directory.CreateDirectory(LevelFolder);
            Directory.CreateDirectory(SceneFolder);
            AssetDatabase.Refresh();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var game = new GameObject("Game");
            var controller = new SerializedObject(game.AddComponent<GameController>());
            SerializedProperty levels = controller.FindProperty("levels");
            levels.arraySize = LevelSettings.Length;
            for (int i = 0; i < LevelSettings.Length; i++)
                levels.GetArrayElementAtIndex(i).objectReferenceValue = GetOrCreateLevel(i);
            controller.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("Match-3 scene is ready. Press Play.");
        }

        private static LevelData GetOrCreateLevel(int index)
        {
            string path = $"{LevelFolder}/Level {index + 1}.asset";
            var level = AssetDatabase.LoadAssetAtPath<LevelData>(path);
            if (level != null)
                return level;

            level = ScriptableObject.CreateInstance<LevelData>();
            AssetDatabase.CreateAsset(level, path);

            int[] settings = LevelSettings[index];
            var serialized = new SerializedObject(level);
            serialized.FindProperty("width").intValue = settings[0];
            serialized.FindProperty("height").intValue = settings[1];
            serialized.FindProperty("moves").intValue = settings[2];
            serialized.FindProperty("targetScore").intValue = settings[3];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return level;
        }
    }
}
