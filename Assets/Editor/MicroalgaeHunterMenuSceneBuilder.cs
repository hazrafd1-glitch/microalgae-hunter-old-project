using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Creates a lightweight standalone menu scene and places it first in Build Settings.
/// </summary>
public static class MicroalgaeHunterMenuSceneBuilder
{
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string FieldScenePath = "Assets/Scenes/Sarawak/SarawakFieldScene.unity";
    public static bool LastCreationSucceeded { get; private set; }

    [MenuItem("Microalgae Hunter/Build/Create Main Menu Scene")]
    public static void CreateMainMenuScene()
    {
        LastCreationSucceeded = false;
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Exit Play Mode First",
                "Stop Play Mode before creating or replacing the MainMenu scene. No scene changes have been made.",
                "OK");
            return;
        }
        if (File.Exists(MenuScenePath) &&
            !EditorUtility.DisplayDialog("Replace Main Menu Scene?",
                "A MainMenu scene already exists. Replace it with the lightweight Microalgae Hunter menu?",
                "Replace", "Cancel"))
            return;

        string folder = Path.GetDirectoryName(MenuScenePath);
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "MainMenu";

        GameObject cameraObject = new GameObject("Main Menu Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.018f, 0.055f, 0.052f);
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        cameraObject.tag = "MainCamera";
        cameraObject.AddComponent<AudioListener>();

        GameObject menuObject = new GameObject("Microalgae Hunter Menu");
        menuObject.AddComponent<MicroalgaeHunterMenuController>();

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.10f, 0.18f, 0.16f);

        EditorSceneManager.SaveScene(scene, MenuScenePath);

        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();
        buildScenes.Add(new EditorBuildSettingsScene(MenuScenePath, true));
        if (File.Exists(FieldScenePath))
            buildScenes.Add(new EditorBuildSettingsScene(FieldScenePath, true));

        foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
        {
            if (existing.path == MenuScenePath || existing.path == FieldScenePath)
                continue;
            buildScenes.Add(existing);
        }
        EditorBuildSettings.scenes = buildScenes.ToArray();
        LastCreationSucceeded = true;

        EditorUtility.DisplayDialog("Main Menu Created",
            "The lightweight MainMenu scene has been saved and placed first in Build Settings. " +
            (File.Exists(FieldScenePath)
                ? "The Sarawak field scene was also added. You can now enter the field from the menu."
                : "The Sarawak field scene is not present yet. Build and save SarawakFieldScene, then run this command again to add it to Build Settings."),
            "OK");
    }
}
