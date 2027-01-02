#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class BioVerseMissionCatalogBuilder
{
    [MenuItem("Microalgae Hunter/BioVerse/Generate Starter Research Missions")]
    public static void Generate()
    {
        const string folder = "Assets/Resources";
        if (!AssetDatabase.IsValidFolder(folder))
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");
        }

        const string assetPath = "Assets/Resources/BioVerseMissionCatalog.asset";
        BioVerseMissionCatalog catalog = AssetDatabase.LoadAssetAtPath<BioVerseMissionCatalog>(assetPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<BioVerseMissionCatalog>();
            AssetDatabase.CreateAsset(catalog, assetPath);
        }

        catalog.missions.Clear();
        Add(catalog, "first_field_scan", "First Contact", "Scan your first environmental sample.", BioVerseMissionObjective.ScanSample, 1, 100, 40);
        Add(catalog, "collect_three", "Build Your Collection", "Collect three microalgae-inspired creatures.", BioVerseMissionObjective.CollectCreature, 3, 180, 80);
        Add(catalog, "first_bioduel", "Bio-Duel Initiate", "Win your first Bio-Duel.", BioVerseMissionObjective.WinBattle, 1, 150, 75);
        Add(catalog, "win_three_duels", "Tactical Researcher", "Win three Bio-Duels.", BioVerseMissionObjective.WinBattle, 3, 300, 150);
        Add(catalog, "explore_three_zones", "Island Survey", "Explore three different survey zones.", BioVerseMissionObjective.ExploreZone, 3, 180, 90);
        Add(catalog, "upgrade_lab_once", "Research Facility", "Complete your first laboratory upgrade.", BioVerseMissionObjective.UpgradeLab, 1, 200, 100);
        Add(catalog, "harvest_two_cultures", "Culture Technician", "Harvest two successful culture batches.", BioVerseMissionObjective.CultivateHarvest, 2, 220, 110);
        Add(catalog, "scan_five_samples", "Field Specialist", "Scan five environmental samples.", BioVerseMissionObjective.ScanSample, 5, 350, 175);

        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = catalog;
        EditorGUIUtility.PingObject(catalog);
        Debug.Log("BioVerse: generated 8 starter research missions at " + assetPath);
    }

    private static void Add(BioVerseMissionCatalog catalog, string id, string title, string description,
        BioVerseMissionObjective objective, int required, int xp, int credits)
    {
        catalog.missions.Add(new BioVerseMissionDefinition
        {
            id = id,
            title = title,
            description = description,
            objective = objective,
            targetId = "",
            requiredAmount = required,
            researchXPReward = xp,
            bioCreditsReward = credits
        });
    }
}
#endif
