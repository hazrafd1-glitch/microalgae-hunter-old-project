using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BioVerseCreatureShowcaseBuilder
{
    private const string RootName = "BioVerse 12 Creature Showcase";
    private const string CatalogPath = "Assets/BioVerse/Data/BioVerseCreatureCatalog.asset";

    [MenuItem("Microalgae Hunter/BioVerse/4. Build 12 Creature Visual Showcase")]
    public static void BuildShowcase()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Stop Play Mode", "Stop Play Mode before building the creature showcase.", "OK");
            return;
        }

        if (GameObject.Find(RootName) != null)
        {
            EditorUtility.DisplayDialog("Showcase Already Exists",
                "The 12-creature showcase is already in this scene. Existing objects and collection data were left untouched.", "OK");
            return;
        }

        BioVerseCreatureCatalog catalog = AssetDatabase.LoadAssetAtPath<BioVerseCreatureCatalog>(CatalogPath);
        if (catalog == null || catalog.creatures == null || catalog.creatures.Count == 0)
        {
            EditorUtility.DisplayDialog("Creature Catalog Missing",
                "Open BioVerseIsland and run the existing creature catalog / roster setup first.", "OK");
            return;
        }

        GameObject root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Build BioVerse Creature Showcase");

        Vector3 center = new Vector3(105f, 8.8f, 35f);
        Material platformMat = MakeMaterial("BioVerse Showcase Platform", new Color(0.035f, 0.12f, 0.15f), 0.45f);
        Material trimMat = MakeMaterial("BioVerse Showcase Cyan Trim", new Color(0.08f, 0.75f, 0.78f), 0.55f);
        CreatePrimitive(root.transform, PrimitiveType.Cube, "Showcase Floor", center + new Vector3(0f, -0.45f, 0f),
            new Vector3(25f, 0.55f, 15f), platformMat);

        for (int i = 0; i < catalog.creatures.Count && i < 12; i++)
        {
            BioVerseCreatureDefinition definition = catalog.creatures[i];
            if (definition == null) continue;

            int column = i % 4;
            int row = i / 4;
            Vector3 position = center + new Vector3((column - 1.5f) * 5.8f, 0.1f, (1f - row) * 4.7f);
            GameObject stand = CreatePrimitive(root.transform, PrimitiveType.Cylinder,
                "Display Podium " + (i + 1).ToString("00"), position + Vector3.down * 0.02f,
                new Vector3(1.65f, 0.18f, 1.65f), platformMat);
            CreatePrimitive(stand.transform, PrimitiveType.Cylinder, "Cyan Podium Rim",
                new Vector3(0f, 0.85f, 0f), new Vector3(1.72f, 0.08f, 1.72f), trimMat);

            Color bodyColor = GetColor(definition.id);
            Material bodyMat = MakeMaterial("BioVerse " + definition.displayName + " Body", bodyColor, 0.72f);
            Material accentMat = MakeMaterial("BioVerse " + definition.displayName + " Accent",
                Color.Lerp(bodyColor, Color.white, 0.48f), 0.58f);
            Material darkMat = MakeMaterial("BioVerse Creature Eye", new Color(0.012f, 0.025f, 0.035f), 0.25f);
            Material shineMat = MakeMaterial("BioVerse Eye Highlight", Color.white, 0.2f);

            GameObject creature = new GameObject(definition.displayName + " 3D Preview");
            creature.transform.SetParent(root.transform);
            creature.transform.localPosition = position + new Vector3(0f, 1.2f, 0f);
            // Idle animation is added in a separate pass after the visual showcase compiles.
            BuildBody(creature.transform, definition.id, bodyMat, accentMat);
            AddFace(creature.transform, darkMat, shineMat, bodyColor);

            TextMesh label = new GameObject("Creature Label").AddComponent<TextMesh>();
            label.transform.SetParent(root.transform);
            label.transform.position = position + new Vector3(0f, 0.48f, -1.05f);
            label.transform.rotation = Quaternion.identity;
            label.text = definition.displayName + "\n" + definition.scientificName;
            label.fontSize = 42;
            label.characterSize = 0.075f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = new Color(0.72f, 1f, 0.94f);
        }

        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Creature Showcase Added",
            "Added up to 12 stylized 3D preview creatures beside the research lab. This is a visual showcase prototype; it does not replace the saved collection or yet implement capture and battle.", "Great");
    }

    [MenuItem("Microalgae Hunter/BioVerse/5. Add Idle Motion to Existing Showcase")]
    public static void AddIdleMotionToExistingShowcase()
    {
        GameObject root = GameObject.Find(RootName);
        if (root == null)
        {
            EditorUtility.DisplayDialog("Showcase Not Found",
                "Build the 12 Creature Visual Showcase first.", "OK");
            return;
        }

        int added = 0;
        BioVerseCreatureIdleMotion[] existing = root.GetComponentsInChildren<BioVerseCreatureIdleMotion>(true);
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
        {
            if (!child.name.EndsWith("3D Preview")) continue;
            if (child.GetComponent<BioVerseCreatureIdleMotion>() == null)
            {
                Undo.AddComponent<BioVerseCreatureIdleMotion>(child.gameObject);
                added++;
            }
        }

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Creature Idle Motion Ready",
            "Idle bobbing and gentle rotation were added to " + added +
            " creature previews. Existing collection data was not changed.", "Great");
    }

    [MenuItem("Microalgae Hunter/BioVerse/6. Enable Field Scan & Collection")]
    public static void EnableFieldScanAndCollection()
    {
        GameObject root = GameObject.Find(RootName);
        if (root == null)
        {
            EditorUtility.DisplayDialog("Showcase Not Found",
                "Build the 12 Creature Visual Showcase first.", "OK");
            return;
        }

        BioVerseCreatureCatalog catalog = AssetDatabase.LoadAssetAtPath<BioVerseCreatureCatalog>(CatalogPath);
        if (catalog == null)
        {
            EditorUtility.DisplayDialog("Catalog Missing",
                "The BioVerse creature catalog could not be found.", "OK");
            return;
        }

        int configured = 0;
        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
        {
            if (!child.name.EndsWith("3D Preview")) continue;

            string displayName = child.name.Replace(" 3D Preview", string.Empty);
            BioVerseCreatureDefinition definition = catalog.creatures.Find(
                item => item != null && item.displayName == displayName);
            if (definition == null) continue;

            BioVerseFieldScanTarget target = child.GetComponent<BioVerseFieldScanTarget>();
            if (target == null) target = Undo.AddComponent<BioVerseFieldScanTarget>(child.gameObject);
            Undo.RecordObject(target, "Configure BioVerse Field Scan");
            target.speciesId = definition.id;

            SphereCollider scanCollider = child.GetComponent<SphereCollider>();
            if (scanCollider == null) scanCollider = Undo.AddComponent<SphereCollider>(child.gameObject);
            scanCollider.isTrigger = true;
            scanCollider.center = new Vector3(0f, 0.1f, 0f);
            scanCollider.radius = 1.8f;
            configured++;
        }

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Field Scan Enabled",
            "Configured " + configured + " creature previews. Approach a creature and press E, or use the on-screen SCAN & COLLECT button. Each successful scan adds it to the existing saved collection.", "Great");
    }

    private static void BuildBody(Transform parent, string id, Material body, Material accent)
    {
        if (id == "arthrospira-platensis")
        {
            for (int i = 0; i < 7; i++)
            {
                float angle = i * 0.72f;
                Vector3 p = new Vector3(Mathf.Cos(angle) * 0.48f, (i - 3) * 0.18f, Mathf.Sin(angle) * 0.48f);
                CreatePrimitive(parent, PrimitiveType.Sphere, "Spiral filament segment", p,
                    new Vector3(0.55f, 0.42f, 0.55f), i % 2 == 0 ? body : accent);
            }
            return;
        }

        if (id == "skeletonema-costatum")
        {
            for (int i = 0; i < 5; i++)
                CreatePrimitive(parent, PrimitiveType.Cylinder, "Amber diatom chain disc",
                    new Vector3(0f, (i - 2) * 0.31f, 0f), new Vector3(0.72f, 0.22f, 0.72f),
                    i % 2 == 0 ? body : accent);
            return;
        }

        Vector3 scale = id == "dunaliella-salina" || id == "euglena-gracilis"
            ? new Vector3(1.25f, 0.82f, 0.82f) : new Vector3(1.35f, 1.25f, 1.15f);
        CreatePrimitive(parent, PrimitiveType.Sphere, "Microalgae cell body", Vector3.zero, scale, body);

        if (id == "phaeodactylum-tricornutum")
        {
            AddSpike(parent, accent, new Vector3(0f, 0.15f, 0.55f), new Vector3(0.16f, 0.18f, 0.8f));
            AddSpike(parent, accent, new Vector3(-0.52f, 0f, -0.1f), new Vector3(0.16f, 0.18f, 0.8f), 0f, -55f);
            AddSpike(parent, accent, new Vector3(0.52f, 0f, -0.1f), new Vector3(0.16f, 0.18f, 0.8f), 0f, 55f);
        }
        else if (id == "scenedesmus-obliquus" || id == "haematococcus-pluvialis" || id == "pavlova-lutheri")
        {
            int count = id == "haematococcus-pluvialis" ? 10 : 8;
            for (int i = 0; i < count; i++)
            {
                float a = i * Mathf.PI * 2f / count;
                Vector3 p = new Vector3(Mathf.Cos(a) * 0.72f, Mathf.Sin(a) * 0.72f, 0f);
                AddSpike(parent, accent, p, new Vector3(0.17f, 0.17f, id == "pavlova-lutheri" ? 0.45f : 0.34f),
                    0f, -a * Mathf.Rad2Deg);
            }
        }
        else if (id == "chlamydomonas-reinhardtii" || id == "tetraselmis-suecica" ||
                 id == "isochrysis-galbana" || id == "nannochloropsis-oceanica")
        {
            int count = id == "tetraselmis-suecica" ? 4 : 2;
            for (int i = 0; i < count; i++)
            {
                float a = (i - (count - 1) * 0.5f) * 0.32f;
                CreatePrimitive(parent, PrimitiveType.Cylinder, "Flagellum",
                    new Vector3(Mathf.Sin(a) * 0.35f, 0.12f, 0.75f + Mathf.Cos(a) * 0.12f),
                    new Vector3(0.035f, 0.65f, 0.035f), accent).transform.localRotation = Quaternion.Euler(90f, 0f, a * Mathf.Rad2Deg);
            }
        }
        else if (id == "thraustochytrium-sp" || id == "botryococcus-braunii")
        {
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                CreatePrimitive(parent, PrimitiveType.Sphere, "Lipid / colony droplet",
                    new Vector3(Mathf.Cos(a) * 0.42f, Mathf.Sin(a) * 0.42f, 0.42f),
                    Vector3.one * 0.32f, accent);
            }
        }
    }

    private static void AddFace(Transform parent, Material eyes, Material shine, Color body)
    {
        for (int i = -1; i <= 1; i += 2)
        {
            Vector3 eye = new Vector3(i * 0.32f, 0.12f, 0.58f);
            CreatePrimitive(parent, PrimitiveType.Sphere, "Expressive eye", eye,
                new Vector3(0.25f, 0.3f, 0.12f), eyes);
            CreatePrimitive(parent, PrimitiveType.Sphere, "Eye glint",
                eye + new Vector3(-0.045f, 0.07f, 0.075f), Vector3.one * 0.065f, shine);
        }
        Material mouthMat = MakeMaterial("BioVerse Soft Smile", Color.Lerp(body, Color.black, 0.55f), 0.25f);
        CreatePrimitive(parent, PrimitiveType.Sphere, "Small smile",
            new Vector3(0f, -0.22f, 0.62f), new Vector3(0.18f, 0.055f, 0.045f), mouthMat);
    }

    private static void AddSpike(Transform parent, Material material, Vector3 position, Vector3 scale,
        float xRotation = 0f, float yRotation = 0f)
    {
        GameObject spike = CreatePrimitive(parent, PrimitiveType.Sphere, "Cell structure detail",
            position, scale, material);
        spike.transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    private static GameObject CreatePrimitive(Transform parent, PrimitiveType type, string objectName,
        Vector3 position, Vector3 scale, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = objectName;
        item.transform.SetParent(parent);
        item.transform.localPosition = position;
        item.transform.localScale = scale;
        Renderer renderer = item.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        Collider collider = item.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return item;
    }

    private static Material MakeMaterial(string name, Color color, float smoothness)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = name;
        material.color = color;
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.08f);
        return material;
    }

    private static Color GetColor(string id)
    {
        if (id.Contains("chlorella") || id.Contains("chlamydomonas") || id.Contains("scenedesmus") || id.Contains("botryococcus")) return new Color(0.28f, 0.88f, 0.22f);
        if (id.Contains("arthrospira")) return new Color(0.08f, 0.72f, 0.76f);
        if (id.Contains("haematococcus") || id.Contains("crypthecodinium")) return new Color(0.9f, 0.2f, 0.12f);
        if (id.Contains("dunaliella") || id.Contains("isochrysis") || id.Contains("phaeodactylum")) return new Color(1f, 0.62f, 0.12f);
        if (id.Contains("nannochloropsis") || id.Contains("tetraselmis")) return new Color(0.18f, 0.68f, 0.3f);
        if (id.Contains("pavlova") || id.Contains("thraustochytrium")) return new Color(0.22f, 0.62f, 0.92f);
        if (id.Contains("euglena")) return new Color(0.25f, 0.8f, 0.4f);
        return new Color(0.3f, 0.78f, 0.55f);
    }
}