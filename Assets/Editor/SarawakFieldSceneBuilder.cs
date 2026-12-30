using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;

/// <summary>
/// Creates a separate, editable Sarawak-inspired field environment.
/// It does not overwrite TerminalScene or change the project's startup scene.
/// </summary>
public static class SarawakFieldSceneBuilder
{
    private const string SceneFolder = "Assets/Scenes/Sarawak";
    private const string ScenePath = SceneFolder + "/SarawakFieldScene.unity";
    public static bool LastBuildSucceeded { get; private set; }

    [MenuItem("Microalgae Hunter/Environment/Build Sarawak Field Scene")]
    public static void BuildScene()
    {
        LastBuildSucceeded = false;
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Exit Play Mode First",
                "Stop Play Mode before generating the Sarawak field scene. No scene changes have been made.",
                "OK");
            return;
        }
        string replacementNotice = File.Exists(ScenePath)
            ? "\n\nWARNING: An existing SarawakFieldScene will be replaced. Any unsaved or manually authored changes in that scene may be lost."
            : string.Empty;
        if (!EditorUtility.DisplayDialog(
            "Build Sarawak Field Scene",
            "This creates a NEW scene at " + ScenePath +
            ". Your existing TerminalScene will not be changed." + replacementNotice,
            "Create Scene", "Cancel"))
            return;

        if (!AssetDatabase.IsValidFolder(SceneFolder))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");
            AssetDatabase.CreateFolder("Assets/Scenes", "Sarawak");
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "SarawakFieldScene";

        BuildTerrain();
        BuildSurroundingOcean();
        // Apply the rainforest ground texture and visible forest ridges during initial generation.
        // This prevents a newly built scene from keeping Unity's default checkerboard terrain.
        Terrain generatedTerrain = Object.FindAnyObjectByType<Terrain>();
        if (generatedTerrain != null) ApplySarawakTerrainLook(generatedTerrain, true);
        BuildWaterway();
        BuildRiverBanks();
        BuildRiverbankRockPrefabs();
        BuildWoodenRiverBridge();
        BuildResearchCamp();
        CreateAreaLight("Field Outpost Lantern North", new Vector3(-8f, 4.2f, 37f), new Color(1f, 0.72f, 0.43f), 2.4f, 13f);
        CreateAreaLight("Field Outpost Lantern South", new Vector3(8f, 4.2f, 37f), new Color(1f, 0.72f, 0.43f), 2.4f, 13f);
        BuildFieldCoordinator();
        // The old placeholder 4x4 was removed from the expedition route. The river skiff remains the purposeful research transport.
        BuildResearchBoat();
        BuildEcoLaboratory();
        BuildForbiddenLaboratory();
        BuildBlackwaterSecurityThreats();
        BuildResearcherRescueBay();
        ScatterVegetation();
        // Include the riverbank expedition trail in first-time scene generation,
        // not only when the optional forest-upgrade menu is run later.
        BuildForestTrail();
        BuildExpeditionTrailSignage();
        BuildSarawakWildlife();
        BuildTidalMangroveReserve();
        BuildLighting();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        LastBuildSucceeded = true;
        EditorUtility.DisplayDialog(
            "Sarawak Field Scene Created",
            "The new scene is saved at:\n" + ScenePath +
            "\n\nOpen it from the Project window. Your original TerminalScene is untouched.",
            "OK");
    }

    [MenuItem("Microalgae Hunter/Preview/Open Sarawak Field Scene")]
    public static void OpenSarawakFieldScenePreview()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Exit Play Mode First",
                "Stop Play Mode before opening the field-scene preview.", "OK");
            return;
        }

        if (!File.Exists(ScenePath))
        {
            EditorUtility.DisplayDialog("Field Scene Not Found",
                "Build the scene first using Microalgae Hunter > Build > Build Complete Playable Demo, or Microalgae Hunter > Environment > Build Sarawak Field Scene.",
                "OK");
            return;
        }

        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null || terrain.terrainData == null)
        {
            EditorUtility.DisplayDialog("Preview Could Not Be Framed",
                "The field scene opened, but no Terrain was found to frame in the Scene view.", "OK");
            return;
        }

        SceneView view = SceneView.lastActiveSceneView;
        if (view == null) view = EditorWindow.GetWindow<SceneView>();
        Vector3 centre = terrain.transform.position + terrain.terrainData.size * 0.5f;
        view.pivot = centre;
        view.rotation = Quaternion.Euler(38f, -35f, 0f);
        view.size = Mathf.Max(terrain.terrainData.size.x, terrain.terrainData.size.z) * 0.72f;
        view.orthographic = false;
        view.Repaint();
        Selection.activeObject = terrain.gameObject;
        Debug.Log("Microalgae Hunter: Sarawak field scene opened and framed for visual inspection. This is an Editor Scene view, not a Play Mode test.");
    }

    /// <summary>
    /// Refreshes only the generated nature-art layers in the currently open field scene.
    /// Gameplay objects, mission structures, player setup and the river spline are preserved.
    /// </summary>
    [MenuItem("Microalgae Hunter/Environment/Refresh Nature Showcase")]
    public static void RefreshNatureShowcase()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Exit Play Mode First",
                "Stop Play Mode before refreshing the nature showcase. No scene changes have been made.",
                "OK");
            return;
        }

        Scene activeScene = SceneManager.GetActiveScene();
        if (!activeScene.IsValid() || !activeScene.isLoaded ||
            !activeScene.name.Contains("SarawakFieldScene"))
        {
            EditorUtility.DisplayDialog("Open the Sarawak Field Scene",
                "Open Assets/Scenes/Sarawak/SarawakFieldScene.unity first. This refresh does not create or replace scenes.",
                "OK");
            return;
        }

        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null || terrain.terrainData == null)
        {
            EditorUtility.DisplayDialog("Nature Refresh Unavailable",
                "The active field scene has no valid Terrain. No changes have been made.",
                "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog(
            "Refresh Nature Showcase",
            "Refresh the expanded rainforest island, deeper winding river and estuary mouth, riverbank rocks, dense canopy, trail, wayfinding, mangrove reserve, observation-only wildlife and tropical day/night lighting?\n\nGameplay objects, mission structures and the player are preserved.",
            "Refresh Nature", "Cancel"))
            return;

        ApplySarawakTerrainLook(terrain, true);
        BuildSurroundingOcean();
        EnsureRiverChannelCarved(terrain);
        BuildWaterway();
        BuildRiverBanks();
        BuildWoodenRiverBridge();
        BuildResearchCamp();
        ScatterVegetation();
        BuildForestTrail();
        BuildExpeditionTrailSignage();
        BuildRiverbankRockPrefabs();
        BuildTidalMangroveReserve();
        BuildSarawakWildlife();
        BuildLighting();

        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        AssetDatabase.SaveAssets();
        Debug.Log("Microalgae Hunter: Nature Showcase refreshed. Generated nature layers updated; gameplay and mission roots preserved. Inspect the saved scene before entering Play Mode.");
        EditorUtility.DisplayDialog(
            "Nature Showcase Refreshed",
            "The field environment has been refreshed and saved. Use Microalgae Hunter > Preview > Open Sarawak Field Scene to frame the terrain, then use Microalgae Hunter > Play > Launch Field Demo in Play Mode for the hands-on test.",
            "OK");
    }

    private static void BuildSurroundingOcean()
    {
        GameObject previousOcean = GameObject.Find("Borneo Island - Surrounding Ocean");
        if (previousOcean != null) Object.DestroyImmediate(previousOcean);

        GameObject ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ocean.name = "Borneo Island - Surrounding Ocean";
        ocean.transform.position = Vector3.zero;
        ocean.transform.localScale = new Vector3(500f, 1f, 500f);

        // The ocean is scenery, not a walkable floor. Removing the primitive
        // collider prevents the player from standing on the water surface.
        Collider oceanCollider = ocean.GetComponent<Collider>();
        if (oceanCollider != null) Object.DestroyImmediate(oceanCollider);

        Material oceanMaterial = new Material(FindCompatibleShader());
        oceanMaterial.name = "Borneo Island Deep Tropical Ocean";
        Color seaColor = new Color(0.018f, 0.16f, 0.21f, 1f);
        oceanMaterial.color = seaColor;
        if (oceanMaterial.HasProperty("_BaseColor"))
            oceanMaterial.SetColor("_BaseColor", seaColor);
        if (oceanMaterial.HasProperty("_Color"))
            oceanMaterial.SetColor("_Color", seaColor);
        if (oceanMaterial.HasProperty("_Smoothness"))
            oceanMaterial.SetFloat("_Smoothness", 0.82f);
        if (oceanMaterial.HasProperty("_Metallic"))
            oceanMaterial.SetFloat("_Metallic", 0.12f);

        ocean.GetComponent<Renderer>().sharedMaterial =
            SaveMaterialAsset(oceanMaterial, "BorneoIslandOcean.mat");
    }

    private static void BuildTerrain()
    {
        TerrainData data = new TerrainData();
        data.heightmapResolution = 257;
        // An 800 m terrain footprint gives the island a natural circular coastline
        // with a broad ocean margin, instead of exposing the square terrain edge.
        data.size = new Vector3(1000f, 65f, 1000f);

        int resolution = data.heightmapResolution;
        float[,] heights = new float[resolution, resolution];
        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float nx = (float)x / (resolution - 1);
                float nz = (float)z / (resolution - 1);
                float broad = Mathf.PerlinNoise(nx * 3.2f + 11f, nz * 3.2f + 7f) * 0.075f;
                float detail = Mathf.PerlinNoise(nx * 11f, nz * 11f) * 0.018f;
                float edge = Mathf.Min(nx, 1f - nx, nz, 1f - nz);

                // The playable land is an irregular tropical island, not a square
                // terrain slab. A low-frequency noise field breaks the coastline
                // into coves and headlands; the outer shelf falls below sea level.
                float worldX = nx * data.size.x - data.size.x * 0.5f;
                float worldZ = nz * data.size.z - data.size.z * 0.5f;
                float coastNoise = (Mathf.PerlinNoise(
                    worldX * 0.0105f + 31f, worldZ * 0.0105f + 17f) - 0.5f) * 22f;
                float coastDistance = new Vector2(worldX, worldZ).magnitude + coastNoise;
                float islandMask = 1f - Mathf.SmoothStep(405f, 465f, coastDistance);

                // Carve a shallow, continuous river channel into the land itself.
                float riverDistance = DistanceToRiver(new Vector2(worldX, worldZ));
                // A real river corridor needs a readable bank and a bed below the
                // surrounding floodplain. The deeper cut prevents the player from
                // appearing to walk on the water surface when standing on the bed.
                float channel = 1f - Mathf.SmoothStep(10f, 38f, riverDistance);
                float riverCut = channel * 0.045f;

                // Raise the island's interior above sea level while allowing its
                // irregular coastal shelf to descend beneath the surrounding ocean.
                float interior = 0.125f + broad + detail +
                    Mathf.Clamp01(edge * 5f) * 0.045f - riverCut;
                heights[z, x] = Mathf.Clamp(interior * islandMask, 0f, 0.32f);
            }
        }
        data.SetHeights(0, 0, heights);
        string terrainDataPath = SceneFolder + "/SarawakTerrainData.asset";
        TerrainData existingTerrainData = AssetDatabase.LoadAssetAtPath<TerrainData>(terrainDataPath);
        if (existingTerrainData != null)
        {
            // Keep the persistent TerrainData asset GUID stable. Other scenes may
            // already reference this asset, so never delete/recreate it on rebuild.
            EditorUtility.CopySerialized(data, existingTerrainData);
            EditorUtility.SetDirty(existingTerrainData);
            Object.DestroyImmediate(data);
            data = existingTerrainData;
        }
        else
        {
            AssetDatabase.CreateAsset(data, terrainDataPath);
        }
        Terrain terrain = Terrain.CreateTerrainGameObject(data).GetComponent<Terrain>();
        terrain.name = "Sarawak Rainforest Terrain";
        // Lower the terrain datum so the outer island shelf can sit below sea level.
        terrain.transform.position = new Vector3(-500f, -5f, -500f);
        terrain.drawInstanced = true;
        terrain.heightmapPixelError = 8f;
        terrain.basemapDistance = 1000f;
        // The heightmap above already includes the deeper river cut. Use the
        // v3 marker checked by EnsureRiverChannelCarved so the upgrade command
        // does not carve the riverbed twice in a freshly generated scene.
        GameObject channelMarker = new GameObject("Sarawak River Channel - Carved v3");
        channelMarker.transform.SetParent(terrain.transform, false);
    }


    [MenuItem("Microalgae Hunter/Environment/Upgrade Sarawak Terrain Appearance")]
    public static void UpgradeSarawakTerrainAppearance()
    {
        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null)
        {
            EditorUtility.DisplayDialog("Sarawak Terrain", "Open SarawakFieldScene first. No Terrain was found.", "OK");
            return;
        }

        ApplySarawakTerrainLook(terrain, true);
        EditorUtility.SetDirty(terrain.terrainData);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog(
            "Sarawak Terrain Updated",
            "A natural rainforest ground texture and more visible forest ridges have been rebuilt. The river valley, camp and GREEN LAB plateau were preserved.",
            "OK");
    }

    private static Texture2D GetOrCreateTerrainTexture(string fileName, string assetName,
        Color dark, Color light, Color accent, float noiseScale)
    {
        string assetPath = SceneFolder + "/" + fileName;
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        if (texture != null) return texture;

        const int size = 256;
        Texture2D generated = new Texture2D(size, size, TextureFormat.RGB24, true);
        generated.name = assetName;
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float broad = Mathf.PerlinNoise(x * noiseScale, y * noiseScale);
                float detail = Mathf.PerlinNoise(x * noiseScale * 3.1f + 17f,
                    y * noiseScale * 3.1f + 9f);
                float variation = Mathf.Clamp01(0.68f + broad * 0.24f + detail * 0.12f);
                Color ground = Color.Lerp(dark, light, variation);
                if (detail > 0.78f) ground = Color.Lerp(ground, accent, 0.32f);
                pixels[y * size + x] = ground;
            }
        }

        generated.SetPixels(pixels);
        generated.Apply(true, false);
        File.WriteAllBytes(assetPath, generated.EncodeToPNG());
        Object.DestroyImmediate(generated);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
    }

    private static TerrainLayer GetOrCreateTerrainLayer(string fileName,
        Texture2D texture, Vector2 tileSize)
    {
        string assetPath = SceneFolder + "/" + fileName;
        TerrainLayer layer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(assetPath);
        if (layer == null)
        {
            layer = new TerrainLayer();
            AssetDatabase.CreateAsset(layer, assetPath);
        }

        layer.diffuseTexture = texture;
        layer.tileSize = tileSize;
        EditorUtility.SetDirty(layer);
        return layer;
    }

    private static void ApplySarawakTerrainLook(Terrain terrain, bool addHills)
    {
        Texture2D forestGround = GetOrCreateTerrainTexture(
            "SarawakRainforestGround.png", "Sarawak Rainforest Ground",
            new Color(0.12f, 0.19f, 0.10f), new Color(0.30f, 0.34f, 0.19f),
            new Color(0.20f, 0.16f, 0.10f), 0.075f);
        Texture2D wetBankGround = GetOrCreateTerrainTexture(
            "SarawakWetRiverbankGround.png", "Sarawak Wet Riverbank Ground",
            new Color(0.075f, 0.095f, 0.065f), new Color(0.19f, 0.17f, 0.105f),
            new Color(0.11f, 0.13f, 0.09f), 0.092f);
        Texture2D compactedGround = GetOrCreateTerrainTexture(
            "SarawakCompactedEarth.png", "Sarawak Compacted Earth",
            new Color(0.19f, 0.14f, 0.085f), new Color(0.34f, 0.26f, 0.15f),
            new Color(0.25f, 0.19f, 0.12f), 0.068f);

        TerrainLayer forestLayer = GetOrCreateTerrainLayer(
            "SarawakRainforestGround.terrainlayer", forestGround, new Vector2(34f, 34f));
        TerrainLayer bankLayer = GetOrCreateTerrainLayer(
            "SarawakWetRiverbankGround.terrainlayer", wetBankGround, new Vector2(19f, 19f));
        TerrainLayer earthLayer = GetOrCreateTerrainLayer(
            "SarawakCompactedEarth.terrainlayer", compactedGround, new Vector2(12f, 12f));

        TerrainData paintedData = terrain.terrainData;
        paintedData.terrainLayers = new TerrainLayer[] { forestLayer, bankLayer, earthLayer };
        paintedData.alphamapResolution = 256;
        int alphaResolution = paintedData.alphamapResolution;
        float[,,] groundWeights = new float[alphaResolution, alphaResolution, 3];

        // Damp sediment follows the river; compacted earth marks the forest trail
        // and research clearings; rainforest floor covers the remaining terrain.
        Vector2[] clearingCentres = {
            new Vector2(0f, 28f),
            new Vector2(92f, -105f),
            new Vector2(-145f, 170f)
        };
        for (int y = 0; y < alphaResolution; y++)
        {
            float worldZ = terrain.transform.position.z +
                (y / (float)(alphaResolution - 1)) * paintedData.size.z;
            for (int x = 0; x < alphaResolution; x++)
            {
                float worldX = terrain.transform.position.x +
                    (x / (float)(alphaResolution - 1)) * paintedData.size.x;
                Vector2 world = new Vector2(worldX, worldZ);
                float riverDistance = DistanceToRiver(world);
                float wetBank = 1f - Mathf.SmoothStep(7f, 18f, riverDistance);
                float trailBand = Mathf.SmoothStep(13f, 18f, riverDistance) *
                    (1f - Mathf.SmoothStep(25f, 31f, riverDistance));

                float clearingDistance = float.MaxValue;
                for (int i = 0; i < clearingCentres.Length; i++)
                    clearingDistance = Mathf.Min(clearingDistance,
                        Vector2.Distance(world, clearingCentres[i]));
                float clearing = 1f - Mathf.SmoothStep(20f, 39f, clearingDistance);

                float earth = Mathf.Max(trailBand, clearing) * (1f - wetBank * 0.72f);
                float bank = wetBank * 0.82f;
                float forest = Mathf.Max(0.04f, 1f - bank - earth);
                float total = forest + bank + earth;
                groundWeights[y, x, 0] = forest / total;
                groundWeights[y, x, 1] = bank / total;
                groundWeights[y, x, 2] = earth / total;
            }
        }
        paintedData.SetAlphamaps(0, 0, groundWeights);
        EditorUtility.SetDirty(paintedData);

        if (addHills)
        {
            // Rebuild from a deterministic base heightmap every time. This also
            // upgrades scenes that already contain the old, barely visible hills.
            TerrainData data = terrain.terrainData;
            int resolution = data.heightmapResolution;
            float[,] heights = new float[resolution, resolution];
            Vector2[] hillCentres = {
                new Vector2(-238f, -72f), new Vector2(-205f, 112f),
                new Vector2(-105f, 228f), new Vector2(55f, 232f),
                new Vector2(230f, 132f), new Vector2(232f, -182f),
                new Vector2(-230f, -230f), new Vector2(25f, -248f),
                new Vector2(-265f, 35f), new Vector2(265f, -35f)
            };

            for (int z = 0; z < resolution; z++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float nx = (float)x / (resolution - 1);
                    float nz = (float)z / (resolution - 1);
                    float worldX = terrain.transform.position.x + nx * data.size.x;
                    float worldZ = terrain.transform.position.z + nz * data.size.z;
                    Vector2 world = new Vector2(worldX, worldZ);
                    float broad = Mathf.PerlinNoise(nx * 3.2f + 11f, nz * 3.2f + 7f) * 0.035f;
                    float detail = Mathf.PerlinNoise(nx * 11f, nz * 11f) * 0.009f;
                    float edge = Mathf.Min(nx, 1f - nx, nz, 1f - nz);
                    float coastNoise = (Mathf.PerlinNoise(
                        worldX * 0.0105f + 31f, worldZ * 0.0105f + 17f) - 0.5f) * 22f;
                    float coastDistance = world.magnitude + coastNoise;
                    float islandMask = 1f - Mathf.SmoothStep(405f, 465f, coastDistance);
                    float baseHeight = 0.125f + broad + detail +
                        Mathf.Clamp01(edge * 5f) * 0.045f;

                    float hills = 0f;
                    for (int h = 0; h < hillCentres.Length; h++)
                    {
                        Vector2 delta = world - hillCentres[h];
                        float ridge = Mathf.Exp(-((delta.x * delta.x) / (2f * 88f * 88f)
                            + (delta.y * delta.y) / (2f * 62f * 62f)));
                        hills += 0.235f * ridge;
                    }
                    float ridgeDetail = Mathf.PerlinNoise(worldX * 0.018f + 31f,
                        worldZ * 0.018f + 7f) * 0.012f;
                    float riverDistance = DistanceToRiver(world);
                    float channel = 1f - Mathf.SmoothStep(8f, 23f, riverDistance);
                    float riverCut = channel * 0.022f;
                    if (Mathf.Abs(worldX) < 38f && worldZ > 5f && worldZ < 70f)
                        hills *= 0.12f;
                    if (Vector2.Distance(world, new Vector2(92f, -105f)) < 38f)
                        hills *= 0.12f;

                    // Keep the coastline below sea level when the optional hill
                    // refresh runs; otherwise it would restore the old square terrain.
                    heights[z, x] = Mathf.Clamp(
                        (baseHeight + hills + ridgeDetail - riverCut) * islandMask,
                        0f, 0.42f);
                }
            }

            data.SetHeights(0, 0, heights);
            GameObject marker = GameObject.Find("Sarawak Gentle Forest Hills - Applied");
            if (marker == null)
            {
                marker = new GameObject("Sarawak Forest Hills - Rebuilt");
                marker.transform.SetParent(terrain.transform, false);
            }
        }
        terrain.Flush();
    }

    private static Vector3[] GetRiverPath()
    {
        // Sarawak-inspired lowland river: broad natural meanders from forest headwaters
        // through a floodplain and into a widening coastal estuary at the map edge.
        // The path is shared by terrain carving, water, banks, bridge and vegetation placement.
        return new Vector3[] {
            new Vector3(-278f, 0f, -238f),
            new Vector3(-245f, 0f, -178f),
            new Vector3(-198f, 0f, -126f),
            new Vector3(-145f, 0f, -112f),
            new Vector3(-98f, 0f, -145f),
            new Vector3(-52f, 0f, -198f),
            new Vector3(8f, 0f, -205f),
            new Vector3(62f, 0f, -165f),
            new Vector3(112f, 0f, -104f),
            new Vector3(126f, 0f, -38f),
            new Vector3(98f, 0f, 22f),
            new Vector3(45f, 0f, 74f),
            new Vector3(28f, 0f, 132f),
            new Vector3(72f, 0f, 184f),
            new Vector3(148f, 0f, 218f),
            new Vector3(232f, 0f, 252f),
            new Vector3(292f, 0f, 278f),
            new Vector3(362f, 0f, 306f),
            new Vector3(438f, 0f, 330f)
        };
    }

    private static float GetRiverHalfWidth(float progress)
    {
        // A modest upper reach widens into a broad lower river near the estuary.
        // The upper reach stays relatively narrow; the lower river opens into
        // a broad estuary with tidal flats before joining the surrounding sea.
        return Mathf.Lerp(8f, 36f, Mathf.SmoothStep(0f, 1f, progress));
    }

    private static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        return 0.5f * ((2f * p1) + (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    private static void EnsureRiverChannelCarved(Terrain terrain)
    {
        if (GameObject.Find("Sarawak River Channel - Carved v3") != null)
            return;

        TerrainData data = terrain.terrainData;
        int resolution = data.heightmapResolution;
        float[,] heights = data.GetHeights(0, 0, resolution, resolution);

        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float worldX = terrain.transform.position.x +
                    (float)x / (resolution - 1) * data.size.x;
                float worldZ = terrain.transform.position.z +
                    (float)z / (resolution - 1) * data.size.z;
                float distance = DistanceToRiver(new Vector2(worldX, worldZ));
                float channel = 1f - Mathf.SmoothStep(10f, 38f, distance);
                heights[z, x] = Mathf.Clamp01(heights[z, x] - channel * 0.045f);
            }
        }

        data.SetHeights(0, 0, heights);
        EditorUtility.SetDirty(data);
        GameObject marker = new GameObject("Sarawak River Channel - Carved v3");
        marker.transform.SetParent(terrain.transform, false);
    }

    private static void DestroyGeneratedObject(GameObject generatedRoot)
    {
        if (generatedRoot == null) return;

        // Procedural meshes are transient Unity objects, not automatically owned
        // by the GameObject that references them. Release only non-asset meshes.
        System.Collections.Generic.HashSet<Mesh> generatedMeshes =
            new System.Collections.Generic.HashSet<Mesh>();
        MeshFilter[] filters = generatedRoot.GetComponentsInChildren<MeshFilter>(true);
        foreach (MeshFilter filter in filters)
        {
            if (filter != null && filter.sharedMesh != null &&
                !AssetDatabase.Contains(filter.sharedMesh))
                generatedMeshes.Add(filter.sharedMesh);
        }

        MeshCollider[] meshColliders =
            generatedRoot.GetComponentsInChildren<MeshCollider>(true);
        foreach (MeshCollider meshCollider in meshColliders)
        {
            if (meshCollider != null && meshCollider.sharedMesh != null &&
                !AssetDatabase.Contains(meshCollider.sharedMesh))
                generatedMeshes.Add(meshCollider.sharedMesh);
        }

        foreach (Mesh mesh in generatedMeshes)
            if (mesh != null) Object.DestroyImmediate(mesh);

        Object.DestroyImmediate(generatedRoot);
    }

    private static void BuildWaterway()
    {
        GameObject previousRiver = GameObject.Find("Sarawak Main River - Northwest to Southeast");
        if (previousRiver != null) DestroyGeneratedObject(previousRiver);
        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null)
        {
            Debug.LogError("Sarawak river could not be built: no Terrain was found in the open scene.");
            return;
        }

        Material water = new Material(FindCompatibleShader());
        water.name = "Sarawak River Water";
        water.color = new Color(0.035f, 0.25f, 0.29f, 0.88f);
        if (water.HasProperty("_BaseColor"))
            water.SetColor("_BaseColor", new Color(0.035f, 0.25f, 0.29f, 0.88f));
        if (water.HasProperty("_Smoothness")) water.SetFloat("_Smoothness", 0.92f);
        if (water.HasProperty("_Metallic")) water.SetFloat("_Metallic", 0.08f);

        // Configure the common Unity shader families for restrained transparency.
        // This lets the shallow river retain a hint of its riverbed colour instead
        // of reading as a solid painted strip. Keep a high alpha for readability.
        if (water.HasProperty("_Surface"))
        {
            water.SetFloat("_Surface", 1f);
            water.SetFloat("_Blend", 0f);
            water.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            water.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            water.SetInt("_ZWrite", 0);
            water.DisableKeyword("_ALPHATEST_ON");
            water.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            water.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            water.renderQueue = 3000;
        }
        else if (water.HasProperty("_Mode"))
        {
            water.SetFloat("_Mode", 3f);
            water.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            water.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            water.SetInt("_ZWrite", 0);
            water.DisableKeyword("_ALPHATEST_ON");
            water.EnableKeyword("_ALPHABLEND_ON");
            water.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            water.renderQueue = 3000;
        }
        else if (water.HasProperty("_SurfaceType"))
        {
            water.SetFloat("_SurfaceType", 1f);
            water.renderQueue = 3000;
        }

        water = SaveMaterialAsset(water, "SarawakRiverWater.mat");

        Vector3[] control = GetRiverPath();
        System.Collections.Generic.List<Vector3> samples = new System.Collections.Generic.List<Vector3>();
        const int stepsPerCurve = 12;
        for (int i = 0; i < control.Length - 1; i++)
        {
            Vector3 p0 = control[Mathf.Max(0, i - 1)];
            Vector3 p1 = control[i];
            Vector3 p2 = control[i + 1];
            Vector3 p3 = control[Mathf.Min(control.Length - 1, i + 2)];
            for (int step = 0; step < stepsPerCurve; step++)
                samples.Add(CatmullRom(p0, p1, p2, p3, step / (float)stepsPerCurve));
        }
        samples.Add(control[control.Length - 1]);

        const float waterLift = 0.16f;
        const float estuarySeaLevel = 0.12f;
        Vector3[] vertices = new Vector3[samples.Count * 3];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[(samples.Count - 1) * 12];
        float distanceAlongRiver = 0f;

        for (int i = 0; i < samples.Count; i++)
        {
            Vector3 tangent;
            if (i == 0) tangent = samples[1] - samples[0];
            else if (i == samples.Count - 1) tangent = samples[i] - samples[i - 1];
            else tangent = samples[i + 1] - samples[i - 1];
            tangent.y = 0f;
            tangent.Normalize();
            Vector3 side = new Vector3(-tangent.z, 0f, tangent.x);
            Vector3 centre = samples[i];
            float riverWidth = GetRiverHalfWidth(i / (float)(samples.Count - 1)) * 2f;
            Vector3 left = centre + side * (riverWidth * 0.5f);
            Vector3 right = centre - side * (riverWidth * 0.5f);

            float progress = i / (float)(samples.Count - 1);
            float mouthBlend = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.90f, 1f, progress));
            left.y = Mathf.Lerp(terrain.SampleHeight(left) + waterLift,
                estuarySeaLevel, mouthBlend);
            centre.y = Mathf.Lerp(terrain.SampleHeight(centre) + waterLift,
                estuarySeaLevel, mouthBlend);
            right.y = Mathf.Lerp(terrain.SampleHeight(right) + waterLift,
                estuarySeaLevel, mouthBlend);

            int v = i * 3;
            vertices[v] = left;
            vertices[v + 1] = centre;
            vertices[v + 2] = right;
            if (i > 0) distanceAlongRiver += Vector3.Distance(samples[i - 1], samples[i]);
            uvs[v] = new Vector2(0f, distanceAlongRiver / 12f);
            uvs[v + 1] = new Vector2(0.5f, distanceAlongRiver / 12f);
            uvs[v + 2] = new Vector2(1f, distanceAlongRiver / 12f);

            if (i < samples.Count - 1)
            {
                int t = i * 12;
                int next = v + 3;
                // Two strips, wound upward so the water is visible from above.
                triangles[t] = v;       triangles[t + 1] = next;     triangles[t + 2] = v + 1;
                triangles[t + 3] = next; triangles[t + 4] = next + 1; triangles[t + 5] = v + 1;
                triangles[t + 6] = v + 1; triangles[t + 7] = next + 1; triangles[t + 8] = v + 2;
                triangles[t + 9] = next + 1; triangles[t + 10] = next + 2; triangles[t + 11] = v + 2;
            }
        }

        Mesh riverMesh = new Mesh();
        riverMesh.name = "Sarawak Winding River Mesh";
        riverMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        riverMesh.vertices = vertices;
        riverMesh.uv = uvs;
        riverMesh.triangles = triangles;
        riverMesh.RecalculateNormals();
        riverMesh.RecalculateBounds();

        GameObject river = new GameObject("Sarawak Main River - Northwest to Southeast");
        MeshFilter filter = river.AddComponent<MeshFilter>();
        MeshRenderer renderer = river.AddComponent<MeshRenderer>();
        filter.sharedMesh = riverMesh;
        renderer.sharedMaterial = water;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        river.isStatic = true;
    }

    [MenuItem("Microalgae Hunter/Environment/Upgrade Sarawak River In Current Scene")]
    public static void UpgradeRiverInCurrentScene()
    {
        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null)
        {
            EditorUtility.DisplayDialog("Sarawak River", "Open SarawakFieldScene first. No Terrain was found.", "OK");
            return;
        }

        // Apply the riverbed once to older scenes created before the channel-carving update.
        EnsureRiverChannelCarved(terrain);

        // Remove only the old river slabs and previously generated river mesh.
        for (int i = 1; i <= 6; i++)
        {
            GameObject oldSection = GameObject.Find("River Section " + i.ToString("00"));
            if (oldSection != null) Object.DestroyImmediate(oldSection);
        }
        // BuildWaterway owns replacement and releases the previous procedural mesh.
        BuildWaterway();
        BuildRiverBanks();
        BuildWoodenRiverBridge();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog(
            "Sarawak River Updated",
            "The six block-shaped river sections have been replaced with one winding river mesh. Other scene objects were left unchanged.",
            "OK");
    }

    [MenuItem("Microalgae Hunter/Environment/Upgrade Sarawak Forest And Trail")]
    public static void UpgradeSarawakForestAndTrail()
    {
        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null)
        {
            EditorUtility.DisplayDialog("Sarawak Forest", "Open SarawakFieldScene first. No Terrain was found.", "OK");
            return;
        }

        // Replace only vegetation generated by this builder; keep buildings, river and gameplay objects.
        Transform[] roots = SceneManager.GetActiveScene().GetRootGameObjects()
            .Select(go => go.transform).ToArray();
        foreach (Transform root in roots)
        {
            if (root.name.StartsWith("Borneo Tropical Vegetation"))
                Object.DestroyImmediate(root.gameObject);
        }

        ScatterVegetation();
        BuildForestTrail();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog(
            "Sarawak Forest Updated",
            "The rainforest vegetation has been refreshed and a winding forest trail has been added beside the river. Other scene objects were left unchanged.",
            "OK");
    }

    private static void BuildForestTrail()
    {
        GameObject previous = GameObject.Find("Borneo Riverbank Forest Trail");
        if (previous != null) DestroyGeneratedObject(previous);

        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null) return;

        Vector3[] control = GetRiverPath();
        System.Collections.Generic.List<Vector3> samples =
            new System.Collections.Generic.List<Vector3>();
        const int stepsPerCurve = 10;
        for (int i = 0; i < control.Length - 1; i++)
        {
            Vector3 p0 = control[Mathf.Max(0, i - 1)];
            Vector3 p1 = control[i];
            Vector3 p2 = control[i + 1];
            Vector3 p3 = control[Mathf.Min(control.Length - 1, i + 2)];
            for (int step = 0; step < stepsPerCurve; step++)
                samples.Add(CatmullRom(p0, p1, p2, p3, step / (float)stepsPerCurve));
        }
        samples.Add(control[control.Length - 1]);

        const float trailClearance = 7.5f;
        const float trailWidth = 3.6f;
        Vector3[] vertices = new Vector3[samples.Count * 2];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[(samples.Count - 1) * 6];
        float distanceAlongTrail = 0f;

        for (int i = 0; i < samples.Count; i++)
        {
            Vector3 tangent = i == 0 ? samples[1] - samples[0] :
                (i == samples.Count - 1 ? samples[i] - samples[i - 1] :
                samples[i + 1] - samples[i - 1]);
            tangent.y = 0f;
            tangent.Normalize();
            Vector3 side = new Vector3(-tangent.z, 0f, tangent.x);
            // Follow the widening riverbank: a fixed offset would place the
            // lower-estuary trail partly over the wider water mesh.
            float riverHalfWidth = GetRiverHalfWidth(i / (float)(samples.Count - 1));
            float trailOffset = riverHalfWidth + trailClearance;
            Vector3 centre = samples[i] + side * trailOffset;
            Vector3 left = centre + side * (trailWidth * 0.5f);
            Vector3 right = centre - side * (trailWidth * 0.5f);
            left.y = terrain.SampleHeight(left) + 0.22f;
            right.y = terrain.SampleHeight(right) + 0.22f;

            vertices[i * 2] = left;
            vertices[i * 2 + 1] = right;
            if (i > 0) distanceAlongTrail += Vector3.Distance(samples[i - 1], samples[i]);
            uvs[i * 2] = new Vector2(0f, distanceAlongTrail / 8f);
            uvs[i * 2 + 1] = new Vector2(1f, distanceAlongTrail / 8f);

            if (i < samples.Count - 1)
            {
                int v = i * 2;
                int t = i * 6;
                triangles[t] = v;
                triangles[t + 1] = v + 2;
                triangles[t + 2] = v + 1;
                triangles[t + 3] = v + 1;
                triangles[t + 4] = v + 2;
                triangles[t + 5] = v + 3;
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "Borneo Riverbank Trail Mesh";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        Material trailMaterial = new Material(FindCompatibleShader());
        trailMaterial.name = "Borneo Forest Trail Earth";
        trailMaterial.color = new Color(0.25f, 0.19f, 0.12f);
        trailMaterial = SaveMaterialAsset(trailMaterial, "BorneoForestTrail.mat");

        GameObject trail = new GameObject("Borneo Riverbank Forest Trail");
        MeshFilter filter = trail.AddComponent<MeshFilter>();
        MeshRenderer renderer = trail.AddComponent<MeshRenderer>();
        filter.sharedMesh = mesh;
        renderer.sharedMaterial = trailMaterial;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = true;
        trail.isStatic = true;
    }

    /// <summary>
    /// Adds restrained, readable field-wayfinding along the riverbank trail.
    /// The signs are scenery only: they do not replace the live objective waypoint.
    /// </summary>
    private static void BuildExpeditionTrailSignage()
    {
        GameObject previous = GameObject.Find("Borneo Expedition Trail Signage");
        if (previous != null) DestroyGeneratedObject(previous);

        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        Vector3[] riverPath = GetRiverPath();
        if (terrain == null || riverPath == null || riverPath.Length < 4) return;

        GameObject root = new GameObject("Borneo Expedition Trail Signage");
        Material timber = new Material(FindCompatibleShader());
        timber.name = "Expedition Sign Timber";
        timber.color = new Color(0.16f, 0.105f, 0.065f);
        timber = SaveMaterialAsset(timber, "ExpeditionSignTimber.mat");

        Material face = new Material(FindCompatibleShader());
        face.name = "Expedition Sign Deep Teal";
        face.color = new Color(0.035f, 0.12f, 0.115f);
        face = SaveMaterialAsset(face, "ExpeditionSignDeepTeal.mat");

        int[] pathIndices = { 1, riverPath.Length / 2, riverPath.Length - 2 };
        string[] headings = { "FIELD SURVEY 01", "FIELD SURVEY 02", "ESTUARY RESEARCH" };
        string[] subtitles = { "RIVER EDGE  |  SAMPLING ZONE", "UPSTREAM  |  WATER OBSERVATION", "TIDAL REACH  |  OBSERVE CONDITIONS" };

        for (int i = 0; i < pathIndices.Length; i++)
        {
            int index = Mathf.Clamp(pathIndices[i], 1, riverPath.Length - 2);
            Vector3 tangent = riverPath[index + 1] - riverPath[index - 1];
            tangent.y = 0f;
            if (tangent.sqrMagnitude < 0.001f) continue;
            tangent.Normalize();
            Vector3 side = new Vector3(-tangent.z, 0f, tangent.x);
            float progress = index / (float)(riverPath.Length - 1);
            Vector3 position = riverPath[index] + side * (GetRiverHalfWidth(progress) + 14f);
            position.y = terrain.SampleHeight(position);
            Quaternion facing = Quaternion.LookRotation(-side, Vector3.up);

            GameObject postLeft = GameObject.CreatePrimitive(PrimitiveType.Cube);
            postLeft.name = headings[i] + " - Left Timber Post";
            postLeft.transform.SetParent(root.transform);
            postLeft.transform.position = position + tangent * -1.55f + Vector3.up * 1.25f;
            postLeft.transform.rotation = facing;
            postLeft.transform.localScale = new Vector3(0.22f, 2.5f, 0.24f);
            postLeft.GetComponent<Renderer>().sharedMaterial = timber;

            GameObject postRight = GameObject.CreatePrimitive(PrimitiveType.Cube);
            postRight.name = headings[i] + " - Right Timber Post";
            postRight.transform.SetParent(root.transform);
            postRight.transform.position = position + tangent * 1.55f + Vector3.up * 1.25f;
            postRight.transform.rotation = facing;
            postRight.transform.localScale = new Vector3(0.22f, 2.5f, 0.24f);
            postRight.GetComponent<Renderer>().sharedMaterial = timber;

            GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = headings[i] + " - Wayfinding Board";
            board.transform.SetParent(root.transform);
            board.transform.position = position + Vector3.up * 2.15f;
            board.transform.rotation = facing;
            board.transform.localScale = new Vector3(3.35f, 0.92f, 0.18f);
            board.GetComponent<Renderer>().sharedMaterial = face;

            GameObject lettering = new GameObject(headings[i] + " - Text");
            lettering.transform.SetParent(root.transform);
            lettering.transform.position = board.transform.position + (-side * 0.105f) + Vector3.up * 0.04f;
            lettering.transform.rotation = facing;
            TextMesh textMesh = lettering.AddComponent<TextMesh>();
            textMesh.text = headings[i] + "\n" + subtitles[i];
            textMesh.fontSize = 42;
            textMesh.characterSize = 0.055f;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.color = new Color(0.78f, 0.91f, 0.82f);
        }
    }

    private static void BuildRiverBanks()
    {
        GameObject previous = GameObject.Find("Sarawak Riverbank Rocks");
        if (previous != null) Object.DestroyImmediate(previous);

        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null) return;

        GameObject root = new GameObject("Sarawak Riverbank Rocks");
        Material rockMaterial = new Material(FindCompatibleShader());
        rockMaterial.name = "Sarawak Riverbank Stone";
        rockMaterial.color = new Color(0.20f, 0.24f, 0.21f);
        rockMaterial = SaveMaterialAsset(rockMaterial, "SarawakRiverbankStone.mat");

        Vector3[] path = GetRiverPath();
        Random.State previousRandomState = Random.state;
        Random.InitState(6024);

        // Natural stone clusters follow the outside of the river bends.
        // Keep them just beyond the 9 m water edge so the channel remains readable.
        for (int i = 1; i < path.Length - 1; i++)
        {
            Vector3 tangent = path[i + 1] - path[i - 1];
            tangent.y = 0f;
            tangent.Normalize();
            Vector3 side = new Vector3(-tangent.z, 0f, tangent.x);

            for (int bank = -1; bank <= 1; bank += 2)
            {
                Vector3 clusterCentre = path[i] + side * (bank * Random.Range(12f, 15f));
                int stones = Random.Range(2, 5);
                for (int stone = 0; stone < stones; stone++)
                {
                    float x = clusterCentre.x + Random.Range(-3.5f, 3.5f);
                    float z = clusterCentre.z + Random.Range(-3.5f, 3.5f);
                    Vector3 position = new Vector3(x, 0f, z);
                    position.y = terrain.SampleHeight(position);

                    GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    rock.name = "Riverbank Stone";
                    rock.transform.SetParent(root.transform);
                    rock.transform.position = position + Vector3.up * Random.Range(0.25f, 0.65f);
                    rock.transform.rotation = Quaternion.Euler(
                        Random.Range(-12f, 12f),
                        Random.Range(0f, 360f),
                        Random.Range(-12f, 12f));
                    float size = Random.Range(0.45f, 1.05f);
                    rock.transform.localScale = new Vector3(
                        size * Random.Range(1.1f, 1.8f),
                        size * Random.Range(0.45f, 0.8f),
                        size * Random.Range(0.9f, 1.5f));
                    rock.GetComponent<Renderer>().sharedMaterial = rockMaterial;
                }
            }
        }

        Random.state = previousRandomState;
    }


    private static void BuildWoodenRiverBridge()
    {
        GameObject previous = GameObject.Find("Borneo Wooden River Bridge");
        if (previous != null) Object.DestroyImmediate(previous);

        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null) return;

        Vector3[] path = GetRiverPath();
        // Place the crossing at the broad central bend, away from the research buildings.
        int pathIndex = 6;
        Vector3 tangent = path[pathIndex + 1] - path[pathIndex - 1];
        tangent.y = 0f;
        tangent.Normalize();
        Vector3 across = new Vector3(-tangent.z, 0f, tangent.x);
        Vector3 centre = path[pathIndex];

        // Align the bridge deck across the river, not along its flow.
        Quaternion rotation = Quaternion.LookRotation(across, Vector3.up);
        Vector3 bankA = centre + across * 16f;
        Vector3 bankB = centre - across * 16f;
        float bankHeightA = terrain.SampleHeight(bankA);
        float bankHeightB = terrain.SampleHeight(bankB);

        GameObject bridge = new GameObject("Borneo Wooden River Bridge");
        bridge.transform.position = new Vector3(centre.x, Mathf.Max(bankHeightA, bankHeightB) + 0.05f, centre.z);
        bridge.transform.rotation = rotation;

        Material deckMaterial = new Material(FindCompatibleShader());
        deckMaterial.name = "Borneo Bridge Dark Timber";
        deckMaterial.color = new Color(0.29f, 0.18f, 0.10f);
        deckMaterial = SaveMaterialAsset(deckMaterial, "BorneoBridgeTimber.mat");

        Material railMaterial = new Material(FindCompatibleShader());
        railMaterial.name = "Borneo Bridge Rail Timber";
        railMaterial.color = new Color(0.20f, 0.13f, 0.08f);
        railMaterial = SaveMaterialAsset(railMaterial, "BorneoBridgeRail.mat");

        // The deck spans both banks with a slight crown above the water surface.
        CreateBridgePart(bridge.transform, "Bridge Deck", new Vector3(0f, 0.1f, 0f),
            new Vector3(5.5f, 0.25f, 27f), deckMaterial);

        // Individual planks give the crossing a recognisable timber-boardwalk look.
        for (int i = 0; i < 18; i++)
        {
            float z = -12.75f + i * 1.5f;
            CreateBridgePart(bridge.transform, "Timber Plank " + (i + 1),
                new Vector3(0f, 0.3f, z), new Vector3(5.35f, 0.1f, 1.35f), deckMaterial);
        }

        // Side rails and evenly spaced posts keep the silhouette readable from a distance.
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBridgePart(bridge.transform, "Bridge Handrail",
                new Vector3(side * 2.55f, 1.8f, 0f),
                new Vector3(0.22f, 0.22f, 27f), railMaterial);

            for (int post = 0; post <= 6; post++)
            {
                float z = -13f + post * (26f / 6f);
                CreateBridgePart(bridge.transform, "Bridge Rail Post",
                    new Vector3(side * 2.55f, 1.3f, z),
                    new Vector3(0.28f, 1.25f, 0.28f), railMaterial);
            }
        }

        // Approach platforms sit on the river banks rather than blocking the channel.
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 approach = centre + across * (side * 16f);
            approach.y = terrain.SampleHeight(approach) + 0.25f;
            GameObject landing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            landing.name = "Bridge Timber Landing";
            landing.transform.SetParent(bridge.transform);
            landing.transform.position = approach;
            landing.transform.rotation = rotation;
            landing.transform.localScale = new Vector3(6.5f, 0.35f, 5f);
            landing.GetComponent<Renderer>().sharedMaterial = deckMaterial;
        }
    }

    private static void CreateBridgePart(Transform parent, string objectName,
        Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = objectName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = material;
    }

    [MenuItem("Microalgae Hunter/Gameplay/Add Field 4x4 to Current Scene")]
    public static void AddFieldVehicleToCurrentScene()
    {
        if (Object.FindAnyObjectByType<Terrain>() == null)
        {
            EditorUtility.DisplayDialog("Field 4x4",
                "Open SarawakFieldScene first. No Terrain was found in the active scene.", "OK");
            return;
        }

        BuildFieldVehicle();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Field 4x4 Added",
            "A drivable research 4x4 has been added beside the Sarawak field outpost. Press G nearby to enter; use WASD and SPACE to drive and brake.",
            "OK");
    }

    [MenuItem("Microalgae Hunter/Gameplay/Add Field Coordinator And Contracts")]
    public static void AddFieldCoordinatorToCurrentScene()
    {
        if (Object.FindAnyObjectByType<Terrain>() == null)
        {
            EditorUtility.DisplayDialog("Field Coordinator", "Open SarawakFieldScene first. No Terrain was found.", "OK");
            return;
        }
        BuildFieldCoordinator();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Field Coordinator Added",
            "The coordinator is at the field outpost. Aim at the character and press E. Accept the wildlife survey with 1, sample baseline with 2, and claim completed rewards with C.",
            "OK");
    }

    private static void BuildFieldCoordinator()
    {
        GameObject old = GameObject.Find("Sarawak Field Coordinator - Nara");
        if (old != null) Object.DestroyImmediate(old);

        Vector3 position = new Vector3(-22f, SampleTerrainHeight(-22f, 18f) + 1.05f, 18f);
        GameObject npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        npc.name = "Sarawak Field Coordinator - Nara";
        npc.transform.position = position;
        npc.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        npc.transform.localScale = new Vector3(0.78f, 1.05f, 0.78f);

        Material uniform = new Material(FindCompatibleShader());
        uniform.name = "Field Coordinator Teal Field Uniform";
        uniform.color = new Color(0.18f, 0.32f, 0.30f);
        uniform = SaveMaterialAsset(uniform, "FieldCoordinatorUniform.mat");
        npc.GetComponent<Renderer>().sharedMaterial = uniform;

        Material coat = new Material(FindCompatibleShader());
        coat.name = "Field Coordinator Research Vest";
        coat.color = new Color(0.78f, 0.84f, 0.78f);
        coat = SaveMaterialAsset(coat, "FieldCoordinatorVest.mat");

        Material skin = new Material(FindCompatibleShader());
        skin.name = "Field Coordinator Skin";
        skin.color = new Color(0.58f, 0.39f, 0.28f);
        skin = SaveMaterialAsset(skin, "FieldCoordinatorSkin.mat");

        GameObject vest = GameObject.CreatePrimitive(PrimitiveType.Cube);
        vest.name = "Research Field Vest";
        vest.transform.SetParent(npc.transform, false);
        vest.transform.localPosition = new Vector3(0f, 0.02f, 0.12f);
        vest.transform.localScale = new Vector3(0.82f, 1.1f, 0.48f);
        vest.GetComponent<Renderer>().sharedMaterial = coat;
        Collider vestCollider = vest.GetComponent<Collider>();
        if (vestCollider != null) Object.DestroyImmediate(vestCollider);

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Coordinator Head";
        head.transform.SetParent(npc.transform, false);
        head.transform.localPosition = new Vector3(0f, 0.98f, 0f);
        head.transform.localScale = new Vector3(0.48f, 0.52f, 0.48f);
        head.GetComponent<Renderer>().sharedMaterial = skin;
        Collider headCollider = head.GetComponent<Collider>();
        if (headCollider != null) Object.DestroyImmediate(headCollider);

        SarawakFieldCoordinator coordinator = npc.AddComponent<SarawakFieldCoordinator>();
        coordinator.coordinatorName = "NARA";
        coordinator.interactionDistance = 4f;
        coordinator.headTransform = head.transform;

        CreateSign(npc.transform, "FIELD COORDINATOR  |  CONTRACTS",
            position + new Vector3(0f, 3.0f, 0f), 0.85f, new Color(0.35f, 1f, 0.78f));
    }

    private static void BuildFieldVehicle()
    {
        GameObject previous = GameObject.Find("Sarawak Field 4x4");
        if (previous != null) Object.DestroyImmediate(previous);

        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null) return;

        Vector3 position = new Vector3(23f, 0f, 7f);
        position.y = terrain.SampleHeight(position) + 0.05f;

        GameObject vehicle = new GameObject("Sarawak Field 4x4");
        vehicle.transform.position = position;
        vehicle.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        BoxCollider collider = vehicle.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, 0.9f, 0f);
        collider.size = new Vector3(2f, 1.7f, 3.9f);

        Rigidbody body = vehicle.AddComponent<Rigidbody>();
        body.mass = 1250f;
        body.drag = 0.35f;
        body.angularDrag = 2.5f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        Material bodyMaterial = new Material(FindCompatibleShader());
        bodyMaterial.name = "Field 4x4 Forest Green";
        bodyMaterial.color = new Color(0.16f, 0.25f, 0.19f);
        bodyMaterial = SaveMaterialAsset(bodyMaterial, "Field4x4ForestGreen.mat");

        Material trimMaterial = new Material(FindCompatibleShader());
        trimMaterial.name = "Field 4x4 Dark Trim";
        trimMaterial.color = new Color(0.075f, 0.085f, 0.08f);
        trimMaterial = SaveMaterialAsset(trimMaterial, "Field4x4DarkTrim.mat");

        Material glassMaterial = new Material(FindCompatibleShader());
        glassMaterial.name = "Field 4x4 Window Tint";
        glassMaterial.color = new Color(0.16f, 0.25f, 0.27f, 0.82f);
        glassMaterial = SaveMaterialAsset(glassMaterial, "Field4x4WindowTint.mat");

        GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chassis.name = "4x4 Chassis";
        chassis.transform.SetParent(vehicle.transform, false);
        chassis.transform.localPosition = new Vector3(0f, 0.78f, 0f);
        chassis.transform.localScale = new Vector3(1.9f, 0.72f, 3.65f);
        chassis.GetComponent<Renderer>().sharedMaterial = bodyMaterial;
        Object.DestroyImmediate(chassis.GetComponent<Collider>());

        GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = "Research Cabin";
        cabin.transform.SetParent(vehicle.transform, false);
        cabin.transform.localPosition = new Vector3(0f, 1.48f, -0.2f);
        cabin.transform.localScale = new Vector3(1.52f, 0.78f, 1.78f);
        cabin.GetComponent<Renderer>().sharedMaterial = bodyMaterial;
        Object.DestroyImmediate(cabin.GetComponent<Collider>());

        GameObject windshield = GameObject.CreatePrimitive(PrimitiveType.Cube);
        windshield.name = "Front Windscreen";
        windshield.transform.SetParent(vehicle.transform, false);
        windshield.transform.localPosition = new Vector3(0f, 1.52f, 0.72f);
        windshield.transform.localScale = new Vector3(1.38f, 0.55f, 0.035f);
        windshield.GetComponent<Renderer>().sharedMaterial = glassMaterial;
        Object.DestroyImmediate(windshield.GetComponent<Collider>());

        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = -1; axle <= 1; axle += 2)
            {
                GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "All-Terrain Wheel";
                wheel.transform.SetParent(vehicle.transform, false);
                wheel.transform.localPosition = new Vector3(side * 0.98f, 0.43f, axle * 1.18f);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localScale = new Vector3(0.72f, 0.27f, 0.72f);
                wheel.GetComponent<Renderer>().sharedMaterial = trimMaterial;
                Object.DestroyImmediate(wheel.GetComponent<Collider>());
            }
        }

        Transform seat = new GameObject("Driver Seat").transform;
        seat.SetParent(vehicle.transform, false);
        seat.localPosition = new Vector3(0f, 1.2f, -0.25f);

        Transform cameraAnchor = new GameObject("Driving Camera Anchor").transform;
        cameraAnchor.SetParent(vehicle.transform, false);
        cameraAnchor.localPosition = new Vector3(0f, 1.85f, 0f);

        Transform exitPoint = new GameObject("Driver Exit Point").transform;
        exitPoint.SetParent(vehicle.transform, false);
        exitPoint.localPosition = new Vector3(1.8f, 0.25f, 0.2f);

        FieldVehicleController driving = vehicle.AddComponent<FieldVehicleController>();
        driving.driverSeat = seat;
        driving.cameraAnchor = cameraAnchor;
        driving.exitPoint = exitPoint;
    }

    [MenuItem("Microalgae Hunter/Gameplay/Add River Research Boat And Jetty")]
    public static void AddResearchBoatToCurrentScene()
    {
        if (Object.FindAnyObjectByType<Terrain>() == null)
        {
            EditorUtility.DisplayDialog("River Research Boat",
                "Open SarawakFieldScene first. No Terrain was found in the active scene.", "OK");
            return;
        }

        BuildResearchBoat();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("River Research Boat Added",
            "A research skiff and timber river jetty have been added. Walk to the jetty and press G near the boat to board. Use WASD and mouse look; return close to the jetty before pressing G to disembark.",
            "OK");
    }

    private static void BuildResearchBoat()
    {
        GameObject previousBoat = GameObject.Find("Sarawak River Research Skiff");
        if (previousBoat != null) Object.DestroyImmediate(previousBoat);
        GameObject previousJetty = GameObject.Find("Sarawak River Research Jetty");
        if (previousJetty != null) Object.DestroyImmediate(previousJetty);

        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null) return;

        Material hullMaterial = new Material(FindCompatibleShader());
        hullMaterial.name = "River Skiff Deep Teal Hull";
        hullMaterial.color = new Color(0.055f, 0.20f, 0.20f);
        hullMaterial = SaveMaterialAsset(hullMaterial, "RiverSkiffHull.mat");

        Material deckMaterial = new Material(FindCompatibleShader());
        deckMaterial.name = "River Skiff Warm Deck";
        deckMaterial.color = new Color(0.52f, 0.39f, 0.23f);
        deckMaterial = SaveMaterialAsset(deckMaterial, "RiverSkiffDeck.mat");

        Material trimMaterial = new Material(FindCompatibleShader());
        trimMaterial.name = "River Skiff Dark Trim";
        trimMaterial.color = new Color(0.09f, 0.12f, 0.12f);
        trimMaterial = SaveMaterialAsset(trimMaterial, "RiverSkiffTrim.mat");

        Material canopyMaterial = new Material(FindCompatibleShader());
        canopyMaterial.name = "River Skiff Research Canopy";
        canopyMaterial.color = new Color(0.76f, 0.82f, 0.74f);
        canopyMaterial = SaveMaterialAsset(canopyMaterial, "RiverSkiffCanopy.mat");

        Vector3 boatPosition = new Vector3(53f, 0f, 82f);
        boatPosition.y = terrain.SampleHeight(boatPosition) + 0.16f;
        Vector3 riverDirection = new Vector3(-17f, 0f, 58f).normalized;

        GameObject boat = new GameObject("Sarawak River Research Skiff");
        boat.transform.position = boatPosition;
        boat.transform.rotation = Quaternion.LookRotation(riverDirection, Vector3.up);

        BoxCollider hullCollider = boat.AddComponent<BoxCollider>();
        hullCollider.center = new Vector3(0f, 0.25f, 0f);
        hullCollider.size = new Vector3(2.25f, 0.65f, 4.8f);

        Rigidbody body = boat.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;

        GameObject hull = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hull.name = "Skiff Hull";
        hull.transform.SetParent(boat.transform, false);
        hull.transform.localPosition = new Vector3(0f, 0.22f, 0f);
        hull.transform.localScale = new Vector3(2.15f, 0.55f, 4.65f);
        hull.GetComponent<Renderer>().sharedMaterial = hullMaterial;
        Object.DestroyImmediate(hull.GetComponent<Collider>());

        GameObject deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
        deck.name = "Open Research Deck";
        deck.transform.SetParent(boat.transform, false);
        deck.transform.localPosition = new Vector3(0f, 0.53f, 0.05f);
        deck.transform.localScale = new Vector3(1.85f, 0.12f, 3.7f);
        deck.GetComponent<Renderer>().sharedMaterial = deckMaterial;
        Object.DestroyImmediate(deck.GetComponent<Collider>());

        GameObject bow = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bow.name = "Raised Bow";
        bow.transform.SetParent(boat.transform, false);
        bow.transform.localPosition = new Vector3(0f, 0.48f, 1.85f);
        bow.transform.localScale = new Vector3(1.75f, 0.35f, 0.75f);
        bow.GetComponent<Renderer>().sharedMaterial = hullMaterial;
        Object.DestroyImmediate(bow.GetComponent<Collider>());

        GameObject console = GameObject.CreatePrimitive(PrimitiveType.Cube);
        console.name = "Navigation And Sample Console";
        console.transform.SetParent(boat.transform, false);
        console.transform.localPosition = new Vector3(0f, 0.95f, -1.05f);
        console.transform.localScale = new Vector3(0.95f, 0.72f, 0.55f);
        console.GetComponent<Renderer>().sharedMaterial = trimMaterial;
        Object.DestroyImmediate(console.GetComponent<Collider>());

        GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        canopy.name = "Light Research Canopy";
        canopy.transform.SetParent(boat.transform, false);
        canopy.transform.localPosition = new Vector3(0f, 1.75f, -0.85f);
        canopy.transform.localScale = new Vector3(1.75f, 0.12f, 1.7f);
        canopy.GetComponent<Renderer>().sharedMaterial = canopyMaterial;
        Object.DestroyImmediate(canopy.GetComponent<Collider>());

        for (int side = -1; side <= 1; side += 2)
        {
            GameObject support = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            support.name = "Canopy Support";
            support.transform.SetParent(boat.transform, false);
            support.transform.localPosition = new Vector3(side * 0.72f, 1.28f, -0.85f);
            support.transform.localScale = new Vector3(0.055f, 0.48f, 0.055f);
            support.GetComponent<Renderer>().sharedMaterial = trimMaterial;
            Object.DestroyImmediate(support.GetComponent<Collider>());
        }

        Transform cameraAnchor = new GameObject("Skiff Camera Anchor").transform;
        cameraAnchor.SetParent(boat.transform, false);
        cameraAnchor.localPosition = new Vector3(0f, 1.1f, 0f);

        Vector3 dockPosition = new Vector3(61f, 0f, 91f);
        dockPosition.y = terrain.SampleHeight(dockPosition) + 0.55f;
        GameObject jetty = new GameObject("Sarawak River Research Jetty");
        jetty.transform.position = dockPosition;

        Vector3 walkwayDirection = new Vector3(8f, 0f, 9f).normalized;
        float walkwayYaw = Mathf.Atan2(walkwayDirection.x, walkwayDirection.z) * Mathf.Rad2Deg;
        GameObject walkway = GameObject.CreatePrimitive(PrimitiveType.Cube);
        walkway.name = "Timber Jetty Walkway";
        walkway.transform.SetParent(jetty.transform, false);
        walkway.transform.localPosition = new Vector3(-3.5f, -0.1f, -4f);
        walkway.transform.localRotation = Quaternion.Euler(0f, walkwayYaw, 0f);
        walkway.transform.localScale = new Vector3(3.2f, 0.32f, 11f);
        walkway.GetComponent<Renderer>().sharedMaterial = deckMaterial;

        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platform.name = "Research Boarding Platform";
        platform.transform.SetParent(jetty.transform, false);
        platform.transform.localPosition = new Vector3(0f, 0f, 0f);
        platform.transform.localScale = new Vector3(5.2f, 0.42f, 6.2f);
        platform.GetComponent<Renderer>().sharedMaterial = deckMaterial;

        for (int x = -1; x <= 1; x += 2)
        {
            for (int z = -1; z <= 1; z += 2)
            {
                GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                post.name = "Jetty Support Post";
                post.transform.SetParent(jetty.transform, false);
                post.transform.localPosition = new Vector3(x * 2.0f, -0.9f, z * 2.3f);
                post.transform.localScale = new Vector3(0.22f, 1.0f, 0.22f);
                post.GetComponent<Renderer>().sharedMaterial = trimMaterial;
            }
        }

        CreateSign(jetty.transform, "RIVER RESEARCH JETTY  |  BOARD SKIFF",
            dockPosition + new Vector3(0f, 2.4f, 0f), 1.0f, new Color(0.72f, 1f, 0.86f));

        Transform dockPoint = new GameObject("Jetty Disembark Point").transform;
        dockPoint.SetParent(jetty.transform, false);
        dockPoint.localPosition = new Vector3(0f, 0.2f, 0f);

        SarawakResearchBoatController controller = boat.AddComponent<SarawakResearchBoatController>();
        controller.cameraAnchor = cameraAnchor;
        // Disembark onto the fixed jetty, never into the river beside the moving boat.
        controller.exitPoint = dockPoint;
        controller.dockPoint = dockPoint;
        controller.riverWaypoints = BuildRiverNavigationPath();
        controller.boardingDistance = 8.5f;
        controller.disembarkDockDistance = 14f;
        controller.forwardSpeed = 7.5f;
        controller.reverseSpeed = 3f;
        BuildRiverTransectStations(controller.riverWaypoints, terrain);
    }

    private static void BuildRiverTransectStations(Vector3[] riverPath, Terrain terrain)
    {
        GameObject root = new GameObject("Sarawak River Survey Transect Stations");
        string[] names = { "Upper Canopy Reach", "Forest Bend", "Peatland Transition", "Lower Estuary Reach" };
        string[] notes = {
            "Shaded freshwater reach beneath dense riparian canopy",
            "Flowing freshwater bend with mixed bank vegetation",
            "Freshwater-to-brackish transition; salinity must be measured, not assumed",
            "Lower river reach influenced by tidal and estuarine conditions"
        };
        int[] indices = {
            Mathf.Clamp(riverPath.Length / 6, 0, riverPath.Length - 1),
            Mathf.Clamp(riverPath.Length / 3, 0, riverPath.Length - 1),
            Mathf.Clamp(riverPath.Length * 2 / 3, 0, riverPath.Length - 1),
            Mathf.Clamp(riverPath.Length * 5 / 6, 0, riverPath.Length - 1)
        };

        Material buoyMaterial = new Material(FindCompatibleShader());
        buoyMaterial.name = "River Transect Buoy Amber";
        buoyMaterial.color = new Color(1f, 0.58f, 0.12f);
        buoyMaterial = SaveMaterialAsset(buoyMaterial, "RiverTransectBuoy.mat");

        for (int i = 0; i < indices.Length; i++)
        {
            Vector3 position = riverPath[indices[i]];
            position.y = terrain.SampleHeight(position) + 0.35f;
            GameObject station = new GameObject("River Transect " + (i + 1).ToString("00") + " - " + names[i]);
            station.transform.SetParent(root.transform, true);
            station.transform.position = position;
            SarawakRiverTransectStation survey = station.AddComponent<SarawakRiverTransectStation>();
            survey.stationId = "RIVER-" + (i + 1).ToString("00");
            survey.stationName = names[i];
            survey.habitatNote = notes[i];
            survey.interactionDistance = 13f;

            GameObject buoy = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            buoy.name = "Survey Buoy";
            buoy.transform.SetParent(station.transform, false);
            buoy.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            buoy.transform.localScale = new Vector3(0.42f, 0.34f, 0.42f);
            buoy.GetComponent<Renderer>().sharedMaterial = buoyMaterial;
            Object.DestroyImmediate(buoy.GetComponent<Collider>());

            GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            beacon.name = "Transect Marker";
            beacon.transform.SetParent(station.transform, false);
            beacon.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            beacon.transform.localScale = Vector3.one * 0.28f;
            beacon.GetComponent<Renderer>().sharedMaterial = buoyMaterial;
            Object.DestroyImmediate(beacon.GetComponent<Collider>());
        }
    }

    private static Vector3[] BuildRiverNavigationPath()
    {
        Vector3[] control = GetRiverPath();
        System.Collections.Generic.List<Vector3> samples =
            new System.Collections.Generic.List<Vector3>();
        const int stepsPerCurve = 12;

        for (int i = 0; i < control.Length - 1; i++)
        {
            Vector3 p0 = control[Mathf.Max(0, i - 1)];
            Vector3 p1 = control[i];
            Vector3 p2 = control[i + 1];
            Vector3 p3 = control[Mathf.Min(control.Length - 1, i + 2)];
            for (int step = 0; step < stepsPerCurve; step++)
                samples.Add(CatmullRom(p0, p1, p2, p3, step / (float)stepsPerCurve));
        }

        samples.Add(control[control.Length - 1]);
        return samples.ToArray();
    }

    private static void BuildResearchCamp()
    {
        GameObject previousCamp = GameObject.Find("Sarawak Field Research Outpost");
        if (previousCamp != null) Object.DestroyImmediate(previousCamp);
        GameObject camp = new GameObject("Sarawak Field Research Outpost");
        // A legible field research hub: raised foundation, separate wings,
        // glazed entrance, roof canopy and a clearly marked operations frontage.
        CreateBlock(camp.transform, "Main Research Lab Foundation",
            new Vector3(0f, 0.25f, 35f), new Vector3(22f, 0.5f, 15f),
            new Color(0.22f, 0.28f, 0.26f));
        CreateBlock(camp.transform, "Research Lab Rear Wall",
            new Vector3(0f, 3.3f, 41.5f), new Vector3(21f, 6.1f, 0.8f),
            new Color(0.56f, 0.64f, 0.59f));
        CreateBlock(camp.transform, "Research Lab West Wing",
            new Vector3(-10.2f, 3.3f, 35f), new Vector3(0.8f, 6.1f, 13f),
            new Color(0.56f, 0.64f, 0.59f));
        CreateBlock(camp.transform, "Research Lab East Wing",
            new Vector3(10.2f, 3.3f, 35f), new Vector3(0.8f, 6.1f, 13f),
            new Color(0.56f, 0.64f, 0.59f));
        CreateBlock(camp.transform, "Research Lab Roof Canopy",
            new Vector3(0f, 6.55f, 35f), new Vector3(23f, 0.55f, 16f),
            new Color(0.09f, 0.18f, 0.17f));
        CreateBlock(camp.transform, "Research Lab Entrance Glass West",
            new Vector3(-3.3f, 3.0f, 28.6f), new Vector3(5.4f, 5.2f, 0.16f),
            new Color(0.20f, 0.42f, 0.43f));
        CreateBlock(camp.transform, "Research Lab Entrance Glass East",
            new Vector3(3.3f, 3.0f, 28.6f), new Vector3(5.4f, 5.2f, 0.16f),
            new Color(0.20f, 0.42f, 0.43f));
        CreateBlock(camp.transform, "Research Lab Entrance Header",
            new Vector3(0f, 5.9f, 28.6f), new Vector3(12f, 0.65f, 0.5f),
            new Color(0.09f, 0.18f, 0.17f));
        CreateSign(camp.transform, "FIELD RESEARCH CENTRE  |  OPERATIONS",
            new Vector3(0f, 7.6f, 28.2f), 1.15f, new Color(0.70f, 0.94f, 0.83f));
        CreateBlock(camp.transform, "Covered Sample Station", new Vector3(15f, 1.8f, 20f),
            new Vector3(9f, 3.6f, 8f), new Color(0.24f, 0.29f, 0.25f));
        CreateBlock(camp.transform, "Solar Canopy", new Vector3(0f, 7.0f, 35f),
            new Vector3(24f, 0.22f, 17f), new Color(0.08f, 0.15f, 0.18f));
        CreateBlock(camp.transform, "Sample Storage", new Vector3(-13f, 1.5f, 25f),
            new Vector3(5f, 3f, 6f), new Color(0.30f, 0.37f, 0.33f));
        CreateBlock(camp.transform, "Field Equipment Crate", new Vector3(12f, 0.8f, 12f),
            new Vector3(2f, 1.6f, 2f), new Color(0.18f, 0.23f, 0.20f));
        CreateAreaLight("Field Research Centre Entrance Light",
            new Vector3(0f, 5.2f, 27.2f), new Color(0.78f, 0.90f, 0.82f), 4.5f, 19f);
        CreateAreaLight("Field Research Centre North Light",
            new Vector3(0f, 5.5f, 43f), new Color(0.62f, 0.78f, 0.72f), 3.2f, 15f);

        // Enlarge the field centre while keeping its centre point in place.
        ScaleGeneratedRootAroundPoint(camp.transform, new Vector3(0f, 0f, 35f), 1.45f);
    }

    private static void CreateBlock(Transform parent, string objectName, Vector3 position,
        Vector3 scale, Color color)
    {
        GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = objectName;
        block.transform.SetParent(parent);
        block.transform.position = position;
        block.transform.localScale = scale;
        Material material = new Material(FindCompatibleShader());
        material.color = color;
        material = SaveMaterialAsset(material, objectName.Replace(" ", "") + ".mat");
        block.GetComponent<Renderer>().sharedMaterial = material;
    }


    private static void BuildEcoLaboratory()
    {
        GameObject previousLab = GameObject.Find("GREEN LAB - Sarawak Eco Research Centre");
        if (previousLab != null) Object.DestroyImmediate(previousLab);
        GameObject lab = new GameObject("GREEN LAB - Sarawak Eco Research Centre");
        Vector3 centre = new Vector3(92f, 0f, -105f);

        CreateBlock(lab.transform, "GreenLab Foundation", centre + new Vector3(0f, 0.15f, 0f),
            new Vector3(34f, 0.3f, 24f), new Color(0.25f, 0.34f, 0.29f));
        BuildGreenLabArchitecture(lab.transform, centre);
        CreateBlock(lab.transform, "GreenLab Living Roof", centre + new Vector3(0f, 12.4f, 0f),
            new Vector3(34f, 0.8f, 24f), new Color(0.16f, 0.34f, 0.20f));
        CreateBlock(lab.transform, "GreenLab Solar Array", centre + new Vector3(-13f, 13.2f, -3f),
            new Vector3(8f, 0.25f, 12f), new Color(0.08f, 0.16f, 0.23f));
        CreateBlock(lab.transform, "GreenLab Sliding Glass Door Left", centre + new Vector3(-4.7f, 2.5f, 9.9f),
            new Vector3(3.1f, 5f, 0.22f), new Color(0.34f, 0.62f, 0.60f));
        CreateBlock(lab.transform, "GreenLab Sliding Glass Door Right", centre + new Vector3(4.7f, 2.5f, 9.9f),
            new Vector3(3.1f, 5f, 0.22f), new Color(0.34f, 0.62f, 0.60f));

        CreateSign(lab.transform, "GREEN LAB  |  SARAWAK ECO RESEARCH",
            centre + new Vector3(0f, 5.8f, 12.7f), 2.0f, new Color(0.72f, 1f, 0.82f));

        CreateTank(lab.transform, "Algae Photobioreactor A", centre + new Vector3(-9f, 3.2f, -2f),
            new Color(0.15f, 0.85f, 0.48f), 2.2f);
        CreateTank(lab.transform, "Algae Photobioreactor B", centre + new Vector3(0f, 3.2f, -2f),
            new Color(0.18f, 0.72f, 0.82f), 2.2f);
        CreateTank(lab.transform, "Algae Photobioreactor C", centre + new Vector3(9f, 3.2f, -2f),
            new Color(0.55f, 0.85f, 0.25f), 2.2f);

        CreateAreaLight("GreenLab Sustainable Lighting", centre + new Vector3(0f, 9f, -5f),
            new Color(0.48f, 1f, 0.72f), 7f, 18f);

        BuildMicroscopeStation(lab.transform, centre);
        CreateAreaLight("GreenLab Entrance Warm Exterior Light", centre + new Vector3(0f, 5.2f, 13.4f), new Color(0.78f, 0.88f, 0.76f), 2.8f, 15f);
        CreateAreaLight("GreenLab East Perimeter Light", centre + new Vector3(16f, 4.2f, 0f), new Color(0.42f, 0.72f, 0.78f), 2.2f, 12f);
        CreateAreaLight("GreenLab West Perimeter Light", centre + new Vector3(-16f, 4.2f, 0f), new Color(0.42f, 0.72f, 0.78f), 2.2f, 12f);

        // Expand the explorable lab hall and its equipment without moving its site.
        ScaleGeneratedRootAroundPoint(lab.transform, centre, 1.25f);
    }

    [MenuItem("Microalgae Hunter/Environment/Upgrade Lab Scale + Stable Night Sky")]
    public static void UpgradeLabScaleAndNightSky()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Stop Play Mode", "Stop Play Mode before applying this upgrade.", "OK");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded || !scene.name.Contains("SarawakFieldScene"))
        {
            EditorUtility.DisplayDialog("Open Sarawak Field Scene",
                "Open SarawakFieldScene.unity first. No scene was changed.", "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("Upgrade Research Facilities",
            "Rebuild and enlarge the generated Field Research Centre and GREEN LAB, then stabilise the night stars. Terrain, river, player, samples and missions are preserved.",
            "Apply Upgrade", "Cancel")) return;

        BuildResearchCamp();
        BuildEcoLaboratory();

        SarawakNightSky nightSky = Object.FindAnyObjectByType<SarawakNightSky>();
        if (nightSky != null)
        {
            nightSky.starCount = 360;
            nightSky.starRadius = 850f;
            EditorUtility.SetDirty(nightSky);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Research Facilities Updated",
            "Field Research Centre enlarged by 45%, GREEN LAB enlarged by 25%, and fixed-star sky settings updated. Inspect in Play Mode.",
            "OK");
    }

    private static void ScaleGeneratedRootAroundPoint(Transform root, Vector3 worldPivot, float factor)
    {
        if (root == null || factor <= 0f) return;
        root.position = worldPivot + (root.position - worldPivot) * factor;
        root.localScale = root.localScale * factor;
    }

    private static void BuildGreenLabArchitecture(Transform parent, Vector3 centre)
    {
        // A recognizable research facility: separate structural walls, glazed
        // observation bays, a clear entrance and an open interior volume.
        Color wall = new Color(0.72f, 0.79f, 0.73f);
        Color frame = new Color(0.12f, 0.22f, 0.20f);
        Color glass = new Color(0.20f, 0.48f, 0.48f);

        CreateBlock(parent, "GreenLab North Structural Wall",
            centre + new Vector3(0f, 6.15f, -9.5f), new Vector3(30f, 11.7f, 0.8f), wall);
        for (int side = -1; side <= 1; side += 2)
        {
            CreateBlock(parent, "GreenLab Lower Side Wall " + side,
                centre + new Vector3(side * 14.5f, 1.8f, 0f), new Vector3(0.8f, 3.0f, 20f), wall);
            CreateBlock(parent, "GreenLab Upper Side Wall " + side,
                centre + new Vector3(side * 14.5f, 11.1f, 0f), new Vector3(0.8f, 1.8f, 20f), wall);
            for (int pier = -1; pier <= 1; pier++)
            {
                CreateBlock(parent, "GreenLab Structural Pier " + side + " " + pier,
                    centre + new Vector3(side * 14.5f, 6.3f, pier * 8f),
                    new Vector3(0.8f, 6.0f, 0.9f), frame);
            }
        }
        CreateBlock(parent, "GreenLab Front Wing Left",
            centre + new Vector3(-10.5f, 6.15f, 9.5f), new Vector3(8f, 11.7f, 0.8f), wall);
        CreateBlock(parent, "GreenLab Front Wing Right",
            centre + new Vector3(10.5f, 6.15f, 9.5f), new Vector3(8f, 11.7f, 0.8f), wall);
        CreateBlock(parent, "GreenLab Entrance Header",
            centre + new Vector3(0f, 11.1f, 9.5f), new Vector3(13f, 1.8f, 0.8f), frame);

        // Tall glazed windows break up the solid wall surfaces and reveal the
        // illuminated laboratory interior from the forest approach.
        for (int side = -1; side <= 1; side += 2)
        {
            for (int bay = -1; bay <= 1; bay += 2)
            {
                CreateBlock(parent, "GreenLab Observation Glass " + side + " " + bay,
                    centre + new Vector3(side * 14.5f, 6.3f, bay * 4f),
                    new Vector3(0.10f, 5.8f, 6.7f), glass);
                CreateBlock(parent, "GreenLab Window Transom " + side + " " + bay,
                    centre + new Vector3(side * 14.58f, 6.3f, bay * 4f),
                    new Vector3(0.14f, 0.12f, 6.8f), frame);
            }
        }

        for (int i = -1; i <= 1; i += 2)
        {
            CreateBlock(parent, "GreenLab Entrance Pillar " + i,
                centre + new Vector3(i * 6.7f, 6.15f, 9.5f),
                new Vector3(0.55f, 11.7f, 0.9f), frame);
        }
    }

    private static void BuildMicroscopeStation(Transform parent, Vector3 centre)
    {
        // The microscope is placed inside the new open-plan laboratory hall.
        Vector3 stationPosition = centre + new Vector3(0f, 0.3f, 0f);
        CreateBlock(parent, "GREEN LAB Microscope Workbench",
            stationPosition + new Vector3(0f, 0.85f, 0f),
            new Vector3(3.8f, 1.1f, 1.8f), new Color(0.12f, 0.20f, 0.19f));

        Transform bench = parent.Find("GREEN LAB Microscope Workbench");
        if (bench != null)
            bench.gameObject.AddComponent<MicroscopeStation>();

        CreateBlock(parent, "Microscope Display Screen",
            stationPosition + new Vector3(0f, 2.0f, -0.45f),
            new Vector3(1.55f, 1.0f, 0.16f), new Color(0.025f, 0.12f, 0.14f));
        CreateBlock(parent, "Microscope Display Glow",
            stationPosition + new Vector3(0f, 2.0f, -0.34f),
            new Vector3(1.35f, 0.78f, 0.035f), new Color(0.12f, 0.82f, 0.67f));

        GameObject microscope = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        microscope.name = "Digital Research Microscope";
        microscope.transform.SetParent(parent);
        microscope.transform.position = stationPosition + new Vector3(-0.85f, 1.75f, 0.15f);
        microscope.transform.localScale = new Vector3(0.38f, 0.65f, 0.38f);
        Collider scopeCollider = microscope.GetComponent<Collider>();
        if (scopeCollider != null) Object.DestroyImmediate(scopeCollider);
        Renderer scopeRenderer = microscope.GetComponent<Renderer>();
        if (scopeRenderer != null)
        {
            Material scopeMaterial = new Material(FindCompatibleShader());
            scopeMaterial.color = new Color(0.72f, 0.78f, 0.72f);
            scopeRenderer.sharedMaterial = scopeMaterial;
        }

        CreateSign(parent, "MICROSCOPE  |  SAMPLE ANALYSIS  |  PRESS E",
            stationPosition + new Vector3(0f, 2.75f, 0.9f), 1.0f,
            new Color(0.35f, 1f, 0.78f));
    }

    private static void BuildForbiddenLaboratory()
    {
        GameObject lab = new GameObject("RESTRICTED - Blackwater Bio Experiment Facility");
        Vector3 centre = new Vector3(-145f, 0f, 170f);

        CreateBlock(lab.transform, "Blackwater Concrete Base", centre + new Vector3(0f, 1f, 0f),
            new Vector3(38f, 2f, 30f), new Color(0.16f, 0.18f, 0.18f));
        // Build the facility as separate walls instead of one solid block so the
        // player can enter the research room after unlocking the security door.
        CreateBlock(lab.transform, "Blackwater Front Wall Left", centre + new Vector3(-13f, 7f, 13f),
            new Vector3(8f, 12f, 1f), new Color(0.12f, 0.15f, 0.17f));
        CreateBlock(lab.transform, "Blackwater Front Wall Right", centre + new Vector3(13f, 7f, 13f),
            new Vector3(8f, 12f, 1f), new Color(0.12f, 0.15f, 0.17f));
        CreateBlock(lab.transform, "Blackwater Front Lintel", centre + new Vector3(0f, 11f, 13f),
            new Vector3(18f, 4f, 1f), new Color(0.12f, 0.15f, 0.17f));
        CreateBlock(lab.transform, "Blackwater Rear Wall", centre + new Vector3(0f, 7f, -13f),
            new Vector3(34f, 12f, 1f), new Color(0.12f, 0.15f, 0.17f));
        CreateBlock(lab.transform, "Blackwater Left Wall", centre + new Vector3(-17f, 7f, 0f),
            new Vector3(1f, 12f, 26f), new Color(0.12f, 0.15f, 0.17f));
        CreateBlock(lab.transform, "Blackwater Right Wall", centre + new Vector3(17f, 7f, 0f),
            new Vector3(1f, 12f, 26f), new Color(0.12f, 0.15f, 0.17f));
        CreateBlock(lab.transform, "Blackwater Roof", centre + new Vector3(0f, 13.2f, 0f),
            new Vector3(38f, 0.8f, 30f), new Color(0.08f, 0.09f, 0.10f));
        CreateBlock(lab.transform, "Restricted Security Door", centre + new Vector3(0f, 3f, 13.4f),
            new Vector3(7f, 6f, 0.5f), new Color(0.28f, 0.12f, 0.10f));
        Transform securityDoor = lab.transform.Find("Restricted Security Door");
        if (securityDoor != null) securityDoor.gameObject.AddComponent<BlackwaterFacilityDoor>();
        CreateBlock(lab.transform, "Warning Stripe Left", centre + new Vector3(-12f, 1.4f, 15.1f),
            new Vector3(5f, 0.35f, 0.4f), new Color(1f, 0.65f, 0.05f));
        CreateBlock(lab.transform, "Warning Stripe Right", centre + new Vector3(12f, 1.4f, 15.1f),
            new Vector3(5f, 0.35f, 0.4f), new Color(1f, 0.65f, 0.05f));

        CreateSign(lab.transform, "BLACKWATER  |  RESTRICTED BIO-EXPERIMENTS",
            centre + new Vector3(0f, 7f, 13.8f), 1.8f, new Color(1f, 0.25f, 0.16f));
        CreateSign(lab.transform, "DANGER - UNAUTHORIZED ENTRY PROHIBITED",
            centre + new Vector3(0f, 2f, 15.5f), 1.1f, new Color(1f, 0.72f, 0.16f));

        CreateTank(lab.transform, "Mutated Algae Containment Tank 01",
            centre + new Vector3(-10f, 3.8f, -5f), new Color(0.85f, 0.12f, 0.24f), 2.8f);
        CreateTank(lab.transform, "Mutated Algae Containment Tank 02",
            centre + new Vector3(0f, 3.8f, -5f), new Color(0.62f, 0.18f, 0.88f), 2.8f);
        CreateTank(lab.transform, "Mutated Algae Containment Tank 03",
            centre + new Vector3(10f, 3.8f, -5f), new Color(0.88f, 0.42f, 0.08f), 2.8f);

        CreateBlock(lab.transform, "Underground Access Hatch",
            centre + new Vector3(0f, 0.15f, -18f), new Vector3(8f, 0.3f, 6f),
            new Color(0.09f, 0.10f, 0.11f));
        CreateBlock(lab.transform, "Blackwater Evidence Terminal",
            centre + new Vector3(0f, 1.25f, -8f), new Vector3(2.2f, 2.5f, 1.0f),
            new Color(0.08f, 0.28f, 0.30f));
        Transform evidenceTerminal = lab.transform.Find("Blackwater Evidence Terminal");
        if (evidenceTerminal != null) evidenceTerminal.gameObject.AddComponent<BlackwaterEvidenceTerminal>();
        CreateSign(lab.transform, "RECOVERY TERMINAL  |  FIELD LOG",
            centre + new Vector3(0f, 4.2f, -8f), 1.0f, new Color(0.25f, 1f, 0.85f));
        CreateAreaLight("Blackwater Red Warning Light",
            centre + new Vector3(0f, 10f, 14f), new Color(1f, 0.08f, 0.04f), 8f, 24f);
    }

    // Adds a small, clearly marked non-lethal security encounter inside the restricted facility.
    // These primitive models are gameplay placeholders, not final human/drone assets.
    private static void BuildBlackwaterSecurityThreats()
    {
        GameObject previous = GameObject.Find("BLACKWATER - Security Threats");
        if (previous != null) Object.DestroyImmediate(previous);

        GameObject root = new GameObject("BLACKWATER - Security Threats");
        Vector3 centre = new Vector3(-145f, 0f, 170f);

        GameObject guard = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        guard.name = "BLACKWATER Security Officer - CAPTURE";
        guard.transform.SetParent(root.transform);
        guard.transform.position = centre + new Vector3(-7f, 3.15f, -1f);
        guard.transform.localScale = new Vector3(0.82f, 1.15f, 0.82f);
        Material guardMaterial = new Material(FindCompatibleShader());
        guardMaterial.name = "BlackwaterSecurityPlaceholder.mat";
        guardMaterial.color = new Color(0.12f, 0.18f, 0.23f);
        guardMaterial = SaveMaterialAsset(guardMaterial, "BlackwaterSecurityPlaceholder.mat");
        guard.GetComponent<Renderer>().sharedMaterial = guardMaterial;

        EnemyHealth humanThreat = guard.AddComponent<EnemyHealth>();
        humanThreat.threatType = EnemyHealth.ThreatType.HumanSecurity;
        humanThreat.requiresCapture = true;
        humanThreat.targetLabel = "BLACKWATER SECURITY";
        humanThreat.health = 55f;
        humanThreat.moveSpeed = 2.8f;
        humanThreat.chaseRange = 12f;
        humanThreat.attackRange = 1.8f;
        humanThreat.obstacleProbeDistance = 2.4f;
        humanThreat.obstacleProbeRadius = 0.38f;
        humanThreat.avoidanceStrength = 0.82f;
        humanThreat.investigateDuration = 4.5f;
        humanThreat.patrolRadius = 3.2f;
        humanThreat.patrolSpeedMultiplier = 0.38f;
        humanThreat.patrolPause = 1.8f;
        humanThreat.attackDamage = 8f;
        humanThreat.attackCooldown = 1.6f;
        humanThreat.captureDistance = 3f;

        GameObject drone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        drone.name = "BLACKWATER Patrol Drone - DISABLE";
        drone.transform.SetParent(root.transform);
        drone.transform.position = centre + new Vector3(7f, 4.2f, -2f);
        drone.transform.localScale = new Vector3(1.25f, 0.42f, 0.85f);
        Material droneMaterial = new Material(FindCompatibleShader());
        droneMaterial.name = "BlackwaterDronePlaceholder.mat";
        droneMaterial.color = new Color(0.20f, 0.27f, 0.29f);
        droneMaterial = SaveMaterialAsset(droneMaterial, "BlackwaterDronePlaceholder.mat");
        drone.GetComponent<Renderer>().sharedMaterial = droneMaterial;

        EnemyHealth droneThreat = drone.AddComponent<EnemyHealth>();
        droneThreat.threatType = EnemyHealth.ThreatType.SecurityDrone;
        droneThreat.requiresCapture = false;
        droneThreat.targetLabel = "BLACKWATER PATROL DRONE";
        droneThreat.health = 35f;
        droneThreat.moveSpeed = 3.2f;
        droneThreat.chaseRange = 10f;
        droneThreat.attackRange = 2.1f;
        droneThreat.obstacleProbeDistance = 2.6f;
        droneThreat.obstacleProbeRadius = 0.42f;
        droneThreat.avoidanceStrength = 0.9f;
        droneThreat.investigateDuration = 3.5f;
        droneThreat.patrolRadius = 4.2f;
        droneThreat.patrolSpeedMultiplier = 0.48f;
        droneThreat.patrolPause = 1.1f;
        droneThreat.attackDamage = 5f;
        droneThreat.attackCooldown = 2f;
        droneThreat.captureDistance = 3f;

        // Final story encounter: an evidence-led, non-lethal director resolution.
        // This capsule is a temporary blockout proxy, not a final human character model.
        GameObject director = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        director.name = "Dr. Viktor Kade - BLACKWATER Director";
        director.transform.SetParent(root.transform);
        director.transform.position = centre + new Vector3(0f, 3.1f, 1f);
        director.transform.localScale = new Vector3(0.9f, 1.18f, 0.9f);
        Material directorMaterial = new Material(FindCompatibleShader());
        directorMaterial.name = "BlackwaterDirectorPlaceholder.mat";
        directorMaterial.color = new Color(0.22f, 0.16f, 0.20f);
        directorMaterial = SaveMaterialAsset(directorMaterial, "BlackwaterDirectorPlaceholder.mat");
        director.GetComponent<Renderer>().sharedMaterial = directorMaterial;
        BlackwaterDirectorEncounter directorEncounter = director.AddComponent<BlackwaterDirectorEncounter>();
        directorEncounter.directorName = "DR. VIKTOR KADE";
        directorEncounter.interactionDistance = 4f;

        CreateSign(root.transform, "SECURITY NOTICE  |  DISRUPT, THEN CAPTURE / DISABLE",
            centre + new Vector3(0f, 5.8f, 7f), 0.72f, new Color(0.35f, 1f, 0.86f));
    }

    // Creates lightweight interaction proxies for the four missing researchers.
    // These are deliberate blockout placeholders, not final character models.
    private static void BuildResearcherRescueBay()
    {
        GameObject existing = GameObject.Find("BLACKWATER - Lower Access Researcher Holding Bay");
        if (existing != null) Object.DestroyImmediate(existing);

        GameObject bay = new GameObject("BLACKWATER - Lower Access Researcher Holding Bay");
        Vector3 centre = new Vector3(-145f, 0f, 170f);
        CreateBlock(bay.transform, "Researcher Holding Bay Floor",
            centre + new Vector3(0f, 1.08f, 4.8f),
            new Vector3(30f, 0.16f, 11f), new Color(0.10f, 0.14f, 0.15f));
        CreateBlock(bay.transform, "Holding Bay Observation Partition",
            centre + new Vector3(0f, 2.8f, -1.2f),
            new Vector3(28f, 3.4f, 0.18f), new Color(0.12f, 0.22f, 0.22f));
        CreateSign(bay.transform, "LOWER ACCESS  |  PERSONNEL HOLDING BAY",
            centre + new Vector3(0f, 4.2f, 9.8f), 1.2f, new Color(0.35f, 1f, 0.82f));

        string[] names = { "Dr. Liyana", "Dr. Hafiz", "Dr. Mei Lin", "Dr. Arman" };
        string[] researcherIds = { "bw_researcher_01", "bw_researcher_02", "bw_researcher_03", "bw_researcher_04" };
        string[] roles = { "Phycologist", "Environmental Scientist", "Biotechnologist", "Veteran Ecologist" };
        string[] messages = {
            "I can verify the culture records. The original identification needs review.",
            "The field monitoring data must be checked against the river conditions.",
            "I secured the culture notes. Do not assume the samples are safe.",
            "We need to document the ecological impact before anyone moves the cultures."
        };
        string[][] conversations = {
            new string[] {
                "I am Dr. Liyana. I study microalgae — tiny organisms that live in water.",
                "A culture is a group of these organisms grown for study. Some BLACKWATER labels do not match what the microscope slides show.",
                "I kept the original slides and tracking notes. Those notes show where each sample came from and who handled it."
            },
            new string[] {
                "I am Dr. Hafiz. I monitored water conditions around this facility.",
                "The reports do not match the river readings. Rain can change water conditions, but we need more evidence before explaining the difference.",
                "My logs compare upstream water, before the facility, with the estuary, where the river meets the sea. Compare both locations."
            },
            new string[] {
                "I am Dr. Mei Lin. I reviewed how the laboratory grew and handled microalgae.",
                "A useful microalga is not automatically safe. The result can depend on the species, strain and growing conditions.",
                "I kept the handling notes and contamination checks. Keep these samples separate until trained staff assess them."
            },
            new string[] {
                "I am Dr. Arman. I study how plants, animals and habitats respond to environmental change.",
                "One water sample cannot show the condition of an entire river. We need observations from the river, its banks and the estuary.",
                "Record the affected habitats and wildlife carefully. Any restoration plan must be based on several lines of evidence."
            }
        };
        string[] prefabNames = { "DrLiyana", "DrHafiz", "DrMeiLin", "DrArman" };
        Color[] proxyColors = {
            new Color(0.72f, 0.78f, 0.70f), new Color(0.62f, 0.72f, 0.78f),
            new Color(0.78f, 0.70f, 0.62f), new Color(0.66f, 0.72f, 0.66f)
        };
        for (int i = 0; i < names.Length; i++)
        {
            float x = (i - 1.5f) * 6.2f;
            string prefabPath = "Assets/Characters/Researchers/" + prefabNames[i] + ".prefab";
            GameObject researcherPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            GameObject npc;
            if (researcherPrefab != null)
            {
                npc = (GameObject)PrefabUtility.InstantiatePrefab(researcherPrefab);
                npc.name = names[i] + " - Character Model";
                npc.transform.SetParent(bay.transform);
                npc.transform.position = centre + new Vector3(x, 1.1f, 5.0f);
                npc.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            }
            else
            {
                // Temporary scene proxy only. Replace with the named realistic character prefab
                // when its licensed/created human mesh, face textures, clothing and rig are ready.
                npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                npc.name = names[i] + " - TEMPORARY MODEL PLACEHOLDER";
                npc.transform.SetParent(bay.transform);
                npc.transform.position = centre + new Vector3(x, 2.25f, 5.0f);
                npc.transform.localScale = new Vector3(0.78f, 1.15f, 0.78f);
                Material proxyMaterial = new Material(FindCompatibleShader());
                proxyMaterial.name = names[i].Replace(" ", "") + "RescuePlaceholderMaterial";
                proxyMaterial.color = proxyColors[i];
                proxyMaterial = SaveMaterialAsset(proxyMaterial, names[i].Replace(" ", "") + "RescuePlaceholder.mat");
                npc.GetComponent<Renderer>().sharedMaterial = proxyMaterial;
            }

            if (npc.GetComponentInChildren<Collider>() == null)
            {
                CapsuleCollider interactionCollider = npc.AddComponent<CapsuleCollider>();
                interactionCollider.height = 2f;
                interactionCollider.radius = 0.55f;
                interactionCollider.center = new Vector3(0f, 1f, 0f);
            }

            BlackwaterRescueScientist rescue = npc.GetComponent<BlackwaterRescueScientist>();
            if (rescue == null) rescue = npc.AddComponent<BlackwaterRescueScientist>();
            rescue.researcherName = names[i];
            rescue.researcherRecordId = researcherIds[i];
            rescue.researcherRole = roles[i];
            rescue.rescueMessage = messages[i];
            rescue.dialogueLines = conversations[i];
            rescue.requiresEvidenceTransmission = true;
            rescue.interactionDistance = 3.5f;

            // Add the optional presentation layer to every researcher root. For a
            // real humanoid prefab, bind its Animator and calibrated humanoid head
            // bone automatically; temporary capsule placeholders remain harmless.
            BlackwaterResearcherPresentation presentation =
                npc.GetComponent<BlackwaterResearcherPresentation>();
            if (presentation == null)
                presentation = npc.AddComponent<BlackwaterResearcherPresentation>();
            presentation.rescueInteraction = rescue;
            presentation.characterAnimator = npc.GetComponentInChildren<Animator>();
            if (presentation.characterAnimator != null &&
                presentation.characterAnimator.isHuman)
            {
                presentation.headBone = presentation.characterAnimator.GetBoneTransform(
                    HumanBodyBones.Head);
            }
        }

        CreateAreaLight("BLACKWATER Holding Bay Cyan Work Light",
            centre + new Vector3(0f, 5.5f, 4.5f), new Color(0.12f, 0.85f, 0.78f), 3.2f, 16f);
    }

    [MenuItem("Microalgae Hunter/Gameplay/Upgrade Blackwater Mission")]
    public static void UpgradeBlackwaterMissionInOpenScene()
    {
        GameObject existing = GameObject.Find("RESTRICTED - Blackwater Bio Experiment Facility");
        if (existing == null)
        {
            EditorUtility.DisplayDialog("Blackwater Mission",
                "No Blackwater facility was found. Open SarawakFieldScene first, or build the Sarawak Field Scene.",
                "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("Upgrade Blackwater Mission",
            "This replaces only the existing Blackwater facility with an enterable version, an unlockable security door and a field-log terminal. The rest of SarawakFieldScene is preserved.",
            "Upgrade Facility", "Cancel"))
            return;

        Object.DestroyImmediate(existing);
        BuildForbiddenLaboratory();
        BuildBlackwaterSecurityThreats();
        BuildResearcherRescueBay();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Blackwater Mission Ready",
            "The facility has been upgraded. Complete the GREEN LAB research objectives, then press E at the security door.",
            "OK");
    }

    private static void CreateTank(Transform parent, string objectName, Vector3 position,
        Color glowColor, float height)
    {
        GameObject tank = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tank.name = objectName;
        tank.transform.SetParent(parent);
        tank.transform.position = position;
        tank.transform.localScale = new Vector3(1.8f, height * 0.5f, 1.8f);

        Material tankMaterial = new Material(FindCompatibleShader());
        tankMaterial.name = objectName.Replace(" ", "") + "Material";
        tankMaterial.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0.72f);
        tankMaterial.EnableKeyword("_EMISSION");
        tankMaterial.SetColor("_EmissionColor", glowColor * 0.55f);
        tankMaterial.SetFloat("_Mode", 3f);
        tankMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        tankMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        tankMaterial.SetInt("_ZWrite", 0);
        tankMaterial.renderQueue = 3000;
        tankMaterial = SaveMaterialAsset(tankMaterial, objectName.Replace(" ", "") + ".mat");
        tank.GetComponent<Renderer>().sharedMaterial = tankMaterial;
    }

    private static void CreateSign(Transform parent, string message, Vector3 position,
        float fontSize, Color color)
    {
        GameObject sign = new GameObject(message);
        sign.transform.SetParent(parent);
        sign.transform.position = position;
        TextMesh text = sign.AddComponent<TextMesh>();
        text.text = message;
        text.fontSize = 48;
        text.characterSize = fontSize * 0.1f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = color;
    }

    private static void CreateAreaLight(string objectName, Vector3 position,
        Color color, float intensity, float range)
    {
        GameObject previousLight = GameObject.Find(objectName);
        if (previousLight != null) Object.DestroyImmediate(previousLight);
        GameObject lightObject = new GameObject(objectName);
        lightObject.transform.position = position;
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
    }

    private static float DistanceToRiver(Vector2 point)
    {
        Vector3[] path = GetRiverPath();
        float best = float.MaxValue;
        for (int i = 0; i < path.Length - 1; i++)
        {
            Vector2 a = new Vector2(path[i].x, path[i].z);
            Vector2 b = new Vector2(path[i + 1].x, path[i + 1].z);
            Vector2 ab = b - a;
            float denominator = Vector2.Dot(ab, ab);
            float t = denominator > 0f ? Mathf.Clamp01(Vector2.Dot(point - a, ab) / denominator) : 0f;
            best = Mathf.Min(best, Vector2.Distance(point, a + ab * t));
        }
        return best;
    }

    /// <summary>
    /// Dresses the river edge with the project's authored rock meshes rather than
    /// relying only on primitive spheres. Placement follows the same curved river
    /// spline used by the water mesh and keeps the rocks on the terrain bank.
    /// </summary>
    private static void BuildRiverbankRockPrefabs()
    {
        GameObject previous = GameObject.Find("Sarawak Riverbank Rock Prefabs");
        if (previous != null) Object.DestroyImmediate(previous);

        string[] prefabPaths =
        {
            "Assets/Scenes/Oasis/Art/Environment/Prefabs/BigRock_01_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Environment/Prefabs/Rock_01_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Environment/Prefabs/Rock_02_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Environment/Prefabs/Rock_03_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Environment/Prefabs/Rock_04_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Environment/Prefabs/Rock_05_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Environment/Prefabs/Rock_06_Prefab.prefab"
        };

        GameObject[] prefabs = new GameObject[prefabPaths.Length];
        int available = 0;
        for (int i = 0; i < prefabPaths.Length; i++)
        {
            prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPaths[i]);
            if (prefabs[i] != null) available++;
        }

        if (available == 0)
        {
            Debug.LogWarning("Sarawak riverbank dressing skipped: no authored rock prefabs were found.");
            return;
        }

        GameObject root = new GameObject("Sarawak Riverbank Rock Prefabs");
        Vector3[] control = GetRiverPath();
        if (control == null || control.Length < 2)
        {
            Object.DestroyImmediate(root);
            Debug.LogWarning("Sarawak riverbank dressing skipped: river spline is unavailable.");
            return;
        }

        Random.State previousRandomState = Random.state;
        Random.InitState(2608);
        int placed = 0;
        const int stepsPerCurve = 12;
        for (int segment = 0; segment < control.Length - 1; segment++)
        {
            Vector3 p0 = control[Mathf.Max(0, segment - 1)];
            Vector3 p1 = control[segment];
            Vector3 p2 = control[segment + 1];
            Vector3 p3 = control[Mathf.Min(control.Length - 1, segment + 2)];

            for (int step = 0; step < stepsPerCurve; step += 2)
            {
                float t = (step + Random.Range(0.15f, 0.85f)) / stepsPerCurve;
                Vector3 centre = CatmullRom(p0, p1, p2, p3, t);
                Vector3 tangent = CatmullRom(p0, p1, p2, p3, Mathf.Min(1f, t + 0.03f)) -
                    CatmullRom(p0, p1, p2, p3, Mathf.Max(0f, t - 0.03f));
                tangent.y = 0f;
                if (tangent.sqrMagnitude < 0.001f) continue;
                tangent.Normalize();
                Vector3 side = new Vector3(-tangent.z, 0f, tangent.x);
                float halfWidth = GetRiverHalfWidth(
                    (segment + t) / (control.Length - 1f));

                for (int bank = -1; bank <= 1; bank += 2)
                {
                    if (Random.value < 0.18f) continue;
                    Vector3 position = centre + side * bank *
                        (halfWidth + Random.Range(1.8f, 6.5f));
                    position.x += Random.Range(-1.5f, 1.5f);
                    position.z += Random.Range(-1.5f, 1.5f);
                    position.y = SampleTerrainHeight(position.x, position.z);

                    int prefabIndex = Random.Range(0, prefabs.Length);
                    if (prefabs[prefabIndex] == null)
                    {
                        for (int search = 0; search < prefabs.Length; search++)
                        {
                            prefabIndex = (prefabIndex + 1) % prefabs.Length;
                            if (prefabs[prefabIndex] != null) break;
                        }
                    }
                    if (prefabs[prefabIndex] == null) continue;

                    GameObject rock = (GameObject)PrefabUtility.InstantiatePrefab(
                        prefabs[prefabIndex], root.scene);
                    if (rock == null) continue;
                    rock.transform.SetParent(root.transform);
                    rock.transform.position = position;
                    rock.transform.rotation = Quaternion.Euler(
                        Random.Range(-8f, 8f), Random.Range(0f, 360f), Random.Range(-8f, 8f));
                    float scale = prefabIndex == 0
                        ? Random.Range(0.75f, 1.55f)
                        : Random.Range(0.65f, 1.35f);
                    rock.transform.localScale *= scale;
                    placed++;
                }
            }
        }

        Random.state = previousRandomState;
        root.name = "Sarawak Riverbank Rock Prefabs (" + placed + ")";
        Debug.Log("Sarawak riverbank dressing: placed " + placed +
            " authored rock prefabs along the curved waterway.");
    }

    private static void ScatterVegetation()
    {
        // Make vegetation generation safe to repeat from any builder entry point.
        // Remove only this generator's own root objects in the active scene.
        GameObject[] previousRoots = SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject previousRoot in previousRoots)
        {
            if (previousRoot != null &&
                previousRoot.name.StartsWith("Borneo Tropical Vegetation"))
                Object.DestroyImmediate(previousRoot);
        }

        string[] prefabPaths = {
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/SagoPalm_01_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/SagoPalm_02_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/SagoPalm_03_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/DatePalm_01_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/DatePalm_02_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/SagoPalm_04_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Groups/BushGroup_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Groups/GrassGroup_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Groups/LongGrassGroup_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Groups/PalmBushGrou_Prefab.prefab",
            // Existing tropical bamboo assets add a distinct vertical understory
            // and clustered foliage silhouette beyond the palm-heavy baseline.
            "Assets/Scenes/Garden/Art/Vegetation/Prefabs/Bamboo_Group.prefab",
            "Assets/Scenes/Garden/Art/Vegetation/Prefabs/Bamboo_Seedling.prefab"
        };

        GameObject[] prefabs = new GameObject[prefabPaths.Length];
        for (int i = 0; i < prefabPaths.Length; i++)
            prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPaths[i]);

        GameObject root = new GameObject("Borneo Tropical Vegetation");
        Random.State previousRandomState = Random.state;
        Random.InitState(2406);
        int placed = 0;
        // Leave small approach clearings around each field specimen so foliage
        // does not hide the collectible marker or obstruct the sampling interaction.
        Vector2[] sampleClearings =
        {
            new Vector2(-58f, -128f), new Vector2(-132f, -168f),
            new Vector2(28f, -72f), new Vector2(104f, -28f),
            new Vector2(194f, 48f), new Vector2(-204f, 112f)
        };
        // A denser canopy is essential to make the field read as a tropical
        // rainforest rather than an open test terrain. Prefab placement stays
        // deterministic and continues to respect sample, lab and river clearings.
        for (int i = 0; i < 3000; i++)
        {
            float x = Random.Range(-450f, 450f);
            float z = Random.Range(-450f, 450f);
            Vector2 candidate = new Vector2(x, z);
            // Keep generated foliage on the raised island interior, away from the tidal shelf.
            if (candidate.magnitude > 420f) continue;
            // Keep the research camp, river channel and sample approaches open.
            if (Mathf.Abs(x) < 30f && z > -5f && z < 75f) continue;
            float riverDistance = DistanceToRiver(candidate);
            if (riverDistance < 20f) continue;
            if (Vector2.Distance(candidate, new Vector2(92f, -105f)) < 34f) continue;
            if (Vector2.Distance(candidate, new Vector2(-145f, 170f)) < 38f) continue;
            bool blocksSampleApproach = false;
            for (int sampleIndex = 0; sampleIndex < sampleClearings.Length; sampleIndex++)
            {
                if (Vector2.Distance(candidate, sampleClearings[sampleIndex]) < 11f)
                {
                    blocksSampleApproach = true;
                    break;
                }
            }
            if (blocksSampleApproach) continue;

            // River margins favour low understory and grasses; taller palms are
            // weighted toward the forest interior to keep the waterway readable.
            int index;
            if (riverDistance < 65f)
            {
                // Keep the water edge readable: low plants dominate, with occasional
                // palms and compact bamboo clusters set farther back from the bank.
                float roll = Random.value;
                index = roll < 0.08f ? Random.Range(0, 6) :
                    roll < 0.16f ? 10 : Random.Range(6, 10);
            }
            else
            {
                // Mix palms, bamboo groves and existing shrubs for a less repetitive
                // tropical understory. Bamboo seedlings fill smaller gaps naturally.
                float roll = Random.value;
                index = roll < 0.22f ? Random.Range(0, 6) :
                    roll < 0.34f ? 10 :
                    roll < 0.40f ? 11 : Random.Range(6, 10);
            }
            if (prefabs[index] == null) continue;

            Vector3 position = new Vector3(x, 0f, z);
            position.y = SampleTerrainHeight(x, z);
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[index], sceneFor(root));
            if (instance == null) continue;
            instance.transform.SetParent(root.transform);
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float scale = index <= 5 ? Random.Range(1.05f, 1.85f) :
                index == 10 ? Random.Range(0.85f, 1.25f) :
                index == 11 ? Random.Range(0.8f, 1.25f) : Random.Range(1.0f, 1.65f);
            instance.transform.localScale *= scale;
            placed++;
        }
        Random.state = previousRandomState;
        root.name = "Borneo Tropical Vegetation (" + placed + " prefabs)";
    }

    private static Scene sceneFor(GameObject obj)
    {
        return obj.scene;
    }

    private static float SampleTerrainHeight(float x, float z)
    {
        Terrain terrain = Object.FindAnyObjectByType<Terrain>();
        if (terrain == null) return 0f;
        Vector3 sample = new Vector3(x, 0f, z);
        return terrain.SampleHeight(sample);
    }

    private static Shader FindCompatibleShader()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        return shader;
    }

    private static Material SaveMaterialAsset(Material material, string fileName)
    {
        if (material == null) return null;

        string path = SceneFolder + "/" + fileName;
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
        {
            // Preserve the asset GUID so scenes and prefabs already using this
            // material do not lose their reference during an environment rebuild.
            EditorUtility.CopySerialized(material, existing);
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(material);
            return existing;
        }

        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    [MenuItem("Microalgae Hunter/Environment/Add Day-Night Cycle to Current Scene")]
    public static void AddDayNightCycleToCurrentScene()
    {
        Light sun = Object.FindObjectsByType<Light>(FindObjectsSortMode.None)
            .FirstOrDefault(light => light.type == LightType.Directional);
        if (sun == null)
        {
            GameObject sunObject = new GameObject("Sarawak Tropical Sun");
            sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.color = new Color(1f, 0.91f, 0.76f);
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

        SarawakEnvironmentDirector director = sun.GetComponent<SarawakEnvironmentDirector>();
        if (director == null) director = Undo.AddComponent<SarawakEnvironmentDirector>(sun.gameObject);
        director.startingHour = 8.5f;
        director.fullDayDurationSeconds = 1200f;
        director.timeFlows = true;
        director.startWithMist = false;

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Sarawak Environment Added",
            "A 20-minute day/night cycle and T-key clear/mist ambience toggle have been added to the active scene.",
            "OK");
    }

    [MenuItem("Microalgae Hunter/Environment/Add Tidal Mangrove Reserve to Current Scene")]
    public static void AddTidalMangroveReserveToCurrentScene()
    {
        if (Object.FindAnyObjectByType<Terrain>() == null)
        {
            EditorUtility.DisplayDialog("Tidal Mangrove Reserve",
                "Open SarawakFieldScene first. No Terrain was found.", "OK");
            return;
        }

        BuildTidalMangroveReserve();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Tidal Mangrove Reserve Added",
            "The mangrove boardwalk, estuary observation point, collared kingfisher and mudskipper have been added. Wildlife is observation-only.",
            "OK");
    }

    private static void BuildTidalMangroveReserve()
    {
        GameObject oldRoot = GameObject.Find("Tidal Mangrove Reserve - Mission 03");
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);

        GameObject root = new GameObject("Tidal Mangrove Reserve - Mission 03");
        Vector3 centre = new Vector3(205f, SampleTerrainHeight(205f, -220f), -220f);

        CreateBlock(root.transform, "Mangrove Boardwalk Foundation",
            centre + new Vector3(0f, 0.18f, 0f), new Vector3(22f, 0.35f, 5f),
            new Color(0.34f, 0.24f, 0.15f));
        CreateBlock(root.transform, "Mangrove Boardwalk North",
            centre + new Vector3(-8f, 0.28f, 4.2f), new Vector3(5f, 0.3f, 12f),
            new Color(0.39f, 0.29f, 0.18f));
        CreateBlock(root.transform, "Estuary Observation Deck",
            centre + new Vector3(10f, 0.42f, 6f), new Vector3(9f, 0.45f, 8f),
            new Color(0.42f, 0.31f, 0.20f));
        CreateSign(root.transform, "TIDAL MANGROVE RESERVE  |  MISSION 03",
            centre + new Vector3(0f, 3.1f, -4.5f), 0.42f, new Color(0.72f, 1f, 0.82f));
        CreateSign(root.transform, "OBSERVE ONLY  •  KEEP TO THE BOARDWALK",
            centre + new Vector3(10f, 2.8f, 10f), 0.28f, Color.white);

        Material bark = CreateWildlifeMaterial("Mangrove Reserve Bark", new Color(0.24f, 0.16f, 0.10f));
        Material leaves = CreateWildlifeMaterial("Mangrove Reserve Leaves", new Color(0.16f, 0.34f, 0.20f));
        for (int i = 0; i < 7; i++)
        {
            float x = -15f + i * 5f;
            float z = (i % 2 == 0) ? -10f : 12f;
            Vector3 treePosition = centre + new Vector3(x, 0f, z);
            GameObject tree = new GameObject("Mangrove Tree " + (i + 1));
            tree.transform.SetParent(root.transform, false);
            tree.transform.position = treePosition;
            WildlifePart(tree.transform, "Trunk", PrimitiveType.Cylinder,
                new Vector3(0f, 2.1f, 0f), new Vector3(0.42f, 2.1f, 0.42f), bark);
            WildlifePart(tree.transform, "Canopy", PrimitiveType.Sphere,
                new Vector3(0f, 4.3f, 0f), new Vector3(3.2f, 1.5f, 2.8f), leaves);
            for (int rootIndex = -1; rootIndex <= 1; rootIndex++)
            {
                GameObject propRoot = WildlifePart(tree.transform, "Prop Root",
                    PrimitiveType.Cylinder, new Vector3(rootIndex * 0.8f, 0.65f, 0.45f),
                    new Vector3(0.10f, 0.85f, 0.10f), bark);
                propRoot.transform.localRotation = Quaternion.Euler(0f, 0f, rootIndex * 28f);
            }
        }

        Material birdDark = CreateWildlifeMaterial("Collared Kingfisher Blue", new Color(0.08f, 0.30f, 0.42f));
        Material birdCream = CreateWildlifeMaterial("Collared Kingfisher Cream", new Color(0.82f, 0.76f, 0.58f));
        Material birdBill = CreateWildlifeMaterial("Collared Kingfisher Bill", new Color(0.78f, 0.34f, 0.10f));
        Material mud = CreateWildlifeMaterial("Mudskipper Olive", new Color(0.34f, 0.38f, 0.22f));
        Material mudflat = CreateWildlifeMaterial("Tidal Estuary Mudflat", new Color(0.28f, 0.25f, 0.17f));
        Material tidalWater = CreateWildlifeMaterial("Tidal Pool Water", new Color(0.18f, 0.39f, 0.40f));
        Material eye = CreateWildlifeMaterial("Tidal Wildlife Eyes", new Color(0.02f, 0.02f, 0.015f));
        WildlifePart(root.transform, "Intertidal Mudflat", PrimitiveType.Cube,
            centre + new Vector3(-11f, 0.015f, 8f), new Vector3(14f, 0.12f, 10f), mudflat);
        WildlifePart(root.transform, "Shallow Tidal Pool", PrimitiveType.Cube,
            centre + new Vector3(13f, -0.16f, -8f), new Vector3(15f, 0.10f, 8f), tidalWater);

        Vector3 birdPosition = centre + new Vector3(3f, 0f, 15f);
        birdPosition.y = SampleTerrainHeight(birdPosition.x, birdPosition.z);
        GameObject bird = CreateWildlifeRoot(root.transform, "Collared Kingfisher - Mangrove Perch",
            birdPosition, 5f, 0.65f);
        SarawakWildlifeAgent birdGuide = bird.GetComponent<SarawakWildlifeAgent>();
        birdGuide.commonName = "Collared Kingfisher";
        birdGuide.scientificName = "Todiramphus chloris";
        birdGuide.observationNote = "A coastal and mangrove-edge kingfisher. Observe quietly; do not approach nests or disturb feeding birds.";
        WildlifePart(bird.transform, "Body", PrimitiveType.Sphere, new Vector3(0f, 0.82f, 0f),
            new Vector3(0.38f, 0.42f, 0.68f), birdDark);
        WildlifePart(bird.transform, "Breast", PrimitiveType.Sphere, new Vector3(0f, 0.77f, 0.30f),
            new Vector3(0.30f, 0.32f, 0.35f), birdCream);
        WildlifePart(bird.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.30f, 0.32f),
            new Vector3(0.31f, 0.30f, 0.32f), birdDark);
        WildlifePart(bird.transform, "Bill", PrimitiveType.Cube, new Vector3(0f, 1.25f, 0.67f),
            new Vector3(0.12f, 0.13f, 0.38f), birdBill);
        for (int side = -1; side <= 1; side += 2)
            WildlifePart(bird.transform, "Eye", PrimitiveType.Sphere,
                new Vector3(side * 0.13f, 1.34f, 0.58f), new Vector3(0.045f, 0.045f, 0.045f), eye);

        Vector3 mudPosition = centre + new Vector3(-11f, 0f, 8f);
        mudPosition.y = SampleTerrainHeight(mudPosition.x, mudPosition.z);
        GameObject mudskipper = CreateWildlifeRoot(root.transform, "Mudskipper - Estuary Mudflat",
            mudPosition, 3.5f, 0.35f);
        SarawakWildlifeAgent mudGuide = mudskipper.GetComponent<SarawakWildlifeAgent>();
        CapsuleCollider mudCollider = mudskipper.GetComponent<CapsuleCollider>();
        mudCollider.center = new Vector3(0f, 0.30f, 0f);
        mudCollider.radius = 0.48f;
        mudCollider.height = 0.65f;
        mudGuide.observationDistance = 8f;
        mudGuide.commonName = "Mudskipper";
        mudGuide.scientificName = "Periophthalmus argentilineatus";
        mudGuide.observationNote = "An amphibious goby associated with intertidal mudflats. Watch from the boardwalk and never handle wildlife.";
        WildlifePart(mudskipper.transform, "Body", PrimitiveType.Sphere, new Vector3(0f, 0.25f, 0f),
            new Vector3(0.42f, 0.22f, 0.78f), mud);
        WildlifePart(mudskipper.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 0.32f, 0.40f),
            new Vector3(0.34f, 0.25f, 0.36f), mud);
        WildlifePart(mudskipper.transform, "Tail", PrimitiveType.Capsule, new Vector3(0f, 0.23f, -0.52f),
            new Vector3(0.08f, 0.28f, 0.08f), mud).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        for (int side = -1; side <= 1; side += 2)
            WildlifePart(mudskipper.transform, "Raised Eye", PrimitiveType.Sphere,
                new Vector3(side * 0.13f, 0.52f, 0.47f), new Vector3(0.08f, 0.08f, 0.08f), eye);

        // Optional third observation: a common estuary wader, not required for report filing.
        Material egretWhite = CreateWildlifeMaterial("Little Egret White", new Color(0.88f, 0.89f, 0.84f));
        Material egretBlack = CreateWildlifeMaterial("Little Egret Black", new Color(0.035f, 0.04f, 0.035f));
        Material egretBill = CreateWildlifeMaterial("Little Egret Bill", new Color(0.16f, 0.22f, 0.13f));
        Vector3 egretPosition = centre + new Vector3(17f, 0f, -10f);
        egretPosition.y = SampleTerrainHeight(egretPosition.x, egretPosition.z);
        GameObject egret = CreateWildlifeRoot(root.transform, "Little Egret - Tidal Pool",
            egretPosition, 4f, 0.55f);
        SarawakWildlifeAgent egretGuide = egret.GetComponent<SarawakWildlifeAgent>();
        egretGuide.commonName = "Little Egret";
        egretGuide.scientificName = "Egretta garzetta";
        egretGuide.observationNote = "A wetland and coastal wader. Watch feeding behaviour from the boardwalk and keep clear of resting birds.";
        WildlifePart(egret.transform, "Body", PrimitiveType.Sphere, new Vector3(0f, 0.88f, 0f),
            new Vector3(0.34f, 0.40f, 0.62f), egretWhite);
        WildlifePart(egret.transform, "Neck", PrimitiveType.Capsule, new Vector3(0f, 1.34f, 0.38f),
            new Vector3(0.12f, 0.43f, 0.12f), egretWhite);
        WildlifePart(egret.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.70f, 0.43f),
            new Vector3(0.19f, 0.18f, 0.20f), egretWhite);
        WildlifePart(egret.transform, "Bill", PrimitiveType.Cube, new Vector3(0f, 1.67f, 0.68f),
            new Vector3(0.07f, 0.07f, 0.34f), egretBlack);
        for (int side = -1; side <= 1; side += 2)
        {
            WildlifePart(egret.transform, "Leg", PrimitiveType.Cylinder,
                new Vector3(side * 0.12f, 0.34f, 0.08f), new Vector3(0.035f, 0.42f, 0.035f), egretBlack);
            WildlifePart(egret.transform, "Wing", PrimitiveType.Sphere,
                new Vector3(side * 0.24f, 0.92f, -0.04f), new Vector3(0.13f, 0.24f, 0.48f), egretWhite);
        }
    }

    [MenuItem("Microalgae Hunter/Environment/Add Sarawak Wildlife to Current Scene")]
    public static void AddSarawakWildlifeToCurrentScene()
    {
        if (Object.FindAnyObjectByType<Terrain>() == null)
        {
            EditorUtility.DisplayDialog("Sarawak Wildlife", "Open SarawakFieldScene first. No Terrain was found.", "OK");
            return;
        }
        BuildSarawakWildlife();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Sarawak Wildlife Added",
            "Observation-only proboscis monkeys, hornbills and monitor lizards have been placed in forest clearings. They roam locally and do not attack or chase the player.",
            "OK");
    }

    private static void BuildSarawakWildlife()
    {
        GameObject oldRoot = GameObject.Find("Sarawak Wildlife - Observation Only");
        if (oldRoot != null) Object.DestroyImmediate(oldRoot);

        Material fur = CreateWildlifeMaterial("Wildlife Warm Brown", new Color(0.32f, 0.16f, 0.09f));
        Material dark = CreateWildlifeMaterial("Wildlife Dark Fur", new Color(0.12f, 0.085f, 0.065f));
        Material cream = CreateWildlifeMaterial("Wildlife Cream", new Color(0.78f, 0.68f, 0.49f));
        Material scale = CreateWildlifeMaterial("Wildlife Monitor Scales", new Color(0.22f, 0.27f, 0.19f));
        Material eye = CreateWildlifeMaterial("Wildlife Eyes", new Color(0.025f, 0.02f, 0.015f));

        GameObject root = new GameObject("Sarawak Wildlife - Observation Only");
        Vector3[] positions =
        {
            new Vector3(-225f, 0f, -42f),
            new Vector3(220f, 0f, 128f),
            new Vector3(-188f, 0f, 212f),
            new Vector3(175f, 0f, -205f),
            new Vector3(-95f, 0f, 235f),
            new Vector3(245f, 0f, -95f)
        };
        for (int i = 0; i < positions.Length; i++)
            positions[i].y = SampleTerrainHeight(positions[i].x, positions[i].z);

        CreateProboscisMonkey(root.transform, "Proboscis Monkey - Forest Group A", positions[0], fur, dark, cream, eye);
        CreateProboscisMonkey(root.transform, "Proboscis Monkey - Forest Group B", positions[1], fur, dark, cream, eye);
        // Do not spawn the old primitive-built hornbill: its sphere/cube assembly
        // reads as a toy placeholder at player scale. Keep the habitat slots reserved
        // until a proper authored bird mesh and animation are added.
        Debug.LogWarning("Microalgae Hunter: hornbill placeholders were intentionally withheld; an authored wildlife model is required.");
        CreateMonitorLizard(root.transform, "Water Monitor - Forest Edge A", positions[4], scale, dark, eye);
        CreateMonitorLizard(root.transform, "Water Monitor - Forest Edge B", positions[5], scale, dark, eye);
    }

    private static Material CreateWildlifeMaterial(string name, Color color)
    {
        Material material = new Material(FindCompatibleShader());
        material.name = name;
        material.color = color;
        material = SaveMaterialAsset(material, name.Replace(" ", "") + ".mat");
        return material;
    }

    private static GameObject WildlifePart(Transform parent, string name, PrimitiveType shape,
        Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return part;
    }

    private static GameObject CreateWildlifeRoot(Transform parent, string name, Vector3 position,
        float radius, float speed)
    {
        GameObject animal = new GameObject(name);
        animal.transform.SetParent(parent);
        animal.transform.position = position;
        CapsuleCollider observationCollider = animal.AddComponent<CapsuleCollider>();
        observationCollider.center = new Vector3(0f, 0.85f, 0f);
        observationCollider.radius = 0.62f;
        observationCollider.height = 1.7f;
        SarawakWildlifeAgent agent = animal.AddComponent<SarawakWildlifeAgent>();
        // Use an explicit, deterministic record key so renaming a visible animal later
        // does not silently create a second lifetime identity in the Field Journal.
        agent.persistentObservationId = "wildlife." +
            name.Trim().ToLowerInvariant().Replace(" ", "_");
        agent.roamRadius = radius;
        agent.moveSpeed = speed;
        agent.turnSpeed = 2.2f;
        agent.pauseMin = 2f;
        agent.pauseMax = 7f;
        return animal;
    }

    private static void CreateProboscisMonkey(Transform parent, string name, Vector3 position,
        Material fur, Material dark, Material cream, Material eye)
    {
        GameObject animal = CreateWildlifeRoot(parent, name, position, 9f, 1.15f);
        SarawakWildlifeAgent fieldGuide = animal.GetComponent<SarawakWildlifeAgent>();
        fieldGuide.commonName = "Proboscis Monkey";
        fieldGuide.scientificName = "Nasalis larvatus";
        fieldGuide.observationNote = "Endemic Bornean primate associated with mangroves and riverine forests.";
        WildlifePart(animal.transform, "Body", PrimitiveType.Capsule, new Vector3(0f, 0.88f, 0f),
            new Vector3(0.48f, 0.58f, 0.42f), fur);
        WildlifePart(animal.transform, "Chest", PrimitiveType.Sphere, new Vector3(0f, 0.78f, 0.27f),
            new Vector3(0.39f, 0.43f, 0.23f), cream);
        WildlifePart(animal.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.57f, 0.12f),
            new Vector3(0.37f, 0.39f, 0.34f), fur);
        WildlifePart(animal.transform, "Nose", PrimitiveType.Sphere, new Vector3(0f, 1.48f, 0.42f),
            new Vector3(0.18f, 0.25f, 0.17f), cream);
        for (int side = -1; side <= 1; side += 2)
        {
            WildlifePart(animal.transform, "Eye", PrimitiveType.Sphere, new Vector3(side * 0.14f, 1.66f, 0.39f),
                new Vector3(0.07f, 0.07f, 0.05f), eye);
            WildlifePart(animal.transform, "Arm", PrimitiveType.Capsule, new Vector3(side * 0.39f, 0.91f, 0.12f),
                new Vector3(0.14f, 0.47f, 0.14f), fur);
            WildlifePart(animal.transform, "Leg", PrimitiveType.Capsule, new Vector3(side * 0.2f, 0.34f, -0.02f),
                new Vector3(0.16f, 0.35f, 0.16f), dark);
        }
        WildlifePart(animal.transform, "Long Tail", PrimitiveType.Capsule, new Vector3(0f, 0.45f, -0.58f),
            new Vector3(0.07f, 0.78f, 0.07f), fur).transform.localRotation = Quaternion.Euler(72f, 0f, 0f);
    }

    private static void CreateHornbill(Transform parent, string name, Vector3 position,
        Material dark, Material cream, Material beak, Material casque, Material eye)
    {
        GameObject animal = CreateWildlifeRoot(parent, name, position, 7f, 0.75f);
        SarawakWildlifeAgent fieldGuide = animal.GetComponent<SarawakWildlifeAgent>();
        fieldGuide.commonName = "Rhinoceros Hornbill";
        fieldGuide.scientificName = "Buceros rhinoceros";
        fieldGuide.observationNote = "Large forest hornbill; protect nesting trees and mature forest habitat.";
        WildlifePart(animal.transform, "Body", PrimitiveType.Sphere, new Vector3(0f, 0.83f, 0f),
            new Vector3(0.46f, 0.52f, 0.76f), dark);
        WildlifePart(animal.transform, "Breast", PrimitiveType.Sphere, new Vector3(0f, 0.77f, 0.43f),
            new Vector3(0.34f, 0.39f, 0.32f), cream);
        WildlifePart(animal.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.46f, 0.43f),
            new Vector3(0.34f, 0.36f, 0.34f), dark);
        WildlifePart(animal.transform, "Bill", PrimitiveType.Cube, new Vector3(0f, 1.42f, 0.83f),
            new Vector3(0.19f, 0.17f, 0.57f), beak);
        WildlifePart(animal.transform, "Casque", PrimitiveType.Sphere, new Vector3(0f, 1.69f, 0.52f),
            new Vector3(0.25f, 0.15f, 0.3f), casque);
        for (int side = -1; side <= 1; side += 2)
        {
            WildlifePart(animal.transform, "Wing", PrimitiveType.Sphere, new Vector3(side * 0.34f, 0.98f, -0.02f),
                new Vector3(0.19f, 0.25f, 0.55f), dark);
            WildlifePart(animal.transform, "Eye", PrimitiveType.Sphere, new Vector3(side * 0.16f, 1.51f, 0.68f),
                new Vector3(0.055f, 0.055f, 0.045f), eye);
            WildlifePart(animal.transform, "Leg", PrimitiveType.Cylinder, new Vector3(side * 0.16f, 0.3f, 0.08f),
                new Vector3(0.055f, 0.18f, 0.055f), beak);
        }
        WildlifePart(animal.transform, "Tail", PrimitiveType.Cube, new Vector3(0f, 0.78f, -0.69f),
            new Vector3(0.12f, 0.1f, 0.42f), cream);
    }

    private static void CreateMonitorLizard(Transform parent, string name, Vector3 position,
        Material scales, Material dark, Material eye)
    {
        GameObject animal = CreateWildlifeRoot(parent, name, position, 10f, 0.95f);
        SarawakWildlifeAgent fieldGuide = animal.GetComponent<SarawakWildlifeAgent>();
        fieldGuide.commonName = "Asian Water Monitor";
        fieldGuide.scientificName = "Varanus salvator";
        fieldGuide.observationNote = "Semi-aquatic monitor lizard often found near wetlands and waterways.";
        WildlifePart(animal.transform, "Long Body", PrimitiveType.Sphere, new Vector3(0f, 0.35f, 0f),
            new Vector3(0.48f, 0.3f, 1.15f), scales);
        WildlifePart(animal.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 0.37f, 0.94f),
            new Vector3(0.31f, 0.23f, 0.43f), scales);
        WildlifePart(animal.transform, "Tail", PrimitiveType.Capsule, new Vector3(0f, 0.3f, -1.12f),
            new Vector3(0.12f, 0.86f, 0.12f), dark).transform.localRotation = Quaternion.Euler(82f, 0f, 0f);
        for (int side = -1; side <= 1; side += 2)
        {
            WildlifePart(animal.transform, "Eye", PrimitiveType.Sphere, new Vector3(side * 0.21f, 0.47f, 1.05f),
                new Vector3(0.055f, 0.055f, 0.055f), eye);
            WildlifePart(animal.transform, "Leg", PrimitiveType.Capsule, new Vector3(side * 0.34f, 0.19f, 0.48f),
                new Vector3(0.12f, 0.2f, 0.12f), dark);
            WildlifePart(animal.transform, "Leg", PrimitiveType.Capsule, new Vector3(side * 0.34f, 0.19f, -0.55f),
                new Vector3(0.12f, 0.2f, 0.12f), dark);
        }
    }

    private static void BuildLighting()
    {
        GameObject previousSun = GameObject.Find("Sarawak Tropical Sun");
        if (previousSun != null) Object.DestroyImmediate(previousSun);

        GameObject sun = new GameObject("Sarawak Tropical Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        light.color = new Color(1f, 0.86f, 0.70f);
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.82f;
        light.shadowBias = 0.045f;
        light.shadowNormalBias = 0.35f;
        light.shadowNearPlane = 0.2f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        RenderSettings.sun = light;

        // A procedural sky provides a real horizon and sun disc without adding
        // a large sky texture dependency. Keep the scene usable if the active
        // render pipeline does not include Unity's procedural sky shader.
        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            Material sky = new Material(skyShader);
            sky.name = "Sarawak Tropical Procedural Sky";
            if (sky.HasProperty("_SunSize")) sky.SetFloat("_SunSize", 0.035f);
            if (sky.HasProperty("_AtmosphereThickness")) sky.SetFloat("_AtmosphereThickness", 1.15f);
            if (sky.HasProperty("_SkyTint")) sky.SetColor("_SkyTint", new Color(0.72f, 0.82f, 0.78f));
            if (sky.HasProperty("_GroundColor")) sky.SetColor("_GroundColor", new Color(0.32f, 0.36f, 0.29f));
            RenderSettings.skybox = SaveMaterialAsset(sky, "SarawakTropicalSky.mat");
        }

        SarawakEnvironmentDirector environment = sun.AddComponent<SarawakEnvironmentDirector>();
        environment.startingHour = 8.5f;
        environment.fullDayDurationSeconds = 1800f;
        environment.timeFlows = true;
        environment.startWithMist = false;

        GameObject previousNightSky = GameObject.Find("Sarawak Night Sky System");
        if (previousNightSky != null) Object.DestroyImmediate(previousNightSky);
        GameObject nightSkyObject = new GameObject("Sarawak Night Sky System");
        SarawakNightSky nightSky = nightSkyObject.AddComponent<SarawakNightSky>();
        nightSky.environment = environment;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.48f, 0.59f, 0.57f);
        RenderSettings.ambientEquatorColor = new Color(0.36f, 0.43f, 0.35f);
        RenderSettings.ambientGroundColor = new Color(0.19f, 0.22f, 0.16f);
        RenderSettings.ambientIntensity = 0.88f;
        RenderSettings.reflectionIntensity = 0.82f;
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.63f, 0.72f, 0.64f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.0024f;

        // Low-glare warm wayfinding pools keep the field route readable at night.
        CreateAreaLight("Forest Trail Lantern 01", new Vector3(-24f, 3.2f, 62f),
            new Color(1f, 0.72f, 0.43f), 2.0f, 13f);
        CreateAreaLight("Forest Trail Lantern 02", new Vector3(28f, 3.2f, 112f),
            new Color(1f, 0.72f, 0.43f), 2.0f, 13f);
        CreateAreaLight("Forest Trail Lantern 03", new Vector3(74f, 3.2f, 178f),
            new Color(1f, 0.72f, 0.43f), 2.0f, 13f);
        CreateAreaLight("Forest Trail Lantern 04", new Vector3(150f, 3.2f, 214f),
            new Color(1f, 0.72f, 0.43f), 2.0f, 13f);
        CreateAreaLight("Field Outpost Perimeter Lantern West", new Vector3(-15f, 3.5f, 34f),
            new Color(1f, 0.76f, 0.52f), 2.4f, 15f);
        CreateAreaLight("Field Outpost Perimeter Lantern East", new Vector3(15f, 3.5f, 34f),
            new Color(1f, 0.76f, 0.52f), 2.4f, 15f);

        // The 4x4 prototype is not part of the current expedition loop; remove
        // any leftover instance from older scene builds instead of leaving a prop.
        GameObject oldFieldVehicle = GameObject.Find("Sarawak Field 4x4");
        if (oldFieldVehicle != null) Object.DestroyImmediate(oldFieldVehicle);
    }
}
