using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Read-only preflight for the first playable Microalgae Hunter demo.
/// It checks scene structure and Build Settings; it does not replace Play Mode testing.
/// </summary>
public static class MicroalgaeHunterDemoValidator
{
    private const string FieldScenePath = "Assets/Scenes/Sarawak/SarawakFieldScene.unity";
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";

    [MenuItem("Microalgae Hunter/Build/Validate Playable Demo Setup", false, 1)]
    public static void ValidatePlayableDemoSetup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Exit Play Mode First",
                "Stop Play Mode before running the Editor scene validator. No scenes have been opened or changed.",
                "OK");
            return;
        }

        List<string> errors = new List<string>();
        List<string> warnings = new List<string>();
        List<string> passed = new List<string>();

        bool fieldAssetExists = AssetDatabase.LoadAssetAtPath<SceneAsset>(FieldScenePath) != null;
        bool menuAssetExists = AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScenePath) != null;
        Check(fieldAssetExists, "Sarawak field scene asset exists", errors, passed);
        Check(menuAssetExists, "Main Menu scene asset exists", errors, passed);

        int menuBuildIndex = GetEnabledBuildIndex(MenuScenePath);
        int fieldBuildIndex = GetEnabledBuildIndex(FieldScenePath);
        Check(menuBuildIndex >= 0, "Main Menu enabled in Build Settings", errors, passed);
        Check(fieldBuildIndex >= 0, "Sarawak field scene enabled in Build Settings", errors, passed);
        Check(menuBuildIndex == 0, "Main Menu is Build Settings scene 0 (application startup)", errors, passed);
        Check(fieldBuildIndex == 1, "Sarawak field is Build Settings scene 1 (ENTER FIELD destination)", errors, passed);

        Scene active = SceneManager.GetActiveScene();
        if (menuAssetExists)
            ValidateMenuScene(errors, warnings, passed);

        // The quick-start builder intentionally leaves MainMenu open. Load the field
        // scene additively for validation so the normal menu-first workflow still checks
        // the actual playable scene without discarding the user's active scene.
        Scene fieldValidationScene = active;
        bool openedFieldForValidation = false;
        if (active.path != FieldScenePath && fieldAssetExists)
        {
            try
            {
                fieldValidationScene = EditorSceneManager.OpenScene(FieldScenePath, OpenSceneMode.Additive);
                openedFieldForValidation = fieldValidationScene.IsValid() && fieldValidationScene.isLoaded;
            }
            catch (System.Exception exception)
            {
                errors.Add("Sarawak field scene could not be opened for validation (" +
                    exception.GetType().Name + ").");
            }
        }

        if (fieldValidationScene.IsValid() && fieldValidationScene.path == FieldScenePath)
            ValidateFieldScene(errors, warnings, passed, fieldValidationScene);
        else
            warnings.Add("Open SarawakFieldScene to run the detailed field-object checks.");

        if (openedFieldForValidation && fieldValidationScene.IsValid() && fieldValidationScene.isLoaded)
            EditorSceneManager.CloseScene(fieldValidationScene, true);

        StringBuilder report = new StringBuilder();
        report.AppendLine("MICROALGAE HUNTER — DEMO PREFLIGHT");
        report.AppendLine("Active scene: " + (string.IsNullOrEmpty(active.path) ? active.name : active.path));
        report.AppendLine();
        report.AppendLine("PASS (" + passed.Count + ")");
        for (int i = 0; i < passed.Count; i++) report.AppendLine("  + " + passed[i]);
        report.AppendLine();
        report.AppendLine("ERRORS (" + errors.Count + ")");
        for (int i = 0; i < errors.Count; i++) report.AppendLine("  ! " + errors[i]);
        report.AppendLine();
        report.AppendLine("WARNINGS (" + warnings.Count + ")");
        for (int i = 0; i < warnings.Count; i++) report.AppendLine("  - " + warnings[i]);
        report.AppendLine();
        report.AppendLine("This is a structural Editor check only. It does not test input, collisions, mission completion, visual quality, frame rate or Windows build launch.");

        Debug.Log(report.ToString());
        EditorUtility.DisplayDialog(
            errors.Count == 0 ? "Demo Setup Preflight Passed" : "Demo Setup Needs Attention",
            "Passed: " + passed.Count + "\nErrors: " + errors.Count + "\nWarnings: " + warnings.Count +
            "\n\nFull report has been written to the Unity Console.",
            "OK");
    }

    private static void ValidateMenuScene(List<string> errors, List<string> warnings, List<string> passed)
    {
        Scene menuScene = SceneManager.GetActiveScene();
        bool opened = false;
        try
        {
            // Reuse MainMenu when it is already active. Loading the same scene
            // additively a second time is unnecessary and can create duplicate cameras.
            if (menuScene.path != MenuScenePath)
            {
                menuScene = EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Additive);
                opened = menuScene.IsValid() && menuScene.isLoaded;
            }

            if (!menuScene.IsValid() || !menuScene.isLoaded || menuScene.path != MenuScenePath)
            {
                Check(false, "Main Menu scene is loaded for validation", errors, passed);
                return;
            }

            GameObject[] roots = menuScene.GetRootGameObjects();
            bool hasController = false;
            bool hasMainCamera = false;
            bool hasAudioListener = false;
            int missingScripts = 0;
            foreach (GameObject root in roots)
            {
                if (root == null) continue;
                if (root.GetComponentInChildren<MicroalgaeHunterMenuController>(true) != null)
                    hasController = true;
                Camera[] cameras = root.GetComponentsInChildren<Camera>(true);
                foreach (Camera camera in cameras)
                    if (camera != null && camera.CompareTag("MainCamera") && camera.enabled)
                        hasMainCamera = true;
                if (root.GetComponentInChildren<AudioListener>(true) != null)
                    hasAudioListener = true;
                missingScripts += CountMissingScripts(root);
            }

            Check(hasController, "Main Menu contains MicroalgaeHunterMenuController", errors, passed);
            Check(hasMainCamera, "Main Menu contains an enabled MainCamera-tagged camera", errors, passed);
            Check(hasAudioListener, "Main Menu contains an AudioListener", errors, passed);
            Check(missingScripts == 0, "Main Menu has no missing script components (" + missingScripts + ")",
                errors, passed);
        }
        catch (System.Exception exception)
        {
            Check(false, "Main Menu scene validation completed (" + exception.GetType().Name + ")", errors, passed);
        }
        finally
        {
            if (opened && menuScene.IsValid() && menuScene.isLoaded)
                EditorSceneManager.CloseScene(menuScene, true);
        }
    }

    private static void ValidateFieldScene(List<string> errors, List<string> warnings, List<string> passed, Scene fieldScene)
    {
        Terrain[] sceneTerrains = GetComponentsInScene<Terrain>(fieldScene);
        Terrain terrain = sceneTerrains.Length > 0 ? sceneTerrains[0] : null;
        Check(terrain != null, "Sarawak Terrain exists", errors, passed);

        GameObject player = FindRootObject(fieldScene, "Sarawak Field Player");
        Check(player != null, "First-person player root exists", errors, passed);
        if (player != null)
        {
            Check(player.GetComponent<CharacterController>() != null,
                "Player has CharacterController", errors, passed);
            Check(player.GetComponent<SarawakFirstPersonController>() != null,
                "Player has SarawakFirstPersonController", errors, passed);
            Check(player.GetComponent<PlayerHealth>() != null,
                "Player has recovery/health component", errors, passed);
            Check(player.GetComponent<MicroalgaeSpeciesCodex>() != null,
                "Player has the unlockable scientific discovery codex", errors, passed);
            Check(player.GetComponent<MicroalgaeHunterObjectiveTracker>() != null,
                "Player has the live plain-language expedition objective tracker", errors, passed);
            Check(player.GetComponent<SarawakWorldMap>() != null,
                "Player has the live field map, objective waypoint and compass", errors, passed);
            Check(player.GetComponent<WeaponSwitch>() != null,
                "Player has the research-equipment holder", errors, passed);
            Check(player.GetComponentInChildren<Camera>(true) != null,
                "Player hierarchy contains its first-person camera", errors, passed);
        }

        Camera mainCamera = player != null
            ? player.GetComponentInChildren<Camera>(true) : null;
        Check(mainCamera != null && mainCamera.enabled && mainCamera.CompareTag("MainCamera"),
            "Field player has an enabled MainCamera-tagged camera", errors, passed);
        if (mainCamera != null)
            CheckWarning(mainCamera.transform.root == player.transform,
                "Main Camera belongs to the field player", warnings, passed);

        int missingScripts = 0;
        foreach (GameObject root in fieldScene.GetRootGameObjects())
            if (root != null) missingScripts += CountMissingScripts(root);
        Check(missingScripts == 0, "Sarawak field scene has no missing script components (" + missingScripts + ")",
            errors, passed);

        CollectAlgae[] fieldSamples = GetComponentsInScene<CollectAlgae>(fieldScene);
        int samples = fieldSamples.Length;
        Check(samples >= 3, "At least three collectible microalgae samples exist (" + samples + ")",
            errors, passed);
        Check(samples >= 6, "The complete first expedition has six authored field samples (" + samples + ")",
            errors, passed);

        const string genericMorphology =
            "Visible morphology is not confirmed at this field stage. Use microscopy to compare cell shape, size, arrangement and diagnostic structures.";
        const string genericMicroscopyTask =
            "Prepare a slide and compare visible cell shape, arrangement and structures with the Species Codex. Record uncertainty when the evidence is insufficient.";
        HashSet<string> sampleHabitats = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        bool samplesHaveLearningGuidance = samples > 0;
        foreach (CollectAlgae sample in fieldSamples)
        {
            if (sample == null)            {
                samplesHaveLearningGuidance = false;
                continue;
            }

            if (!string.IsNullOrWhiteSpace(sample.habitatType))
                sampleHabitats.Add(sample.habitatType.Trim());

            if (string.IsNullOrWhiteSpace(sample.sampleName) ||
                string.IsNullOrWhiteSpace(sample.habitatClue) ||
                string.IsNullOrWhiteSpace(sample.learningNote) ||
                string.IsNullOrWhiteSpace(sample.fieldMorphologyClue) ||
                string.IsNullOrWhiteSpace(sample.microscopyTask) ||
                sample.fieldMorphologyClue.Trim() == genericMorphology ||
                sample.microscopyTask.Trim() == genericMicroscopyTask)
                samplesHaveLearningGuidance = false;
        }

        Check(sampleHabitats.Count >= 4,
            "Field samples cover freshwater, peat-swamp, brackish and marine habitat categories (" +
            sampleHabitats.Count + " distinct categories)", errors, passed);
        Check(samplesHaveLearningGuidance,
            "Every field sample has a name, habitat clue, learning note and microscopy guidance",
            errors, passed);

        Check(GetComponentsInScene<MicroscopeStation>(fieldScene).Length > 0,
            "GREEN LAB microscope station exists", errors, passed);
        Check(FindRootObject(fieldScene, "GREEN LAB - Sarawak Eco Research Centre") != null,
            "GREEN LAB research facility shell exists", errors, passed);
        Check(FindRootObject(fieldScene, "Borneo Island - Surrounding Ocean") != null,
            "Sarawak field is surrounded by the ocean plane", errors, passed);
        SarawakEnvironmentDirector[] environmentDirectors =
            GetComponentsInScene<SarawakEnvironmentDirector>(fieldScene);
        Check(environmentDirectors.Length > 0,
            "Tropical day/night environment director exists", errors, passed);
        SarawakNightSky[] nightSkies = GetComponentsInScene<SarawakNightSky>(fieldScene);
        Check(nightSkies.Length > 0 && nightSkies[0] != null && nightSkies[0].environment != null,
            "Night sky has its starfield and linked day/night clock", errors, passed);
        Check(FindRootObject(fieldScene, "Sarawak Field 4x4") == null,
            "Unused placeholder 4x4 is absent from the expedition route", errors, passed);
        Check(GetComponentsInScene<SarawakFieldCoordinator>(fieldScene).Length > 0,
            "Field Coordinator and contract board exist", errors, passed);
        Check(GetComponentsInScene<SarawakRiverTransectStation>(fieldScene).Length > 0,
            "River transect stations exist", errors, passed);

        SarawakRiverTransectStation[] transects =
            GetComponentsInScene<SarawakRiverTransectStation>(fieldScene);
        HashSet<string> transectIds = new HashSet<string>();
        HashSet<string> transectNames = new HashSet<string>();
        bool transectsHaveNotes = transects.Length > 0;
        foreach (SarawakRiverTransectStation station in transects)
        {
            if (station == null) continue;
            if (!string.IsNullOrWhiteSpace(station.stationId))
                transectIds.Add(station.stationId.Trim());
            if (!string.IsNullOrWhiteSpace(station.stationName))
                transectNames.Add(station.stationName.Trim());
            if (string.IsNullOrWhiteSpace(station.habitatNote))
                transectsHaveNotes = false;
        }
        Check(transects.Length >= 4,
            "Four river-to-estuary transect stops are present (" + transects.Length + ")", errors, passed);
        Check(transectIds.Count >= 4 && transectNames.Count >= 4,
            "Transect stops have distinct stable IDs and habitat names", errors, passed);
        Check(transectsHaveNotes,
            "Every transect stop has a habitat-context note", errors, passed);

        SarawakWildlifeAgent[] wildlifeAgents =
            GetComponentsInScene<SarawakWildlifeAgent>(fieldScene);
        HashSet<string> wildlifeRecordIds = new HashSet<string>();
        bool everyWildlifeHasStableId = wildlifeAgents.Length > 0;
        foreach (SarawakWildlifeAgent wildlife in wildlifeAgents)
        {
            if (wildlife == null || string.IsNullOrWhiteSpace(wildlife.persistentObservationId))
                everyWildlifeHasStableId = false;
            else
                wildlifeRecordIds.Add(wildlife.persistentObservationId.Trim());
        }
        Check(wildlifeAgents.Length >= 9,
            "Forest and tidal-reserve wildlife observation agents exist (" + wildlifeAgents.Length + ")",
            errors, passed);
        Check(everyWildlifeHasStableId && wildlifeRecordIds.Count == wildlifeAgents.Length,
            "Every wildlife agent has a unique stable Field Journal observation ID",
            errors, passed);
        Check(GetComponentsInScene<BlackwaterFacilityDoor>(fieldScene).Length > 0,
            "BLACKWATER research-clearance door exists", errors, passed);

        EnemyHealth[] threats = GetComponentsInScene<EnemyHealth>(fieldScene);
        int humanThreats = 0;
        int droneThreats = 0;
        bool allThreatsHaveSearchAndAvoidance = threats.Length > 0;
        foreach (EnemyHealth threat in threats)
        {
            if (threat == null) continue;
            if (threat.threatType == EnemyHealth.ThreatType.HumanSecurity) humanThreats++;
            if (threat.threatType == EnemyHealth.ThreatType.SecurityDrone) droneThreats++;
            if (threat.obstacleProbeDistance <= 0f || threat.obstacleProbeRadius <= 0f ||
                threat.investigateDuration <= 0f || threat.patrolRadius < 0f ||
                threat.patrolSpeedMultiplier <= 0f) allThreatsHaveSearchAndAvoidance = false;
        }
        Check(humanThreats >= 1, "At least one non-lethal human-security capture encounter exists", errors, passed);
        Check(droneThreats >= 1, "At least one non-lethal security-drone disable encounter exists", errors, passed);
        Check(allThreatsHaveSearchAndAvoidance,
            "BLACKWATER threats have patrol, obstacle steering and last-known-position search settings", errors, passed);

        WeaponSwitch equipment = player != null ? player.GetComponentInChildren<WeaponSwitch>(true) : null;
        Check(equipment != null, "Player research-equipment holder exists", errors, passed);
        if (equipment != null)
        {
            Check(equipment.GetComponent<GunShoot>() != null,
                "Bio-scanner pulse controller is attached to the equipment holder", errors, passed);

            string[] requiredTools = {
                "Water_Sampling_Bottle", "Plankton_Net",
                "Microalgae_Scanner", "Water_Quality_Meter"
            };
            HashSet<string> availableTools = new HashSet<string>();
            for (int i = 0; i < equipment.transform.childCount; i++)
            {
                Transform child = equipment.transform.GetChild(i);
                if (child != null && !string.IsNullOrWhiteSpace(child.name))
                    availableTools.Add(child.name.Trim());
            }

            bool allToolsPresent = true;
            foreach (string toolName in requiredTools)
                if (!availableTools.Contains(toolName))
                    allToolsPresent = false;

            Check(allToolsPresent,
                "All four field tools are authored on the equipment holder (bottle, net, scanner, meter)",
                errors, passed);
            Check(equipment.transform.childCount >= requiredTools.Length,
                "Equipment holder has four selectable tool objects (" +
                equipment.transform.childCount + ")", errors, passed);
        }

        Check(GetComponentsInScene<BlackwaterEvidenceTerminal>(fieldScene).Length > 0,
            "BLACKWATER evidence terminal exists", errors, passed);
        Check(GetComponentsInScene<BlackwaterRescueScientist>(fieldScene).Length > 0,
            "Researcher rescue interaction exists", errors, passed);
        BlackwaterRescueScientist[] researchers =
            GetComponentsInScene<BlackwaterRescueScientist>(fieldScene);
        HashSet<string> researcherRecordIds = new HashSet<string>();
        bool everyResearcherHasStableId = researchers.Length > 0;
        foreach (BlackwaterRescueScientist researcher in researchers)
        {
            if (researcher == null || string.IsNullOrWhiteSpace(researcher.researcherRecordId))
                everyResearcherHasStableId = false;
            else
                researcherRecordIds.Add(researcher.researcherRecordId.Trim());
        }
        string[] requiredResearcherIds = {
            "bw_researcher_01", "bw_researcher_02",
            "bw_researcher_03", "bw_researcher_04"
        };
        bool allRequiredResearchersPresent = true;
        foreach (string requiredId in requiredResearcherIds)
            if (!researcherRecordIds.Contains(requiredId))
                allRequiredResearchersPresent = false;

        Check(researchers.Length == BlackwaterRescueScientist.RequiredResearcherCount,
            "Exactly four BLACKWATER researcher rescue points exist (" + researchers.Length + ")",
            errors, passed);
        Check(everyResearcherHasStableId && researcherRecordIds.Count == researchers.Length,
            "Every rescue researcher has a unique stable save ID", errors, passed);
        Check(allRequiredResearchersPresent,
            "All four authored researcher identities are present", errors, passed);
        Check(GetComponentsInScene<BlackwaterDirectorEncounter>(fieldScene).Length > 0,
            "Evidence-led non-lethal BLACKWATER director finale exists", errors, passed);
    }

    private static T[] GetComponentsInScene<T>(Scene scene) where T : Component
    {
        List<T> components = new List<T>();
        if (!scene.IsValid() || !scene.isLoaded)
            return components.ToArray();

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root == null) continue;
            components.AddRange(root.GetComponentsInChildren<T>(true));
        }
        return components.ToArray();
    }

    private static GameObject FindRootObject(Scene scene, string objectName)
    {
        if (!scene.IsValid() || !scene.isLoaded)
            return null;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root != null && root.name == objectName)
                return root;
        }
        return null;
    }

    private static int CountMissingScripts(GameObject root)
    {
        int missing = 0;
        Component[] components = root.GetComponentsInChildren<Component>(true);
        foreach (Component component in components)
            if (component == null) missing++;
        return missing;
    }

    private static int GetEnabledBuildIndex(string path)
    {
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        int enabledIndex = 0;
        foreach (EditorBuildSettingsScene scene in scenes)
        {
            if (!scene.enabled) continue;
            if (scene.path == path) return enabledIndex;
            enabledIndex++;
        }
        return -1;
    }

    private static void Check(bool condition, string message, List<string> failures, List<string> successes)
    {
        if (condition) successes.Add(message);
        else failures.Add(message);
    }

    private static void CheckWarning(bool condition, string message, List<string> warnings, List<string> successes)
    {
        if (condition) successes.Add(message);
        else warnings.Add(message);
    }
}