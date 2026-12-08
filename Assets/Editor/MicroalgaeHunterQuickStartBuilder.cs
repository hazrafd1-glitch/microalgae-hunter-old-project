using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Runs the existing scene-generation steps in the correct order for a fast first playable demo.
/// This is an Editor workflow shortcut; it does not produce a standalone executable.
/// </summary>
public static class MicroalgaeHunterQuickStartBuilder
{
    private const string FieldScenePath = "Assets/Scenes/Sarawak/SarawakFieldScene.unity";
    private const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
    private const string PlayerName = "Sarawak Field Player";

    [MenuItem("Microalgae Hunter/Build/Build Complete Playable Demo", false, 0)]
    public static void BuildCompletePlayableDemo()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Exit Play Mode First",
                "Stop Play Mode before generating or validating demo scenes. No scene-generation steps have been run.",
                "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog(
            "Build Complete Playable Demo",
            "This runs the Sarawak environment generator, adds the first-person player and field samples, then creates the title menu and Build Settings entries. Existing original sample scenes are preserved. Unity may take a while to generate terrain and import assets.",
            "Build Demo", "Cancel"))
            return;

        SarawakFieldSceneBuilder.BuildScene();
        if (!SarawakFieldSceneBuilder.LastBuildSucceeded || !File.Exists(FieldScenePath))
        {
            EditorUtility.DisplayDialog("Demo Setup Stopped",
                "The Sarawak field scene was not created. Check the previous Unity dialog and Console, then try again.",
                "OK");
            return;
        }

        Scene fieldScene = SceneManager.GetActiveScene();
        if (fieldScene.path != FieldScenePath)
            fieldScene = EditorSceneManager.OpenScene(FieldScenePath, OpenSceneMode.Single);

        if (Object.FindFirstObjectByType<Terrain>() == null)
        {
            EditorUtility.DisplayDialog("Demo Setup Stopped",
                "The generated field scene does not contain a Terrain. Check the Unity Console before continuing.",
                "OK");
            return;
        }

        SarawakGameplaySetup.SetupPlayableScene();
        if (!SarawakGameplaySetup.LastSetupSucceeded ||
            Object.FindFirstObjectByType<Terrain>() == null ||
            GameObject.Find(PlayerName) == null)
        {
            EditorUtility.DisplayDialog("Demo Setup Incomplete",
                "The field player was not found after gameplay setup. Reopen the Sarawak field scene, run Setup Playable FPS + Field Samples, and check the Console.",
                "OK");
            return;
        }

        MicroalgaeHunterMenuSceneBuilder.CreateMainMenuScene();
        if (!MicroalgaeHunterMenuSceneBuilder.LastCreationSucceeded || !File.Exists(MainMenuPath))
        {
            EditorUtility.DisplayDialog("Demo Setup Incomplete",
                "The MainMenu scene was not created. You can still test the field scene directly by opening SarawakFieldScene and pressing Play.",
                "OK");
            return;
        }

        // Run the structural preflight immediately while MainMenu is active.
        // The validator temporarily opens the field scene additively and closes it
        // afterwards, so the user receives a readiness report without extra setup.
        MicroalgaeHunterDemoValidator.ValidatePlayableDemoSetup();

        EditorUtility.DisplayDialog("Playable Demo Scenes Prepared",
            "The field environment, first-person player, six field samples and title menu have been generated. The structural preflight report is in the Unity Console. MainMenu should now be open. Press Play, choose ENTER FIELD, and test the first expedition. This is not yet a Windows executable; complete Play Mode checks before building one.",
            "OK");
    }
}
