#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Creates the starter scene/build entry the first time the project is opened.</summary>
[InitializeOnLoad]
static class PiratesFortuneProjectSetup
{
    const string ScenePath = "Assets/Scenes/TropicalShowcase.unity";

    static PiratesFortuneProjectSetup() => EditorApplication.delayCall += EnsureStarterScene;

    static void EnsureStarterScene()
    {
        PlayerSettings.productName = "Pirate's Fortune";
        PlayerSettings.companyName = "Independent Studio";
        if (!File.Exists(ScenePath))
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Pirate's Fortune — Tropical Showcase").AddComponent<IslandShowcaseBuilder>();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        var scenes = EditorBuildSettings.scenes;
        foreach (var entry in scenes) if (entry.path == ScenePath) return;
        var updated = new EditorBuildSettingsScene[scenes.Length + 1];
        scenes.CopyTo(updated, 0);
        updated[scenes.Length] = new EditorBuildSettingsScene(ScenePath, true);
        EditorBuildSettings.scenes = updated;
    }
}
#endif

