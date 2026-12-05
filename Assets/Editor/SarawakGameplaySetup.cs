using UnityEditor;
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

    [MenuItem("Microalgae Hunter/Gameplay/Setup Playable FPS + Field Samples")]
    public static void SetupPlayableScene()
    {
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
        Vector3 spawn = new Vector3(0f, terrain.SampleHeight(new Vector3(0f, 0f, -18f)) +
            terrain.transform.position.y + 0.05f, -18f);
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

        // Keep existing specimens and only generate the set when the root is empty.
        if (samplesRoot.transform.childCount == 0)
            CreateSamples(samplesRoot.transform, terrain);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Undo.CollapseUndoOperations(undoGroup);

        EditorUtility.DisplayDialog("Sarawak Gameplay Ready",
            "Player, camera, scanner and field samples have been added. Press Play, click the Game view, then use WASD, mouse, Shift, Space, E and left-click.",
            "OK");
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
            "Chlorella vulgaris",
            "Scenedesmus sp.",
            "Desmodesmus sp.",
            "Chlorophyta River Sample",
            "Euglena Field Sample",
            "Borneo Freshwater Microalgae"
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
            position.y = terrain.SampleHeight(position) + terrain.transform.position.y + 0.85f;

            GameObject sample = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Undo.RegisterCreatedObjectUndo(sample, "Create Microalgae Sample");
            sample.name = "Field Sample " + (i + 1).ToString("00") + " - " + names[i];
            sample.transform.SetParent(parent);
            sample.transform.position = position;
            sample.transform.localScale = Vector3.one * 0.9f;
            sample.GetComponent<Renderer>().sharedMaterial = markerMaterial;
            Collider sampleCollider = sample.GetComponent<Collider>();
            if (sampleCollider != null) Object.DestroyImmediate(sampleCollider);

            CollectAlgae collectible = Undo.AddComponent<CollectAlgae>(sample);
            collectible.sampleName = names[i];
            collectible.interactDistance = 3.5f;
        }
    }
}
