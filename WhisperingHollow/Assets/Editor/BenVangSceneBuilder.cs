using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class BenVangSceneBuilder
{
    const string ScenePath = "Assets/Scenes/BenVang_Playtest.unity";
    static BenVangSceneBuilder()
    {
        EditorApplication.delayCall += EnsureSceneExists;
    }
    static void EnsureSceneExists()
    {
        if (!EditorApplication.isPlaying && !File.Exists(ScenePath)) BuildPlayableSlice();
    }
    [MenuItem("Bến Vắng/Build or Reset Playtest Scene")]
    public static void BuildPlayableSlice()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Bến Vắng · Playable Slice");
        root.AddComponent<BenVangPlaytest>();
        EditorSceneManager.SaveScene(scene, ScenePath);
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("Bến Vắng playtest scene created. Open Assets/Scenes/BenVang_Playtest and press Play.");
    }
}
