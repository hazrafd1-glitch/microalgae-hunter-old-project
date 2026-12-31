using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BioVerseCreatureSetup
{
    private const string Folder = "Assets/BioVerse";
    private const string DataFolder = "Assets/BioVerse/Data";
    private const string CatalogPath = DataFolder + "/BioVerseCreatureCatalog.asset";

    [MenuItem("Microalgae Hunter/BioVerse/1. Create Creature Catalog + Collection Manager")]
    public static void CreateCatalogAndManager()
    {
        EnsureFolder("Assets", "BioVerse");
        EnsureFolder(Folder, "Data");
        BioVerseCreatureCatalog catalog = AssetDatabase.LoadAssetAtPath<BioVerseCreatureCatalog>(CatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<BioVerseCreatureCatalog>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }
        if (catalog.creatures == null || catalog.creatures.Count == 0)
        {
            catalog.creatures = CreateStarterRoster();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
        }

        BioVerseCreatureCollection manager = Object.FindFirstObjectByType<BioVerseCreatureCollection>();
        if (manager == null)
        {
            GameObject host = new GameObject("BioVerse Creature Collection");
            Undo.RegisterCreatedObjectUndo(host, "Create BioVerse Creature Collection");
            manager = Undo.AddComponent<BioVerseCreatureCollection>(host);
        }
        Undo.RecordObject(manager, "Assign BioVerse Creature Catalog");
        manager.catalog = catalog;
        BioVerseCollectionTerminal terminal = manager.GetComponent<BioVerseCollectionTerminal>();
        if (terminal == null)
            terminal = Undo.AddComponent<BioVerseCollectionTerminal>(manager.gameObject);
        Undo.RecordObject(terminal, "Assign BioVerse Collection Terminal");
        terminal.collection = manager;
        EditorUtility.SetDirty(terminal);
        EditorUtility.SetDirty(manager);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeObject = manager.gameObject;
        EditorGUIUtility.PingObject(catalog);
        EditorUtility.DisplayDialog("BioVerse Creature System Ready",
            "Creature catalog and collection manager are ready.\nRoster entries: " +
            catalog.creatures.Count + "\nNo existing scene objects or scripts were deleted.", "OK");
    }

    [MenuItem("Microalgae Hunter/BioVerse/2. Grant Starter Creature Trio")]
    public static void GrantStarterTrio()
    {
        BioVerseCreatureCollection manager = Object.FindFirstObjectByType<BioVerseCreatureCollection>();
        if (manager == null || manager.catalog == null)
        {
            EditorUtility.DisplayDialog("Creature System Not Ready",
                "Run the catalog and manager setup command first.", "OK");
            return;
        }
        if (manager.OwnedCreatures.Count > 0)
        {
            EditorUtility.DisplayDialog("Starter Creatures Already Granted",
                "The collection already contains creatures. No duplicates were added.", "OK");
            return;
        }
        manager.AddCreature("chlorella-vulgaris");
        manager.AddCreature("arthrospira-platensis");
        manager.AddCreature("haematococcus-pluvialis");
        EditorUtility.DisplayDialog("Starter Trio Added",
            "Three starter creatures were added to the local save. Import the Meshy models to replace their preview visuals later.", "OK");
    }

    [MenuItem("Microalgae Hunter/BioVerse/3. Sync 12 Starter Creature Profiles (Preserve Collection)")]
    public static void SyncStarterRoster()
    {
        BioVerseCreatureCatalog catalog = AssetDatabase.LoadAssetAtPath<BioVerseCreatureCatalog>(CatalogPath);
        if (catalog == null)
        {
            EditorUtility.DisplayDialog("Catalog Not Found",
                "Run '1. Create Creature Catalog + Collection Manager' first.", "OK");
            return;
        }

        if (catalog.creatures == null)
            catalog.creatures = new System.Collections.Generic.List<BioVerseCreatureDefinition>();

        System.Collections.Generic.List<BioVerseCreatureDefinition> defaults = CreateStarterRoster();
        int added = 0;
        int updated = 0;
        foreach (BioVerseCreatureDefinition source in defaults)
        {
            BioVerseCreatureDefinition target = catalog.Find(source.id);
            if (target == null)
            {
                catalog.creatures.Add(source);
                added++;
            }
            else
            {
                target.scientificName = source.scientificName;
                target.displayName = source.displayName;
                target.group = source.group;
                target.habitat = source.habitat;
                target.researchFact = source.researchFact;
                target.identificationNote = source.identificationNote;
                target.battleRole = source.battleRole;
                target.abilityName = source.abilityName;
                target.visualDesign = source.visualDesign;
                target.rarity = source.rarity;
                updated++;
            }
        }

        BioVerseCreatureCollection manager = Object.FindFirstObjectByType<BioVerseCreatureCollection>();
        if (manager == null)
        {
            GameObject host = new GameObject("BioVerse Creature Collection");
            Undo.RegisterCreatedObjectUndo(host, "Create BioVerse Creature Collection");
            manager = Undo.AddComponent<BioVerseCreatureCollection>(host);
        }
        Undo.RecordObject(manager, "Assign Synced BioVerse Catalog");
        manager.catalog = catalog;

        BioVerseCollectionTerminal terminal = manager.GetComponent<BioVerseCollectionTerminal>();
        if (terminal == null)
            terminal = Undo.AddComponent<BioVerseCollectionTerminal>(manager.gameObject);
        terminal.collection = manager;

        EditorUtility.SetDirty(catalog);
        EditorUtility.SetDirty(manager);
        EditorUtility.SetDirty(terminal);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeObject = catalog;
        EditorGUIUtility.PingObject(catalog);

        EditorUtility.DisplayDialog("BioVerse Roster Synced",
            "12 starter profiles are now present. Added: " + added + ", updated: " + updated +
            ". Your owned creature collection and saved progress were preserved.", "OK");
    }

    [MenuItem("Microalgae Hunter/BioVerse/6. Enable Field Scan & Collection")]
    public static void EnableFieldScanAndCollection()
    {
        const string rootName = "BioVerse 12 Creature Showcase";
        const string catalogPath = "Assets/BioVerse/Data/BioVerseCreatureCatalog.asset";

        GameObject root = GameObject.Find(rootName);
        BioVerseCreatureCatalog catalog = AssetDatabase.LoadAssetAtPath<BioVerseCreatureCatalog>(catalogPath);
        if (root == null || catalog == null)
        {
            EditorUtility.DisplayDialog("BioVerse Setup Needed",
                "The creature showcase or catalog is missing. Keep your current scene and check that the 12 Creature Visual Showcase has been built.", "OK");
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
            configured++;
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Field Scan Enabled",
            "Field scan is configured on " + configured + " creature previews. Approach a preview and press E or use the SCAN & COLLECT button.", "Great");
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, child);
    }

    private static BioVerseCreatureDefinition Make(string id, string scientificName, string displayName,
        string group, string habitat, string fact, string caution, string role, string ability,
        string visual, string rarity)
    {
        return new BioVerseCreatureDefinition
        {
            id = id, scientificName = scientificName, displayName = displayName, group = group,
            habitat = habitat, researchFact = fact, identificationNote = caution,
            battleRole = role, abilityName = ability, visualDesign = visual, rarity = rarity
        };
    }

    private static System.Collections.Generic.List<BioVerseCreatureDefinition> CreateStarterRoster()
    {
        return new System.Collections.Generic.List<BioVerseCreatureDefinition>
        {
            Make("chlorella-vulgaris", "Chlorella vulgaris", "Chloro", "Green microalga",
                "Freshwater; also cultivated in controlled systems.",
                "A unicellular green microalga studied for biomass and nutrient-recovery applications.",
                "A green spherical appearance alone cannot confirm species identity.",
                "Support", "Cellular Renewal",
                "Emerald spherical body, translucent layered cell envelope, bright green internal structures and a gentle floating motion.", "Common"),
            Make("arthrospira-platensis", "Arthrospira platensis", "Spira", "Filamentous cyanobacterium",
                "Often cultivated in controlled saline and alkaline systems.",
                "A filamentous cyanobacterium studied for protein-rich biomass and C-phycocyanin.",
                "Spirulina is a common name used for Arthrospira products; culture identity and quality matter.",
                "Support / Control", "Phycocyanin Pulse",
                "One continuous coiled ribbon-like filament, deep teal and cyan bands, soft bioluminescent edges and flowing spiral silhouette.", "Common"),
            Make("haematococcus-pluvialis", "Haematococcus pluvialis", "Hema", "Green microalga",
                "Freshwater; studied in controlled two-stage cultivation.",
                "Can accumulate the red carotenoid astaxanthin under particular stress conditions.",
                "Red colour alone is not enough to identify this species.",
                "Defender", "Astaxanthin Guard",
                "Rounded armored cell creature with emerald-to-coral pigment accents, jewel-like granules and a sturdy silhouette.", "Rare"),
            Make("dunaliella-salina", "Dunaliella salina", "Duna", "Green microalga",
                "Saline and hypersaline waters.",
                "A well-known research source of beta-carotene pigments.",
                "Pigment colour varies with strain and cultivation conditions.",
                "Agile / Adaptation", "Saltwind Dash",
                "Streamlined golden-orange oval swimmer with two delicate flagella and luminous amber pigment gradients.", "Rare"),
            Make("nannochloropsis-oceanica", "Nannochloropsis oceanica", "Nanno", "Eustigmatophyte microalga",
                "Marine and brackish cultivation systems, depending on strain.",
                "Studied for EPA and as an aquaculture feed ingredient.",
                "Nutrient composition varies with strain and growth conditions.",
                "Ranged / Precision", "Oceanic Ray",
                "Pearl-like emerald cell with layered micro-texture and a bright internal core.", "Uncommon"),
            Make("phaeodactylum-tricornutum", "Phaeodactylum tricornutum", "Phaeo", "Diatom",
                "Marine; widely used as a model diatom.",
                "A model diatom studied for EPA and fucoxanthin.",
                "It can occur in multiple cell shapes; shape alone is not conclusive.",
                "Tactician", "Golden Frustule",
                "Three-pointed glassy golden diatom-inspired body with fine silica-like geometric details.", "Rare"),
            Make("chlamydomonas-reinhardtii", "Chlamydomonas reinhardtii", "Chlamy", "Green microalga",
                "Freshwater and laboratory culture systems.",
                "A model organism for photosynthesis, flagella and cell biology research.",
                "Laboratory strains and wild isolates may differ.",
                "Scout", "Flagella Flick",
                "Expressive round green cell with two long fine flagella and a nimble silhouette.", "Common"),
            Make("euglena-gracilis", "Euglena gracilis", "Eugie", "Euglenid",
                "Freshwater and nutrient-rich aquatic environments.",
                "A model euglenid studied for flexible metabolism and paramylon storage.",
                "Euglena is a distinct eukaryotic lineage, not a green alga in the strict taxonomic sense.",
                "Trickster / Utility", "Flexible Form",
                "Soft leaf-shaped emerald swimmer with a red eyespot accent and one fine flagellum.", "Uncommon"),
            Make("tetraselmis-suecica", "Tetraselmis suecica", "Tetra", "Green microalga",
                "Marine and brackish culture systems.",
                "A motile green microalga researched in aquaculture feed and biotechnology.",
                "Culture performance depends on strain and cultivation conditions.",
                "Balanced", "Fourfold Current",
                "Compact four-lobed green cell with four fine flagella and a balanced star-like silhouette.", "Uncommon"),
            Make("isochrysis-galbana", "Isochrysis galbana", "Iso", "Haptophyte",
                "Marine culture systems.",
                "Studied as a feed microalga in aquaculture, including bivalve hatcheries.",
                "Nutritional value depends on strain and culture conditions.",
                "Support / Energy", "Golden Reserve",
                "Soft golden teardrop swimmer with subtle iridescence and two fine flagella.", "Uncommon"),
            Make("skeletonema-costatum", "Skeletonema costatum", "Skelly", "Diatom",
                "Marine and coastal waters.",
                "A chain-forming centric diatom studied in marine ecology and aquaculture.",
                "Species-level identification within Skeletonema can require detailed methods.",
                "Formation / Teamwork", "Chain Link",
                "A short chain of connected amber glass discs with fine silica-like ribs.", "Rare"),
            Make("thraustochytrium-sp", "Thraustochytrium sp.", "Thrausti", "Marine protist",
                "Marine environments; some species are cultivated in biotechnology.",
                "Some thraustochytrids are studied as sources of long-chain omega-3 oils.",
                "This is a genus-level entry, not a confirmed species identification.",
                "Specialist", "Lipid Reserve",
                "Deep ocean-blue rounded protist with pearlescent lipid droplets and soft flowing appendages.", "Epic")
        };
    }
}
