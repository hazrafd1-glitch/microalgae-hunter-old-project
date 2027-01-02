using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the first large, data-driven BioVerse catalogue from the 100-species
/// expansion roster. Scientific profiles remain explicitly marked for review.
/// </summary>
public static class BioVerse100SpeciesCatalogBuilder
{
    private const string CatalogPath = "Assets/Resources/BioVerse100SpeciesCatalog.asset";

    private static readonly string[] Species =
    {
        "Chlorella vulgaris", "Chlorella sorokiniana", "Chlorella pyrenoidosa",
        "Chlorella variabilis", "Chlamydomonas reinhardtii", "Dunaliella salina",
        "Dunaliella tertiolecta", "Haematococcus pluvialis", "Scenedesmus obliquus",
        "Desmodesmus communis", "Tetradesmus dimorphus", "Monoraphidium contortum",
        "Neochloris oleoabundans", "Botryococcus braunii", "Micractinium pusillum",
        "Coelastrum microporum", "Pediastrum duplex", "Volvox carteri",
        "Eudorina elegans", "Gonium pectorale", "Tetraselmis suecica",
        "Tetraselmis chui", "Nannochloris atomus", "Oocystis submarina",
        "Ankistrodesmus falcatus", "Carteria crucifera", "Chlorococcum oleofaciens",
        "Chloroidium saccharophilum", "Parachlorella kessleri", "Micractinium conductrix",
        "Arthrospira platensis", "Arthrospira maxima", "Synechococcus elongatus",
        "Synechocystis sp. PCC 6803", "Anabaena sp. PCC 7120", "Nostoc commune",
        "Nostoc punctiforme", "Microcystis aeruginosa", "Dolichospermum flos-aquae",
        "Aphanizomenon flos-aquae", "Planktothrix agardhii", "Oscillatoria limosa",
        "Limnospira indica", "Gloeocapsa magma", "Chroococcus turgidus",
        "Phaeodactylum tricornutum", "Thalassiosira pseudonana", "Thalassiosira weissflogii",
        "Skeletonema costatum", "Chaetoceros calcitrans", "Chaetoceros muelleri",
        "Cyclotella meneghiniana", "Navicula pelliculosa", "Nitzschia palea",
        "Nitzschia closterium", "Amphora coffeaeformis", "Fragilaria crotonensis",
        "Asterionella formosa", "Pinnularia viridis", "Cymbella cymbiformis",
        "Licmophora abbreviata", "Ditylum brightwellii", "Odontella aurita",
        "Stephanodiscus hantzschii", "Melosira varians", "Nannochloropsis oceanica",
        "Nannochloropsis gaditana", "Nannochloropsis oculata", "Isochrysis galbana",
        "Pavlova lutheri", "Pavlova pinguis", "Crypthecodinium cohnii",
        "Chromera velia", "Tisochrysis lutea", "Prymnesium parvum",
        "Haptolina ericina", "Emiliania huxleyi", "Gephyrocapsa oceanica",
        "Pyramimonas parkeae", "Nephroselmis pyriformis", "Euglena gracilis",
        "Eutreptiella gymnastica", "Mesodinium rubrum", "Karenia brevis",
        "Heterosigma akashiwo", "Amphidinium carterae",
        "Alexandrium tamarense species complex", "Prorocentrum micans",
        "Prorocentrum minimum", "Lingulodinium polyedra", "Scrippsiella trochoidea",
        "Gymnodinium catenatum", "Noctiluca scintillans", "Akashiwo sanguinea",
        "Peridinium cinctum", "Porphyridium purpureum", "Rhodella violacea",
        "Galdieria sulphuraria", "Cyanidioschyzon merolae", "Dunaliella bardawil"
    };

