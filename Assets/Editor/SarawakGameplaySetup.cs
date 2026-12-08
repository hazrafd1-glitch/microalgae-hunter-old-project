using UnityEditor;
using System.Collections.Generic;
using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Adds a playable FPS rig and field specimens to the currently open Sarawak scene.
/// Safe to run more than once: existing generated objects are reused.
/// </summary>
public static class SarawakGameplaySetup
{
    private const string PlayerName = "Sarawak Field Player";
    private const string SamplesName = "Sarawak Microalgae Field Samples";
    public static bool LastSetupSucceeded { get; private set; }

    [MenuItem("Microalgae Hunter/Build/Set Sarawak as Startup Scene")]
    public static void SetSarawakAsStartupScene()
    {
        const string scenePath = "Assets/Scenes/Sarawak/SarawakFieldScene.unity";
        if (!File.Exists(scenePath))
        {
            EditorUtility.DisplayDialog("Sarawak Build Setup",
                "Build and save SarawakFieldScene first. The scene file was not found at:\n" + scenePath,
                "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("Set Windows Startup Scene",
            "This places SarawakFieldScene first in Build Settings and keeps the other enabled scenes. Continue?",
            "Set Startup Scene", "Cancel"))
            return;

        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>();
        scenes.Add(new EditorBuildSettingsScene(scenePath, true));

        foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
        {
            if (existing.path == scenePath) continue;
            scenes.Add(existing);
        }

        EditorBuildSettings.scenes = scenes.ToArray();
        EditorUtility.DisplayDialog("Build Settings Updated",
            "SarawakFieldScene is now the first startup scene. Build a Windows 64-bit player from Build Profiles when ready.",
            "OK");
    }

    [MenuItem("Microalgae Hunter/Environment/Apply Tropical Field Atmosphere")]
    public static void ApplyTropicalFieldAtmosphere()
    {
        if (!EditorUtility.DisplayDialog("Tropical Field Atmosphere",
            "Apply a lightweight humid-tropical daylight atmosphere to the active scene? This adjusts ambient lighting and distance haze only; it does not add runtime objects or heavy effects.",
            "Apply Atmosphere", "Cancel"))
            return;

        // Soft canopy bounce and warm daylight keep the rainforest readable
        // without adding expensive post-processing or particle effects.
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.30f, 0.43f, 0.42f);
        RenderSettings.ambientEquatorColor = new Color(0.22f, 0.30f, 0.26f);
        RenderSettings.ambientGroundColor = new Color(0.12f, 0.16f, 0.13f);
        RenderSettings.ambientIntensity = 1.0f;

