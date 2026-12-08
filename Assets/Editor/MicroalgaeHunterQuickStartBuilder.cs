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
    public static bool LastBuildSucceeded { get; private set; }

    [MenuItem("Microalgae Hunter/Build/Build Complete Playable Demo", false, 0)]
    public static void BuildCompletePlayableDemo()
    {
        // Reset on every attempt so a cancelled or failed build cannot inherit
        // a previous successful result and accidentally enter Play Mode.
        LastBuildSucceeded = false;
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
        LastBuildSucceeded = true;

        EditorUtility.DisplayDialog("Playable Demo Scenes Prepared",
            "The field environment, first-person player, six field samples and title menu have been generated. The structural preflight report is in the Unity Console. MainMenu should now be open. Press Play, choose ENTER FIELD, and test the first expedition. This is not yet a Windows executable; complete Play Mode checks before building one.",
            "OK");
    }

    [MenuItem("Microalgae Hunter/Play/Build And Play Field Demo", false, 1)]
    public static void BuildAndPlayFieldDemo()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Exit Play Mode First",
                "Stop Play Mode before building the field demo.", "OK");
            return;
        }

        // Reuse the single supported build pipeline so scene generation, player
        // setup, Build Settings and structural validation stay in one order.
        BuildCompletePlayableDemo();
        if (!LastBuildSucceeded)
            return;

        if (!File.Exists(FieldScenePath))
        {
            EditorUtility.DisplayDialog("Field Demo Missing",
                "The build pipeline did not leave a field scene at the expected path.", "OK");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Scene fieldScene;
        try
        {
            fieldScene = EditorSceneManager.OpenScene(FieldScenePath, OpenSceneMode.Single);
        }
        catch (System.Exception exception)
        {
            EditorUtility.DisplayDialog("Could Not Open Field Demo",
                exception.GetType().Name + ": " + exception.Message, "OK");
            return;
        }

        GameObject player = GameObject.Find(PlayerName);
        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        SarawakFirstPersonController controller = player != null
            ? player.GetComponent<SarawakFirstPersonController>() : null;
        Camera playerCamera = player != null
            ? player.GetComponentInChildren<Camera>(true) : null;

        if (!fieldScene.IsValid() || !fieldScene.isLoaded || terrain == null ||
            controller == null || playerCamera == null || !playerCamera.enabled)
        {
            EditorUtility.DisplayDialog("Field Demo Needs Setup",
                "The generated scene is missing its Terrain, player controller or enabled player camera. Check the Unity Console.",
                "OK");
            return;
        }

        Debug.Log("Microalgae Hunter: build pipeline completed; launching the generated field scene directly in Play Mode.");
        EditorApplication.isPlaying = true;
    }

    [MenuItem("Microalgae Hunter/Play/Launch Field Demo in Play Mode", false, 0)]
    public static void LaunchFieldDemoInPlayMode()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.Log("Microalgae Hunter: Play Mode is already active or starting.");
            return;
        }

        if (!File.Exists(FieldScenePath))
        {
            EditorUtility.DisplayDialog("Field Demo Not Found",
                "Build the demo first using Microalgae Hunter > Build > Build Complete Playable Demo.",
                "OK");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Scene fieldScene;
        try
        {
            fieldScene = EditorSceneManager.OpenScene(FieldScenePath, OpenSceneMode.Single);
        }
        catch (System.Exception exception)
        {
            EditorUtility.DisplayDialog("Could Not Open Field Demo",
                "Unity could not open SarawakFieldScene. Check the Console for details.\n\n" +
                exception.GetType().Name + ": " + exception.Message, "OK");
            return;
        }

        GameObject player = GameObject.Find(PlayerName);
        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        SarawakFirstPersonController controller =
            player != null ? player.GetComponent<SarawakFirstPersonController>() : null;
        Camera playerCamera =
            player != null ? player.GetComponentInChildren<Camera>(true) : null;

        if (!fieldScene.IsValid() || !fieldScene.isLoaded || terrain == null ||
            player == null || controller == null || playerCamera == null || !playerCamera.enabled)
        {
            EditorUtility.DisplayDialog("Field Demo Needs Setup",
                "The field scene is missing a required runtime object (Terrain, player, first-person controller or enabled player camera). " +
                "Run Microalgae Hunter > Build > Build Complete Playable Demo, then try again. " +
                "No Play Mode transition was started.", "OK");
            return;
        }

        Debug.Log("Microalgae Hunter: launching the existing Sarawak field scene directly in Play Mode. No scene rebuild was performed.");
        EditorApplication.isPlaying = true;
    }

}