    [MenuItem("Microalgae Hunter/BioVerse/Generate 100-Species Catalog")]
    public static void Generate()
    {
        if (Species.Length != 100)
        {
            Debug.LogError("BioVerse roster validation failed. Expected exactly 100 entries.");
            return;
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string name in Species)
        {
            if (!seen.Add(name))
            {
                Debug.LogError("Duplicate BioVerse species entry: " + name);
                return;
            }
        }

        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        BioVerseCreatureCatalog catalog = AssetDatabase.LoadAssetAtPath<BioVerseCreatureCatalog>(CatalogPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<BioVerseCreatureCatalog>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }

        Undo.RecordObject(catalog, "Generate BioVerse 100 Species Catalog");
        catalog.creatures.Clear();

        for (int i = 0; i < Species.Length; i++)
        {
            string scientificName = Species[i];
            string id = MakeId(scientificName);
            string group = GetGroup(i);
            string habitat = GetHabitat(i);
            string rarity = GetRarity(i);

            catalog.creatures.Add(new BioVerseCreatureDefinition
            {
                id = id,
                scientificName = scientificName,
                displayName = scientificName,
                group = group,
                habitat = habitat,
                researchFact = "RESEARCH REVIEW REQUIRED: add verified morphology, ecology and application information with a traceable scientific source before public release.",
                identificationNote = "Educational reference only. Do not identify a field specimen from colour or appearance alone; use appropriate microscopy and further confirmation where needed.",
                battleRole = GetGameRole(group),
                abilityName = GetGameAbility(group),
                visualDesign = "Creature design pending. Base its silhouette and structures on verified species morphology; game abilities and rarity are fictional.",
                rarity = rarity,
                strength = GetGameStrength(group),
                weakness = GetGameWeakness(group),
                signatureBehaviour = GetSignatureBehaviour(group),
                realWorldApplication = "Species- and strain-specific research applications require source verification before educational release.",
            });
        }

        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = catalog;
        EditorGUIUtility.PingObject(catalog);
        Debug.Log("BioVerse catalogue generated: " + catalog.creatures.Count +
                  " unique species IDs. Scientific profile verification and creature art remain production tasks.", catalog);
    }

    private static string MakeId(string value)
    {
        string id = value.ToLowerInvariant();
        id = id.Replace(" ", "_").Replace(".", "").Replace("-", "_");
        id = id.Replace("'", "").Replace(",", "").Replace("(", "").Replace(")", "");
        while (id.Contains("__")) id = id.Replace("__", "_");
        return id.Trim('_');
    }

    private static string GetGroup(int index)
    {
        if (index < 30) return "Green algae / Chlorophyta";
        if (index < 45) return "Cyanobacteria";
        if (index < 65) return "Diatoms / Bacillariophyta";
        if (index < 85) return "Other eukaryotic microalgae";
        return "Dinoflagellates, red algae and other lineages";
    }

    private static string GetHabitat(int index)
    {
        if (index < 30) return "Freshwater, brackish or marine; verify species-specific ecology.";
        if (index < 45) return "Freshwater, marine or specialised systems; verify species-specific ecology.";
        if (index < 65) return "Primarily aquatic planktonic or benthic habitats; verify species-specific ecology.";
        if (index < 85) return "Marine, brackish or freshwater depending on lineage; verify species-specific ecology.";
        return "Aquatic habitats vary widely; verify species-specific ecology and bloom/toxin risks.";
    }

    private static string GetGameStrength(string group)
    {
        if (group.Contains("Diatoms")) return "Armoured precision archetype (gameplay trait inspired by silica frustule forms).";
        if (group.Contains("Cyanobacteria")) return "Formation and sustained-support archetype.";
        if (group.Contains("Green algae")) return "Adaptable growth and recovery archetype.";
        return "Specialist mobility and energy archetype.";
    }

    private static string GetGameWeakness(string group)
    {
        if (group.Contains("Diatoms")) return "Lower mobility in the game balance model.";
        if (group.Contains("Cyanobacteria")) return "Less effective at sudden burst damage in the game balance model.";
        if (group.Contains("Green algae")) return "Moderate peak damage in the game balance model.";
        return "Lower durability in the game balance model.";
    }

    private static string GetSignatureBehaviour(string group)
    {
        if (group.Contains("Diatoms")) return "Displays a patterned shell-like silhouette; final animation must follow species morphology references.";
        if (group.Contains("Cyanobacteria")) return "May use a coordinated formation idle in the fictional companion presentation.";
        if (group.Contains("Green algae")) return "Uses a gentle pulse and growth-themed idle; exact shape remains species-specific.";
        return "Uses a specialist movement or light response only where the real taxon supports the inspiration.";
    }

    private static string GetGameRole(string group)
    {
        if (group.Contains("Diatoms")) return "Precision Defender (fictional)";
        if (group.Contains("Cyanobacteria")) return "Formation Support (fictional)";
        if (group.Contains("Green algae")) return "Adaptive Support (fictional)";
        return "Specialist Controller (fictional)";
    }

    private static string GetGameAbility(string group)
    {
        if (group.Contains("Diatoms")) return "Frustule Guard (fictional)";
        if (group.Contains("Cyanobacteria")) return "Colony Rhythm (fictional)";
        if (group.Contains("Green algae")) return "Adaptive Bloom (fictional)";
        return "Specialist Pulse (fictional)";
    }

    private static string GetRarity(int index)
    {
        // Fictional game tiers only; never imply scientific rarity or conservation status.
        if (index % 20 == 19) return "Legendary";
        if (index % 7 == 6) return "Epic";
        if (index % 3 == 2) return "Rare";
        return "Common";
    }
}