        // Subtle humid-air depth cue. Exponential-squared fog avoids a hard
        // horizon band and remains inexpensive compared with volumetric fog.
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.48f, 0.59f, 0.55f);
        RenderSettings.fogDensity = 0.0022f;

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        SceneView.RepaintAll();

        EditorUtility.DisplayDialog("Atmosphere Applied",
            "Tropical ambient colours and lightweight distance haze have been saved to the active scene. Review the result in Scene view and adjust fog density if visibility is too low. If the active URP renderer does not support fog, enable its fog support in the renderer settings.",
            "OK");
    }

    [MenuItem("Microalgae Hunter/Gameplay/Setup Playable FPS + Field Samples")]
    public static void SetupPlayableScene()
    {
        LastSetupSucceeded = false;
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Exit Play Mode First",
                "Stop Play Mode before adding the field player or samples. No scene changes have been made.",
                "OK");
            return;
        }
        if (Object.FindFirstObjectByType<Terrain>() == null)
        {
            EditorUtility.DisplayDialog("Sarawak Gameplay Setup",
                "Open SarawakFieldScene first. No Terrain was found in the active scene.", "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("Setup Sarawak Gameplay",
            "This adds a first-person player, camera controls, scanner and six collectible field samples to the open scene. Existing terrain, river and laboratories are preserved.",
            "Setup Gameplay", "Cancel"))
            return;

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();

        GameObject player = GameObject.Find(PlayerName);
        if (player == null)
        {
            player = new GameObject(PlayerName);
            Undo.RegisterCreatedObjectUndo(player, "Create Sarawak Field Player");
        }

        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        // Terrain.SampleHeight returns a world-space height. Do not add the Terrain
        // transform Y again, or the player spawns below the actual ground surface.
        Vector3 spawn = new Vector3(0f,
            terrain.SampleHeight(new Vector3(0f, 0f, -18f)) + 0.05f, -18f);
        player.transform.position = spawn;
        player.transform.rotation = Quaternion.identity;

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller == null) controller = Undo.AddComponent<CharacterController>(player);
        controller.height = 1.8f;
        controller.radius = 0.32f;
        controller.center = new Vector3(0f, 0.9f, 0f);
        controller.stepOffset = 0.3f;

        Camera cam = Camera.main;
        if (cam == null)
            cam = Object.FindFirstObjectByType<Camera>();

        if (cam == null)
        {
            GameObject cameraObject = new GameObject("Player Camera");
            Undo.RegisterCreatedObjectUndo(cameraObject, "Create Player Camera");
            cam = Undo.AddComponent<Camera>(cameraObject);
        }

        cam.gameObject.tag = "MainCamera";
        if (cam.GetComponent<AudioListener>() == null)
            Undo.AddComponent<AudioListener>(cam.gameObject);

        cam.transform.SetParent(player.transform, false);
        cam.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        cam.transform.localRotation = Quaternion.identity;
        cam.enabled = true;
        cam.fieldOfView = 75f;

        SarawakFirstPersonController fps = player.GetComponent<SarawakFirstPersonController>();
        if (fps == null) fps = Undo.AddComponent<SarawakFirstPersonController>(player);
        fps.playerCamera = cam.transform;

        if (player.GetComponent<PlayerHealth>() == null)
            Undo.AddComponent<PlayerHealth>(player);

        if (player.GetComponent<SarawakWorldMap>() == null)
            Undo.AddComponent<SarawakWorldMap>(player);

        if (player.GetComponent<MicroalgaeSpeciesCodex>() == null)
            Undo.AddComponent<MicroalgaeSpeciesCodex>(player);

        if (player.GetComponent<MicroalgaeHunterObjectiveTracker>() == null)
            Undo.AddComponent<MicroalgaeHunterObjectiveTracker>(player);

        Transform holder = cam.transform.Find("Weapon_Holder");
        if (holder == null)
        {
            GameObject holderObject = new GameObject("Weapon_Holder");
            Undo.RegisterCreatedObjectUndo(holderObject, "Create Scanner Holder");
            holderObject.transform.SetParent(cam.transform, false);
            holderObject.transform.localPosition = new Vector3(0.28f, -0.24f, 0.48f);
            holder = holderObject.transform;
        }
        WeaponSwitch switcher = holder.GetComponent<WeaponSwitch>();
        if (switcher == null) switcher = Undo.AddComponent<WeaponSwitch>(holder.gameObject);
        switcher.createScannerIfHolderEmpty = true;

        GameObject samplesRoot = GameObject.Find(SamplesName);
        if (samplesRoot == null)
        {
            samplesRoot = new GameObject(SamplesName);
            Undo.RegisterCreatedObjectUndo(samplesRoot, "Create Sarawak Field Samples");
        }

        // Count actual sample components, not arbitrary decorative children.
        // This keeps setup repeatable even if the root contains labels or other props.
        if (samplesRoot.GetComponentsInChildren<CollectAlgae>(true).Length == 0)
            CreateSamples(samplesRoot.transform, terrain);
        else
            RefreshExistingSampleProfiles(samplesRoot.transform);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Undo.CollapseUndoOperations(undoGroup);
        LastSetupSucceeded = true;

        EditorUtility.DisplayDialog("Sarawak Gameplay Ready",
            "Player, camera, scanner and field samples have been added. Press Play, click the Game view, then use WASD, mouse, Shift, Space, E and left-click.",
            "OK");
    }


    private static void RefreshExistingSampleProfiles(Transform parent)
    {
        string[] names =
        {
            "Freshwater Microalgae Sample A", "Freshwater Microalgae Sample B",
            "Peat Swamp Microalgae Sample", "River Estuary Microalgae Sample",
            "Coastal Marine Microalgae Sample", "Mangrove Brackish-Water Sample"
        };
        string[] habitats = { "Freshwater", "Freshwater", "Peat Swamp", "Brackish", "Marine", "Brackish" };
        float[] temperatures = { 29.1f, 28.7f, 27.8f, 29.4f, 30.2f, 28.9f };
        float[] acidity = { 6.8f, 6.4f, 4.5f, 7.2f, 8.1f, 7.0f };
        float[] salinities = { 0.1f, 0.1f, 0.05f, 12f, 32f, 8f };
        float[] turbidities = { 8f, 14f, 18f, 22f, 5f, 28f };
        string[] clues =
        {
            "Look around shallow, sunlit freshwater margins where water movement is gentle. Compare clear and shaded patches.",
            "Explore quiet pools and slow-flowing river edges. Notice light, flow, and visible organic matter without assuming these reveal a species.",
            "Search blackwater and peat-swamp margins. Water can be naturally acidic and stained by dissolved organic compounds; do not treat dark colour alone as pollution.",
            "Investigate the transition where river water mixes with coastal water. Salinity can change with tides and freshwater flow.",
            "Explore safe coastal rock pools and sheltered shore water. Tides, sunlight, and salinity influence the habitat.",
            "Look along mangrove waterways where freshwater and seawater mix. Observe tidal influence and muddy, sheltered margins."
        };
        string[] notes =
        {
            "Freshwater microalgae include many lineages. Light, nutrients, temperature, pH, and flow can influence which organisms occur. Microscopy is needed for reliable identification.",
            "A green appearance is not a species identification. Record sampling conditions and examine cell shape and structure under a microscope.",
            "Peat-swamp blackwater is often coloured by dissolved tannins and other organic compounds and may be acidic. Microalgal communities can differ from those in clearer rivers.",
            "Brackish water has variable salinity because freshwater and seawater mix. Tides and rainfall can change conditions over time.",
            "Marine microalgae are diverse photosynthetic organisms at the base of many aquatic food webs. Salinity and light are important environmental factors.",
            "Mangrove creeks are dynamic estuarine habitats. Record tide state and water conditions because salinity can vary substantially."
        };
        string[] morphologyClues =
        {
            "FIELD CLUE: No species can be identified by water colour alone. At the microscope, note whether cells are solitary or colonial and record visible shape without guessing a name.",
            "FIELD CLUE: Compare the sample with the first freshwater site. In the lab, record cell arrangement, approximate size class and any visible structures; differences need not mean different species.",
            "FIELD CLUE: Dark tea-coloured water can result from dissolved peat-derived organic matter. At the microscope, describe cell shape and abundance separately from the colour of the water.",
            "FIELD CLUE: A mixing zone can contain organisms from both freshwater and marine sources. Record salinity context, then compare cell forms without assuming a single origin.",
            "FIELD CLUE: Marine conditions select for organisms tolerant of higher salinity. At the microscope, document cell shape and arrangement before consulting reference profiles.",
            "FIELD CLUE: Mangrove creeks change with tides and freshwater input. Record tide context and look for variation in cell size, shape and grouping under the microscope."
        };
        string[] microscopyTasks =
        {
            "GREEN LAB TASK: Prepare a wet mount. Record three observations: cell arrangement, approximate size category and visible structures. Compare these notes with the Codex; leave the identity unconfirmed if evidence is weak.",
            "GREEN LAB TASK: Compare this slide with Freshwater Sample A. List one similarity and one difference in cell appearance, then decide whether the evidence supports a distinct morphotype.",
            "GREEN LAB TASK: Separate water-colour observations from cell observations. Describe any visible cell forms and note that dissolved organic colour is not itself an organism.",
            "GREEN LAB TASK: Compare this slide with the freshwater and marine examples. Note whether the observed forms appear consistent with a mixed habitat, while avoiding species-level claims.",
            "GREEN LAB TASK: Describe the dominant cell forms and any visible grouping. Use the Codex as a reference, not as automatic identification.",
            "GREEN LAB TASK: Record the habitat and tide context beside your microscopy notes. Compare the observed forms with the estuary slide and explain any uncertainty."
        };

        CollectAlgae[] existingSamples = parent.GetComponentsInChildren<CollectAlgae>(true);
        for (int i = 0; i < existingSamples.Length && i < names.Length; i++)
        {
            CollectAlgae sample = existingSamples[i];
            if (sample == null) continue;
            // Interaction is a centre-screen raycast; every specimen needs a collider.
            // Older generated samples had their primitive collider removed, making
            // them impossible to target with the E interaction.
            Collider existingCollider = sample.GetComponent<Collider>();
            if (existingCollider == null)
                Undo.AddComponent<SphereCollider>(sample.gameObject);
            else
                existingCollider.enabled = true;
            sample.sampleName = names[i];
            sample.habitatType = habitats[i];
            sample.habitatClue = clues[i];
            sample.learningNote = notes[i];
            sample.fieldMorphologyClue = morphologyClues[i];
            sample.microscopyTask = microscopyTasks[i];
            sample.identificationCaution = "Training habitat context is not a taxonomic identification. Confirm species only when diagnostic evidence and suitable references support the conclusion.";
            sample.waterTemperatureC = temperatures[i];
            sample.pH = acidity[i];
            sample.salinityPsu = salinities[i];
            sample.turbidityNtu = turbidities[i];
            EditorUtility.SetDirty(sample);
        }
    }

    private static void CreateSamples(Transform parent, Terrain terrain)
    {
        Vector3[] positions =
        {
            new Vector3(-58f, 0f, -128f),
            new Vector3(-132f, 0f, -168f),
            new Vector3(28f, 0f, -72f),
            new Vector3(104f, 0f, -28f),
            new Vector3(194f, 0f, 48f),
            new Vector3(-204f, 0f, 112f)
        };

        string[] names =
        {
            "Freshwater Microalgae Sample A",
            "Freshwater Microalgae Sample B",
            "Peat Swamp Microalgae Sample",
            "River Estuary Microalgae Sample",
            "Coastal Marine Microalgae Sample",
            "Mangrove Brackish-Water Sample"
        };

        string[] habitats = { "Freshwater", "Freshwater", "Peat Swamp", "Brackish", "Marine", "Brackish" };
        // Illustrative gameplay readings; these are not real field measurements.
        float[] temperatures = { 29.1f, 28.7f, 27.8f, 29.4f, 30.2f, 28.9f };
        float[] acidity = { 6.8f, 6.4f, 4.5f, 7.2f, 8.1f, 7.0f };
        float[] salinities = { 0.1f, 0.1f, 0.05f, 12f, 32f, 8f };
        float[] turbidities = { 8f, 14f, 18f, 22f, 5f, 28f };
        string[] clues =
        {
            "Look around shallow, sunlit freshwater margins where water movement is gentle. Compare clear and shaded patches.",
            "Explore quiet pools and slow-flowing river edges. Notice light, flow, and visible organic matter without assuming these reveal a species.",
            "Search blackwater and peat-swamp margins. Water can be naturally acidic and stained by dissolved organic compounds; do not treat dark colour alone as pollution.",
            "Investigate the transition where river water mixes with coastal water. Salinity can change with tides and freshwater flow.",
            "Explore safe coastal rock pools and sheltered shore water. Tides, sunlight, and salinity influence the habitat.",
            "Look along mangrove waterways where freshwater and seawater mix. Observe tidal influence and muddy, sheltered margins."
        };
        string[] notes =
        {
            "Freshwater microalgae include many lineages. Light, nutrients, temperature, pH, and flow can influence which organisms occur. Microscopy is needed for reliable identification.",
            "A green appearance is not a species identification. Record sampling conditions and examine cell shape and structure under a microscope.",
            "Peat-swamp blackwater is often coloured by dissolved tannins and other organic compounds and may be acidic. Microalgal communities can differ from those in clearer rivers.",
            "Brackish water has variable salinity because freshwater and seawater mix. Tides and rainfall can change conditions over time.",
            "Marine microalgae are diverse photosynthetic organisms at the base of many aquatic food webs. Salinity and light are important environmental factors.",
            "Mangrove creeks are dynamic estuarine habitats. Record tide state and water conditions because salinity can vary substantially."
        };
        string[] morphologyClues =
        {
            "FIELD CLUE: No species can be identified by water colour alone. At the microscope, note whether cells are solitary or colonial and record visible shape without guessing a name.",
            "FIELD CLUE: Compare the sample with the first freshwater site. In the lab, record cell arrangement, approximate size class and any visible structures; differences need not mean different species.",
            "FIELD CLUE: Dark tea-coloured water can result from dissolved peat-derived organic matter. At the microscope, describe cell shape and abundance separately from the colour of the water.",
            "FIELD CLUE: A mixing zone can contain organisms from both freshwater and marine sources. Record salinity context, then compare cell forms without assuming a single origin.",
            "FIELD CLUE: Marine conditions select for organisms tolerant of higher salinity. At the microscope, document cell shape and arrangement before consulting reference profiles.",
            "FIELD CLUE: Mangrove creeks change with tides and freshwater input. Record tide context and look for variation in cell size, shape and grouping under the microscope."
        };
        string[] microscopyTasks =
        {
            "GREEN LAB TASK: Prepare a wet mount. Record three observations: cell arrangement, approximate size category and visible structures. Compare these notes with the Codex; leave the identity unconfirmed if evidence is weak.",
            "GREEN LAB TASK: Compare this slide with Freshwater Sample A. List one similarity and one difference in cell appearance, then decide whether the evidence supports a distinct morphotype.",
            "GREEN LAB TASK: Separate water-colour observations from cell observations. Describe any visible cell forms and note that dissolved organic colour is not itself an organism.",
            "GREEN LAB TASK: Compare this slide with the freshwater and marine examples. Note whether the observed forms appear consistent with a mixed habitat, while avoiding species-level claims.",
            "GREEN LAB TASK: Describe the dominant cell forms and any visible grouping. Use the Codex as a reference, not as automatic identification.",
            "GREEN LAB TASK: Record the habitat and tide context beside your microscopy notes. Compare the observed forms with the estuary slide and explain any uncertainty."
        };

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        const string materialPath = "Assets/Scenes/Sarawak/SarawakSampleMarker.mat";
        Material markerMaterial = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (markerMaterial == null)
        {
            markerMaterial = new Material(shader)
            {
                name = "Sarawak Sample Marker - Bioluminescent",
                color = new Color(0.08f, 0.82f, 0.58f)
            };
            if (markerMaterial.HasProperty("_EmissionColor"))
            {
                markerMaterial.EnableKeyword("_EMISSION");
                markerMaterial.SetColor("_EmissionColor", new Color(0.04f, 0.9f, 0.52f) * 1.8f);
            }
            if (!AssetDatabase.IsValidFolder("Assets/Scenes/Sarawak"))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                    AssetDatabase.CreateFolder("Assets", "Scenes");
                AssetDatabase.CreateFolder("Assets/Scenes", "Sarawak");
            }
            AssetDatabase.CreateAsset(markerMaterial, materialPath);
        }

        for (int i = 0; i < positions.Length; i++)
        {
            Vector3 position = positions[i];
            // SampleHeight is already world-space; adding the Terrain origin twice
            // places every specimen below the ground on lowered terrain.
            position.y = terrain.SampleHeight(position) + 0.85f;

            GameObject sample = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Undo.RegisterCreatedObjectUndo(sample, "Create Microalgae Sample");
            sample.name = "Field Sample " + (i + 1).ToString("00") + " - " + names[i];
            sample.transform.SetParent(parent);
            sample.transform.position = position;
            sample.transform.localScale = Vector3.one * 0.9f;
            sample.GetComponent<Renderer>().sharedMaterial = markerMaterial;
            // Keep the primitive SphereCollider: CollectAlgae uses a centre-screen
            // raycast, so removing this collider makes the specimen uncollectable.

            // A slim ground halo makes specimens easier to spot in dense tropical
            // scenery without adding lights, particles, or runtime update scripts.
            GameObject halo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Undo.RegisterCreatedObjectUndo(halo, "Create Sample Visibility Halo");
            halo.name = "Sample Visibility Halo";
            halo.transform.SetParent(sample.transform, false);
            halo.transform.localPosition = new Vector3(0f, -0.82f, 0f);
            halo.transform.localRotation = Quaternion.identity;
            halo.transform.localScale = new Vector3(1.45f, 0.025f, 1.45f);
            Renderer haloRenderer = halo.GetComponent<Renderer>();
            if (haloRenderer != null) haloRenderer.sharedMaterial = markerMaterial;
            Collider haloCollider = halo.GetComponent<Collider>();
            if (haloCollider != null) Object.DestroyImmediate(haloCollider);

            CollectAlgae collectible = Undo.AddComponent<CollectAlgae>(sample);
            collectible.sampleName = names[i];
            collectible.habitatType = habitats[i];
            collectible.habitatClue = clues[i];
            collectible.learningNote = notes[i];
            collectible.fieldMorphologyClue = morphologyClues[i];
            collectible.microscopyTask = microscopyTasks[i];
            collectible.identificationCaution = "Training habitat context is not a taxonomic identification. Confirm species only when diagnostic evidence and suitable references support the conclusion.";
            collectible.waterTemperatureC = temperatures[i];
            collectible.pH = acidity[i];
            collectible.salinityPsu = salinities[i];
            collectible.turbidityNtu = turbidities[i];
            collectible.interactDistance = 3.5f;
        }
    }
}
