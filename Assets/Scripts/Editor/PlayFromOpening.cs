using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
static class PlayFromOpening
{
    const string Opening = "Assets/Scenes/Opening.unity";

    static readonly string[] Required =
    {
        Opening,
        "Assets/Scenes/Diner.unity",
        "Assets/Scenes/TrackDemo.unity"
    };

    static PlayFromOpening()
    {
        EnsureScenes();
        SceneAsset scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Opening);
        if (scene != null)
            EditorSceneManager.playModeStartScene = scene;
    }

    static void EnsureScenes()
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool changed = false;

        for (int i = 0; i < Required.Length; i++)
        {
            int index = scenes.FindIndex(scene => scene.path == Required[i]);
            if (index == i && scenes[i].enabled)
                continue;

            EditorBuildSettingsScene entry = index >= 0
                ? scenes[index]
                : new EditorBuildSettingsScene(Required[i], true);

            if (index >= 0)
                scenes.RemoveAt(index);

            entry.enabled = true;
            scenes.Insert(i, entry);
            changed = true;
        }

        if (changed)
            EditorBuildSettings.scenes = scenes.ToArray();
    }
}
