using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;

/// <summary>
/// Creates a separate, editable Sarawak-inspired field environment.
/// It does not overwrite TerminalScene or change the project's startup scene.
/// </summary>
public static class SarawakFieldSceneBuilder
{
    private const string SceneFolder = "Assets/Scenes/Sarawak";
    private const string ScenePath = SceneFolder + "/SarawakFieldScene.unity";

    [MenuItem("Microalgae Hunter/Environment/Build Sarawak Field Scene")]
    public static void BuildScene()
    {
        if (!EditorUtility.DisplayDialog(
            "Build Sarawak Field Scene",
            "This creates a NEW scene at " + ScenePath +
            ". Your existing TerminalScene will not be changed.",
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
        BuildWaterway();
        BuildResearchCamp();
        BuildEcoLaboratory();
        BuildForbiddenLaboratory();
        ScatterVegetation();
        BuildLighting();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog(
            "Sarawak Field Scene Created",
            "The new scene is saved at:\n" + ScenePath +
            "\n\nOpen it from the Project window. Your original TerminalScene is untouched.",
            "OK");
    }

    private static void BuildTerrain()
    {
        TerrainData data = new TerrainData();
        data.heightmapResolution = 257;
        data.size = new Vector3(600f, 55f, 600f);

        int resolution = data.heightmapResolution;
        float[,] heights = new float[resolution, resolution];
        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float nx = (float)x / (resolution - 1);
                float nz = (float)z / (resolution - 1);
                float broad = Mathf.PerlinNoise(nx * 3.2f + 11f, nz * 3.2f + 7f) * 0.035f;
                float detail = Mathf.PerlinNoise(nx * 11f, nz * 11f) * 0.009f;
                float edge = Mathf.Min(nx, 1f - nx, nz, 1f - nz);
                heights[z, x] = Mathf.Clamp(broad + detail + Mathf.Clamp01(edge * 5f) * 0.025f, 0f, 0.12f);
            }
        }
        data.SetHeights(0, 0, heights);
        string terrainDataPath = SceneFolder + "/SarawakTerrainData.asset";
        if (AssetDatabase.LoadAssetAtPath<TerrainData>(terrainDataPath) != null)
            AssetDatabase.DeleteAsset(terrainDataPath);
        AssetDatabase.CreateAsset(data, terrainDataPath);
        Terrain terrain = Terrain.CreateTerrainGameObject(data).GetComponent<Terrain>();
        terrain.name = "Sarawak Rainforest Terrain";
        terrain.transform.position = new Vector3(-300f, 0f, -300f);
        terrain.drawInstanced = true;
        terrain.heightmapPixelError = 8f;
        terrain.basemapDistance = 1000f;
    }

