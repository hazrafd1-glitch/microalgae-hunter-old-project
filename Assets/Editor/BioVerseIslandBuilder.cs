using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BioVerseIslandBuilder
{
    private const string SceneFolder = "Assets/BioVerse/Scenes";
    private const string ScenePath = SceneFolder + "/BioVerseIsland.unity";

    [MenuItem("Microalgae Hunter/BioVerse/0. Build New BioVerse Island Scene")]
    public static void BuildIsland()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        if (!AssetDatabase.IsValidFolder("Assets/BioVerse"))
            AssetDatabase.CreateFolder("Assets", "BioVerse");
        EnsureFolder("Assets/BioVerse", "Scenes");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Material sand = MakeMaterial("BioVerse Shore Sand", new Color(0.78f, 0.67f, 0.43f));
        Material water = MakeMaterial("BioVerse Ocean Water", new Color(0.025f, 0.36f, 0.48f));
        Material riverMat = MakeMaterial("BioVerse River Water", new Color(0.10f, 0.62f, 0.68f));
        Material wood = MakeMaterial("BioVerse Lab Timber", new Color(0.24f, 0.18f, 0.12f));
        Material white = MakeMaterial("BioVerse Lab Ceramic", new Color(0.78f, 0.87f, 0.86f));
        Material glass = MakeMaterial("BioVerse Lab Glass", new Color(0.23f, 0.68f, 0.72f));
        Material leaf = MakeMaterial("BioVerse Tropical Foliage", new Color(0.12f, 0.40f, 0.22f));
        Material trunk = MakeMaterial("BioVerse Palm Trunk", new Color(0.34f, 0.22f, 0.13f));

        TerrainData data = new TerrainData();
        data.heightmapResolution = 129;
        data.size = new Vector3(520f, 75f, 520f);
        float[,] heights = new float[129, 129];
        for (int z = 0; z < 129; z++)
        for (int x = 0; x < 129; x++)
        {
            float nx = (x / 128f - 0.5f) * 2f;
            float nz = (z / 128f - 0.5f) * 2f;
            float radius = Mathf.Sqrt(nx * nx * 0.88f + nz * nz * 1.12f);
            float island = Mathf.Clamp01((1.02f - radius) / 0.42f);
            float hills = Mathf.PerlinNoise(x * 0.055f, z * 0.055f) * 0.09f +
                          Mathf.PerlinNoise(x * 0.018f + 20f, z * 0.018f) * 0.12f;
            float ridge = Mathf.Exp(-((nx + 0.18f) * (nx + 0.18f) * 5f + (nz - 0.12f) * (nz - 0.12f) * 3f)) * 0.24f;
            float height = Mathf.Clamp01(0.012f + island * (0.10f + hills + ridge));
            float worldX = (x / 128f - 0.5f) * 520f;
            float worldZ = (z / 128f - 0.5f) * 520f;
            float riverDistance = DistanceToRiver(worldX, worldZ);
            if (riverDistance < 14f)
                height = Mathf.Min(height, 0.035f + riverDistance * 0.0018f);
            heights[z, x] = height;
        }
        data.SetHeights(0, 0, heights);

        // Generate and apply a natural tropical ground texture.
        string terrainFolder = "Assets/BioVerse/Terrain";
        if (!AssetDatabase.IsValidFolder(terrainFolder))
            AssetDatabase.CreateFolder("Assets/BioVerse", "Terrain");
        string texturePath = terrainFolder + "/BioVerse_Tropical_Ground.png";
        if (!File.Exists(texturePath))
        {
            Texture2D groundTexture = new Texture2D(256, 256, TextureFormat.RGB24, false);
            Color[] pixels = new Color[256 * 256];
            for (int ty = 0; ty < 256; ty++)
            for (int tx = 0; tx < 256; tx++)
            {
                float n = Mathf.PerlinNoise(tx * 0.035f, ty * 0.035f) * 0.10f
                        + Mathf.PerlinNoise(tx * 0.11f + 40f, ty * 0.11f) * 0.035f;
                float fleck = Random.Range(-0.018f, 0.018f);
                pixels[ty * 256 + tx] = new Color(0.30f + n + fleck, 0.34f + n + fleck, 0.20f + n * 0.5f + fleck);
            }
            groundTexture.SetPixels(pixels);
            groundTexture.Apply();
            File.WriteAllBytes(texturePath, groundTexture.EncodeToPNG());
            Object.DestroyImmediate(groundTexture);
            AssetDatabase.Refresh();
        }
        Texture2D importedGround = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        string layerPath = terrainFolder + "/BioVerse_Tropical_Ground.terrainlayer";
        TerrainLayer groundLayer = AssetDatabase.LoadAssetAtPath<TerrainLayer>(layerPath);
        if (groundLayer == null)
        {
            groundLayer = new TerrainLayer();
            groundLayer.diffuseTexture = importedGround;
            groundLayer.tileSize = new Vector2(32f, 32f);
            AssetDatabase.CreateAsset(groundLayer, layerPath);
        }
        else
        {
            groundLayer.diffuseTexture = importedGround;
            groundLayer.tileSize = new Vector2(32f, 32f);
            EditorUtility.SetDirty(groundLayer);
        }
        data.terrainLayers = new TerrainLayer[] { groundLayer };
        float[,,] terrainPaint = new float[129, 129, 1];
        for (int tz = 0; tz < 129; tz++)
        for (int tx = 0; tx < 129; tx++)
            terrainPaint[tz, tx, 0] = 1f;
        data.SetAlphamaps(0, 0, terrainPaint);

        GameObject terrainObject = Terrain.CreateTerrainGameObject(data);
        terrainObject.name = "BioVerse Island Terrain";
        terrainObject.transform.position = new Vector3(-260f, 0f, -260f);

        CreateCube("Surrounding Tropical Ocean", new Vector3(0f, -1.8f, 0f),
            new Vector3(1800f, 2f, 1800f), water);

        // A winding freshwater river runs from the highland toward the southern coast.
        Vector3[] riverPoints = {
            new Vector3(-72f, 3.2f, 178f), new Vector3(-42f, 3.1f, 130f),
            new Vector3(18f, 3.0f, 92f), new Vector3(54f, 2.8f, 35f),
            new Vector3(30f, 2.5f, -24f), new Vector3(-18f, 2.2f, -78f),
            new Vector3(-8f, 1.9f, -132f), new Vector3(35f, 1.7f, -202f)
        };
        for (int i = 0; i < riverPoints.Length - 1; i++)
        {
            Vector3 a = riverPoints[i], b = riverPoints[i + 1];
            Vector3 delta = b - a;
            GameObject segment = CreateCube("River Bend " + (i + 1), (a + b) * 0.5f,
                new Vector3(17f, 0.35f, delta.magnitude + 7f), riverMat);
            segment.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
        }
        CreateCube("River Mouth Lagoon", new Vector3(34f, 1.4f, -210f),
            new Vector3(62f, 0.3f, 38f), riverMat);

        // Beach approach and a visible field research station.
        CreateCube("Research Station Foundation", new Vector3(105f, 13.5f, 70f),
            new Vector3(58f, 2f, 42f), sand);
        CreateLab(new Vector3(105f, 14.5f, 70f), white, glass, wood);
        CreateCube("Field Sampling Dock", new Vector3(35f, 4.0f, -175f),
            new Vector3(12f, 1f, 48f), wood);

        // Tropical vegetation, distributed away from the lab and main river corridor.
        Random.InitState(20261231);
        int placed = 0, attempts = 0;
        while (placed < 115 && attempts < 900)
        {
            attempts++;
            float x = Random.Range(-225f, 225f);
            float z = Random.Range(-225f, 225f);
            float radial = (x * x) / (220f * 220f) + (z * z) / (210f * 210f);
            if (radial > 0.80f) continue;
            if (Vector2.Distance(new Vector2(x, z), new Vector2(105f, 70f)) < 48f) continue;
            if (DistanceToRiver(x, z) < 17f) continue;
            float y = data.GetInterpolatedHeight((x + 260f) / 520f, (z + 260f) / 520f);
            CreatePalm(new Vector3(x, y, z), trunk, leaf, Random.Range(0.8f, 1.35f));
            placed++;
        }

        // Rocks and a simple marked sampling point.
        for (int i = 0; i < 28; i++)
        {
            float angle = i * Mathf.PI * 2f / 28f;
            Vector3 p = new Vector3(Mathf.Cos(angle) * 195f, 0f, Mathf.Sin(angle) * 190f);
            float y = data.GetInterpolatedHeight((p.x + 260f) / 520f, (p.z + 260f) / 520f);
            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Coastal Rock";
            rock.transform.position = new Vector3(p.x, y + 1f, p.z);
            rock.transform.localScale = new Vector3(5f, 2.4f, 3.6f);
            rock.GetComponent<Renderer>().sharedMaterial = sand;
        }

        // Player spawn, first-person camera and collection system.
        GameObject player = new GameObject("BioVerse Explorer");
        // Spawn in a clear opening and face the research station and island interior.
        float spawnX = 12f;
        float spawnZ = 145f;
        float spawnY = data.GetInterpolatedHeight((spawnX + 260f) / 520f, (spawnZ + 260f) / 520f);
        player.transform.position = new Vector3(spawnX, spawnY + 2f, spawnZ);
        Vector3 labDirection = new Vector3(105f - spawnX, 0f, 70f - spawnZ);
        player.transform.rotation = Quaternion.LookRotation(labDirection.normalized, Vector3.up);
        CharacterController character = player.AddComponent<CharacterController>();
        character.height = 1.8f;
        character.radius = 0.36f;
        character.center = new Vector3(0f, 0.9f, 0f);
        GameObject pivot = new GameObject("Camera Pivot");
        pivot.transform.SetParent(player.transform);
        pivot.transform.localPosition = new Vector3(0f, 1.55f, 0f);
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(pivot.transform);
        cameraObject.transform.localPosition = Vector3.zero;
        cameraObject.transform.localRotation = Quaternion.identity;
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
        player.AddComponent<BioVerseExplorerController>().cameraPivot = pivot.transform;

        BioVerseCreatureCatalog catalog = AssetDatabase.LoadAssetAtPath<BioVerseCreatureCatalog>(
            "Assets/BioVerse/Data/BioVerseCreatureCatalog.asset");
        GameObject collectionHost = new GameObject("BioVerse Creature Collection");
        BioVerseCreatureCollection collection = collectionHost.AddComponent<BioVerseCreatureCollection>();
        collection.catalog = catalog;
        BioVerseCollectionTerminal terminal = collectionHost.AddComponent<BioVerseCollectionTerminal>();
        terminal.collection = collection;

        GameObject sun = new GameObject("BioVerse Tropical Sun");
        Light sunlight = sun.AddComponent<Light>();
        sunlight.type = LightType.Directional;
        sunlight.intensity = 1.25f;
        sunlight.color = new Color(1f, 0.91f, 0.76f);
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        RenderSettings.ambientLight = new Color(0.48f, 0.58f, 0.62f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.56f, 0.72f, 0.73f);
        RenderSettings.fogDensity = 0.0014f;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("BioVerse Island Created",
            "A new BioVerse Island scene has been created and saved.\n\n" +
            "Explore: WASD, mouse look, Shift sprint, Space jump.\n" +
            "Press B to open the creature collection.\n\n" +
            "Your previous scene was not deleted.", "Let's Explore");
        Debug.Log("BioVerse Island created at " + ScenePath);
    }

    [MenuItem("Microalgae Hunter/BioVerse/1. Upgrade Existing Island Visuals")]
    public static void UpgradeExistingIslandVisuals()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Stop Play Mode", "Stop Play Mode before upgrading the island visuals.", "OK");
            return;
        }

        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null)
        {
            EditorUtility.DisplayDialog("BioVerse Island Not Found", "Open the saved BioVerseIsland scene first.", "OK");
            return;
        }

        GameObject oldUpgrade = GameObject.Find("BioVerse Visual Upgrade");
        if (oldUpgrade != null)
            Object.DestroyImmediate(oldUpgrade);

        GameObject root = new GameObject("BioVerse Visual Upgrade");
        Undo.RegisterCreatedObjectUndo(root, "Upgrade BioVerse Island Visuals");

        Material darkGlass = MakeMaterial("BioVerse Deep Teal Glass", new Color(0.035f, 0.24f, 0.29f));
        Material trim = MakeMaterial("BioVerse Lab Silver Trim", new Color(0.48f, 0.58f, 0.59f));
        Material brightGlass = MakeMaterial("BioVerse Lab Window Glass", new Color(0.22f, 0.72f, 0.78f));
        Material pathMat = MakeMaterial("BioVerse Warm Stone Path", new Color(0.48f, 0.43f, 0.31f));
        Material foliage = MakeMaterial("BioVerse Broadleaf Green", new Color(0.075f, 0.29f, 0.13f));
        Material foliageLight = MakeMaterial("BioVerse Leaf Highlights", new Color(0.19f, 0.43f, 0.19f));

        Vector3 lab = new Vector3(105f, 14.5f, 70f);
        CreateDecorativeCube(root.transform, "Lab Front Canopy", lab + new Vector3(0f, 8.3f, -14f),
            new Vector3(29f, 0.65f, 8f), darkGlass);
        CreateDecorativeCube(root.transform, "Lab Entrance Walkway", lab + new Vector3(0f, -6.7f, -19f),
            new Vector3(16f, 0.35f, 14f), pathMat);
        for (int i = -2; i <= 2; i++)
        {
            CreateDecorativeCube(root.transform, "Lab Window Mullion", lab + new Vector3(i * 5.1f, 5.8f, -11.45f),
                new Vector3(0.22f, 7.5f, 0.28f), trim);
        }
        for (int i = 0; i < 4; i++)
        {
            CreateDecorativeCube(root.transform, "Lab Solar Panel", lab + new Vector3(-11f + i * 7.2f, 15.45f, 1f),
                new Vector3(6.2f, 0.22f, 8.5f), darkGlass);
        }
        CreateDecorativeCube(root.transform, "BioResearch Entrance Sign", lab + new Vector3(0f, 10.5f, -11.65f),
            new Vector3(15f, 1.6f, 0.45f), brightGlass);

        // Add broadleaf clusters around the island while keeping the lab approach and river corridor clear.
        Random.InitState(20270101);
        int added = 0;
        for (int attempt = 0; attempt < 650 && added < 42; attempt++)
        {
            float x = Random.Range(-210f, 210f);
            float z = Random.Range(-210f, 210f);
            if ((x * x) / (205f * 205f) + (z * z) / (195f * 195f) > 0.76f) continue;
            if (Vector2.Distance(new Vector2(x, z), new Vector2(105f, 70f)) < 58f) continue;
            if (DistanceToRiver(x, z) < 19f) continue;
            float y = terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
            float scale = Random.Range(0.85f, 1.45f);
            CreateBroadleafCluster(root.transform, new Vector3(x, y, z), foliage, foliageLight, scale);
            added++;
        }

        // A clear stone approach leads from the spawn area toward the research station.
        Vector3[] pathPoints = {
            new Vector3(12f, 0f, 145f), new Vector3(28f, 0f, 126f),
            new Vector3(48f, 0f, 112f), new Vector3(72f, 0f, 96f),
            new Vector3(92f, 0f, 80f)
        };
        for (int i = 0; i < pathPoints.Length - 1; i++)
        {
            Vector3 a = pathPoints[i], b = pathPoints[i + 1];
            Vector3 mid = (a + b) * 0.5f;
            mid.y = terrain.SampleHeight(mid) + terrain.transform.position.y + 0.18f;
            Vector3 delta = b - a;
            GameObject segment = CreateDecorativeCube(root.transform, "Research Trail Segment",
                mid, new Vector3(5.5f, 0.3f, delta.magnitude + 1.5f), pathMat);
            segment.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("BioVerse Visual Upgrade Complete",
            "Added lab detailing, a research approach path and broadleaf vegetation. Your player and collection objects were preserved.", "Continue");
    }

    [MenuItem("Microalgae Hunter/BioVerse/2. Upgrade BioResearch Lab Architecture")]
    public static void UpgradeBioResearchLabArchitecture()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Stop Play Mode", "Stop Play Mode before upgrading the lab.", "OK");
            return;
        }

        if (GameObject.Find("BioVerse Modern Lab Upgrade") != null)
        {
            EditorUtility.DisplayDialog("Already Applied", "The modern lab upgrade is already in this scene.", "OK");
            return;
        }

        GameObject existingLab = GameObject.Find("BioResearch Lab Main Building");
        if (existingLab == null)
        {
            EditorUtility.DisplayDialog("Lab Not Found", "Open the BioVerseIsland scene and make sure the original lab is present.", "OK");
            return;
        }

        GameObject root = new GameObject("BioVerse Modern Lab Upgrade");
        Undo.RegisterCreatedObjectUndo(root, "Upgrade BioResearch Lab Architecture");
        Vector3 lab = new Vector3(105f, 14.5f, 70f);

        Material graphite = MakeMaterial("BioVerse Lab Graphite", new Color(0.075f, 0.12f, 0.15f));
        Material glass = MakeMaterial("BioVerse Lab Ocean Glass", new Color(0.10f, 0.48f, 0.57f));
        Material pale = MakeMaterial("BioVerse Lab Pearl Panels", new Color(0.78f, 0.86f, 0.84f));
        Material cyan = MakeMaterial("BioVerse Lab Cyan Accents", new Color(0.12f, 0.82f, 0.88f));
        Material roof = MakeMaterial("BioVerse Lab Roof Finish", new Color(0.16f, 0.22f, 0.24f));

        // Contemporary upper research wing, set over the existing blockout.
        CreateDecorativeCube(root.transform, "Modern Upper Research Wing", lab + new Vector3(0f, 11.3f, 0.5f),
            new Vector3(28f, 8f, 19f), pale);
        CreateDecorativeCube(root.transform, "Upper Glass Curtain Wall", lab + new Vector3(0f, 11.3f, -9.25f),
            new Vector3(25f, 6.4f, 0.24f), glass);
        CreateDecorativeCube(root.transform, "Upper Floor Shadow Band", lab + new Vector3(0f, 7.15f, -11.55f),
            new Vector3(34f, 0.65f, 1.0f), graphite);
        CreateDecorativeCube(root.transform, "Floating Roof Canopy", lab + new Vector3(0f, 16.0f, 0.0f),
            new Vector3(37f, 0.8f, 27f), roof);
        CreateDecorativeCube(root.transform, "Roof Cyan Light Strip", lab + new Vector3(0f, 15.52f, -13.55f),
            new Vector3(31f, 0.12f, 0.22f), cyan);

        // Tall glass entrance lobby with clean structural fins.
        CreateDecorativeCube(root.transform, "Entrance Lobby Glass", lab + new Vector3(0f, 3.7f, -11.82f),
            new Vector3(13f, 7.0f, 0.22f), glass);
        for (int i = -3; i <= 3; i++)
        {
            CreateDecorativeCube(root.transform, "Facade Vertical Fin", lab + new Vector3(i * 4.0f, 8.0f, -11.9f),
                new Vector3(0.22f, 13.5f, 0.42f), graphite);
        }
        CreateDecorativeCube(root.transform, "Main Entrance Portal Left", lab + new Vector3(-7.4f, 4.2f, -12.25f),
            new Vector3(0.55f, 8.4f, 0.7f), pale);
        CreateDecorativeCube(root.transform, "Main Entrance Portal Right", lab + new Vector3(7.4f, 4.2f, -12.25f),
            new Vector3(0.55f, 8.4f, 0.7f), pale);
        CreateDecorativeCube(root.transform, "Entrance Header", lab + new Vector3(0f, 8.35f, -12.25f),
            new Vector3(15.3f, 0.55f, 0.7f), pale);

        // Side wings and rooftop equipment create a larger research-campus silhouette.
        CreateDecorativeCube(root.transform, "East Research Wing", lab + new Vector3(23f, 4.4f, 2f),
            new Vector3(13f, 8.8f, 20f), pale);
        CreateDecorativeCube(root.transform, "East Wing Glass", lab + new Vector3(23f, 5.2f, -8.15f),
            new Vector3(10.5f, 6.3f, 0.2f), glass);
        CreateDecorativeCube(root.transform, "West Laboratory Wing", lab + new Vector3(-22f, 3.7f, 1f),
            new Vector3(12f, 7.4f, 18f), pale);
        for (int i = 0; i < 4; i++)
        {
            CreateDecorativeCube(root.transform, "Rooftop Solar Array", lab + new Vector3(-12f + i * 8f, 16.52f, 5f),
                new Vector3(6.5f, 0.18f, 8f), glass);
        }

        // Readable sign and soft entrance lighting.
        GameObject sign = new GameObject("BioResearch Lab Sign Text");
        sign.transform.SetParent(root.transform);
        sign.transform.position = lab + new Vector3(0f, 9.45f, -12.35f);
        TextMesh textMesh = sign.AddComponent<TextMesh>();
        textMesh.text = "BIORESEARCH  |  MICROALGAE";
        textMesh.characterSize = 0.42f;
        textMesh.fontSize = 64;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = new Color(0.78f, 0.98f, 0.98f);
        sign.transform.rotation = Quaternion.identity;

        GameObject entryLightObject = new GameObject("BioResearch Entrance Lighting");
        entryLightObject.transform.SetParent(root.transform);
        entryLightObject.transform.position = lab + new Vector3(0f, 8.5f, -16f);
        Light entryLight = entryLightObject.AddComponent<Light>();
        entryLight.type = LightType.Point;
        entryLight.color = new Color(0.25f, 0.82f, 0.92f);
        entryLight.intensity = 3f;
        entryLight.range = 22f;

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("BioResearch Lab Upgraded",
            "Added a modern glass facade, upper research wing, side laboratories, rooftop solar arrays and entrance lighting. Existing island gameplay objects were preserved.", "Continue");
    }

    private static GameObject CreateDecorativeCube(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        return go;
    }

    private static void CreateBroadleafCluster(Transform parent, Vector3 position, Material dark, Material light, float scale)
    {
        GameObject cluster = new GameObject("Tropical Broadleaf Cluster");
        cluster.transform.SetParent(parent);
        cluster.transform.position = position;
        for (int i = 0; i < 5; i++)
        {
            float angle = i * Mathf.PI * 2f / 5f;
            Vector3 offset = new Vector3(Mathf.Cos(angle) * 1.25f, 0.65f + (i % 2) * 0.25f, Mathf.Sin(angle) * 1.25f);
            GameObject leaf = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaf.name = "Broadleaf Canopy";
            leaf.transform.SetParent(cluster.transform);
            leaf.transform.localPosition = offset * scale;
            leaf.transform.localScale = new Vector3(2.3f, 1.15f, 1.8f) * scale;
            leaf.GetComponent<Renderer>().sharedMaterial = (i % 2 == 0) ? dark : light;
        }
    }

    private static void CreateLab(Vector3 position, Material wall, Material glass, Material wood)
    {
        CreateCube("BioResearch Lab Main Building", position + new Vector3(0f, 6f, 0f),
            new Vector3(32f, 12f, 22f), wall);
        CreateCube("Lab Glass Front", position + new Vector3(0f, 6f, -11.2f),
            new Vector3(24f, 8f, 0.35f), glass);
        CreateCube("Lab Roof", position + new Vector3(0f, 12.4f, 0f),
            new Vector3(36f, 1f, 26f), wood);
        CreateCube("Lab Entrance", position + new Vector3(0f, 2.2f, -11.6f),
            new Vector3(4f, 4.5f, 0.5f), wood);
        CreateCube("Lab Sign", position + new Vector3(0f, 10.2f, -11.6f),
            new Vector3(12f, 1.3f, 0.35f), glass);
        CreateCube("Lab Side Wing", position + new Vector3(22f, 3.5f, 3f),
            new Vector3(12f, 7f, 17f), wall);
        CreateCube("Lab Solar Canopy", position + new Vector3(-2f, 15f, 1f),
            new Vector3(25f, 0.5f, 15f), glass);
    }

    private static void CreatePalm(Vector3 position, Material trunk, Material leaves, float scale)
    {
        GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stem.name = "Tropical Palm Trunk";
        stem.transform.position = position + Vector3.up * (4f * scale);
        stem.transform.localScale = new Vector3(0.65f * scale, 4f * scale, 0.65f * scale);
        stem.GetComponent<Renderer>().sharedMaterial = trunk;
        for (int i = 0; i < 7; i++)
        {
            float angle = i * Mathf.PI * 2f / 7f;
            Vector3 direction = new Vector3(Mathf.Cos(angle), 0.22f, Mathf.Sin(angle));
            GameObject frond = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            frond.name = "Palm Canopy Frond";
            frond.transform.position = position + Vector3.up * (8f * scale) + direction * (2.7f * scale);
            frond.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);
            frond.transform.localScale = new Vector3(1.1f, 3.4f, 0.75f) * scale;
            frond.GetComponent<Renderer>().sharedMaterial = leaves;
        }
    }

    private static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        return go;
    }

    private static Material MakeMaterial(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = name;
        material.color = color;
        return material;
    }

    private static float DistanceToRiver(float x, float z)
    {
        Vector2[] points = {
            new Vector2(-72f,178f), new Vector2(-42f,130f), new Vector2(18f,92f),
            new Vector2(54f,35f), new Vector2(30f,-24f), new Vector2(-18f,-78f),
            new Vector2(-8f,-132f), new Vector2(35f,-202f)
        };
        Vector2 p = new Vector2(x,z);
        float min = float.MaxValue;
        for (int i=0;i<points.Length-1;i++)
        {
            Vector2 a=points[i], b=points[i+1], ab=b-a;
            float t=Mathf.Clamp01(Vector2.Dot(p-a,ab)/Mathf.Max(0.001f,ab.sqrMagnitude));
            min=Mathf.Min(min,Vector2.Distance(p,a+ab*t));
        }
        return min;
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, child);
    }
}