    private static void BuildWaterway()
    {
        Material water = new Material(FindCompatibleShader());
        water.name = "Sarawak River Water";
        water.color = new Color(0.12f, 0.48f, 0.52f, 0.82f);
        water.SetFloat("_Mode", 3f);
        water.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        water.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        water.SetInt("_ZWrite", 0);
        water.DisableKeyword("_ALPHATEST_ON");
        water.EnableKeyword("_ALPHABLEND_ON");
        water.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        water.renderQueue = 3000;
        SaveMaterialAsset(water, "SarawakRiverWater.mat");

        // A winding sequence of broad, shallow water sections forms a navigable river valley.
        Vector3[] positions = {
            new Vector3(-205f, 1.0f, -115f),
            new Vector3(-125f, 1.0f, -65f),
            new Vector3(-45f, 1.0f, -10f),
            new Vector3(35f, 1.0f, 45f),
            new Vector3(115f, 1.0f, 95f),
            new Vector3(205f, 1.0f, 145f)
        };
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject section = GameObject.CreatePrimitive(PrimitiveType.Cube);
            section.name = "River Section " + (i + 1).ToString("00");
            section.transform.position = positions[i];
            section.transform.localScale = new Vector3(115f, 0.35f, 48f);
            section.transform.rotation = Quaternion.Euler(0f, -32f, 0f);
            section.GetComponent<Renderer>().sharedMaterial = water;
            Collider col = section.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
        }
    }

    private static void BuildResearchCamp()
    {
        GameObject camp = new GameObject("Sarawak Field Research Outpost");
        CreateBlock(camp.transform, "Main Research Lab", new Vector3(0f, 2f, 35f),
            new Vector3(18f, 4f, 12f), new Color(0.72f, 0.76f, 0.68f));
        CreateBlock(camp.transform, "Covered Sample Station", new Vector3(15f, 1.8f, 20f),
            new Vector3(9f, 3.6f, 8f), new Color(0.34f, 0.25f, 0.16f));
        CreateBlock(camp.transform, "Solar Canopy", new Vector3(0f, 5f, 35f),
            new Vector3(20f, 0.35f, 14f), new Color(0.12f, 0.18f, 0.16f));
        CreateBlock(camp.transform, "Sample Storage", new Vector3(-13f, 1.5f, 25f),
            new Vector3(5f, 3f, 6f), new Color(0.42f, 0.48f, 0.40f));
        CreateBlock(camp.transform, "Field Equipment Crate", new Vector3(12f, 0.8f, 12f),
            new Vector3(2f, 1.6f, 2f), new Color(0.25f, 0.31f, 0.22f));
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
        SaveMaterialAsset(material, objectName.Replace(" ", "") + ".mat");
        block.GetComponent<Renderer>().sharedMaterial = material;
    }


    private static void BuildEcoLaboratory()
    {
        GameObject lab = new GameObject("GREEN LAB - Sarawak Eco Research Centre");
        Vector3 centre = new Vector3(92f, 0f, -105f);

        CreateBlock(lab.transform, "GreenLab Foundation", centre + new Vector3(0f, 1f, 0f),
            new Vector3(34f, 2f, 24f), new Color(0.25f, 0.34f, 0.29f));
        CreateBlock(lab.transform, "GreenLab Glass Research Hall", centre + new Vector3(0f, 7f, 0f),
            new Vector3(30f, 10f, 20f), new Color(0.36f, 0.67f, 0.57f));
        CreateBlock(lab.transform, "GreenLab Living Roof", centre + new Vector3(0f, 12.4f, 0f),
            new Vector3(34f, 0.8f, 24f), new Color(0.16f, 0.34f, 0.20f));
        CreateBlock(lab.transform, "GreenLab Solar Array", centre + new Vector3(-13f, 13.2f, -3f),
            new Vector3(8f, 0.25f, 12f), new Color(0.08f, 0.16f, 0.23f));
        CreateBlock(lab.transform, "GreenLab Entrance", centre + new Vector3(0f, 2.5f, 12.2f),
            new Vector3(8f, 5f, 0.5f), new Color(0.65f, 0.83f, 0.76f));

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
    }

    private static void BuildForbiddenLaboratory()
    {
        GameObject lab = new GameObject("RESTRICTED - Blackwater Bio Experiment Facility");
        Vector3 centre = new Vector3(-145f, 0f, 170f);

        CreateBlock(lab.transform, "Blackwater Concrete Base", centre + new Vector3(0f, 1f, 0f),
            new Vector3(38f, 2f, 30f), new Color(0.16f, 0.18f, 0.18f));
        CreateBlock(lab.transform, "Blackwater Main Facility", centre + new Vector3(0f, 7f, 0f),
            new Vector3(34f, 12f, 26f), new Color(0.12f, 0.15f, 0.17f));
        CreateBlock(lab.transform, "Blackwater Roof", centre + new Vector3(0f, 13.2f, 0f),
            new Vector3(38f, 0.8f, 30f), new Color(0.08f, 0.09f, 0.10f));
        CreateBlock(lab.transform, "Restricted Security Door", centre + new Vector3(0f, 3f, 13.4f),
            new Vector3(7f, 6f, 0.5f), new Color(0.28f, 0.12f, 0.10f));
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
        CreateAreaLight("Blackwater Red Warning Light",
            centre + new Vector3(0f, 10f, 14f), new Color(1f, 0.08f, 0.04f), 8f, 24f);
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
        SaveMaterialAsset(tankMaterial, objectName.Replace(" ", "") + ".mat");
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
        GameObject lightObject = new GameObject(objectName);
        lightObject.transform.position = position;
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
    }

    private static void ScatterVegetation()
    {
        string[] prefabPaths = {
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/SagoPalm_01_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/SagoPalm_02_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/SagoPalm_03_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/DatePalm_01_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Palms/DatePalm_02_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Groups/BushGroup_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Groups/GrassGroup_Prefab.prefab",
            "Assets/Scenes/Oasis/Art/Vegetation/Prefabs/Groups/LongGrassGroup_Prefab.prefab"
        };

        GameObject[] prefabs = new GameObject[prefabPaths.Length];
        for (int i = 0; i < prefabPaths.Length; i++)
            prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPaths[i]);

        GameObject root = new GameObject("Borneo Tropical Vegetation");
        Random.InitState(2406);
        int placed = 0;
        for (int i = 0; i < 115; i++)
        {
            float x = Random.Range(-270f, 270f);
            float z = Random.Range(-270f, 270f);
            // Keep the research camp and the river channel open for navigation.
            if (Mathf.Abs(x) < 30f && z > -5f && z < 75f) continue;
            if (Mathf.Abs(z - (0.27f * x + 0f)) < 28f) continue;

            int index = Random.Range(0, prefabs.Length);
            if (prefabs[index] == null) continue;

            Vector3 position = new Vector3(x, 0f, z);
            position.y = SampleTerrainHeight(x, z);
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefabs[index], sceneFor(root));
            if (instance == null) continue;
            instance.transform.SetParent(root.transform);
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float scale = index <= 4 ? Random.Range(0.85f, 1.45f) : Random.Range(0.8f, 1.3f);
            instance.transform.localScale *= scale;
            placed++;
        }
        root.name = "Borneo Tropical Vegetation (" + placed + " prefabs)";
    }

    private static Scene sceneFor(GameObject obj)
    {
        return obj.scene;
    }

    private static float SampleTerrainHeight(float x, float z)
    {
        Terrain terrain = Object.FindObjectOfType<Terrain>();
        if (terrain == null) return 0f;
        Vector3 sample = new Vector3(x, 0f, z);
        return terrain.SampleHeight(sample) + terrain.transform.position.y;
    }

    private static Shader FindCompatibleShader()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        return shader;
    }

    private static void SaveMaterialAsset(Material material, string fileName)
    {
        string path = SceneFolder + "/" + fileName;
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
            AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(material, path);
    }

    private static void BuildLighting()
    {
        GameObject sun = new GameObject("Sarawak Tropical Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.color = new Color(1f, 0.91f, 0.76f);
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.42f, 0.48f, 0.39f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.63f, 0.72f, 0.64f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.0018f;
    }
}
