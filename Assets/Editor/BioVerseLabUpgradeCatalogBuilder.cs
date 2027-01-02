#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class BioVerseLabUpgradeCatalogBuilder
{
    [MenuItem("Microalgae Hunter/BioVerse/Generate Starter Lab Upgrades")]
    public static void Generate()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        const string assetPath = "Assets/Resources/BioVerseLabUpgradeCatalog.asset";
        BioVerseLabUpgradeCatalog catalog = AssetDatabase.LoadAssetAtPath<BioVerseLabUpgradeCatalog>(assetPath);
        if (catalog == null)
        {
            catalog = ScriptableObject.CreateInstance<BioVerseLabUpgradeCatalog>();
            AssetDatabase.CreateAsset(catalog, assetPath);
        }

        catalog.upgrades.Clear();
        Add(catalog, "scanner_optics", "Optical Scanner Array", "Extend the effective scan radius for field discovery.", 120, 1, 4f, 0, 0f, 0f);
        Add(catalog, "culture_racks", "Modular Culture Racks", "Increase the lab's supported culture capacity.", 180, 1, 0f, 4, 0f, 0f);
        Add(catalog, "research_archive", "Digital Research Archive", "Increase Research XP rewards from claimed missions.", 250, 2, 0f, 0, 0.10f, 0f);
        Add(catalog, "photobioreactor", "Pilot Photobioreactor", "Increase the culture yield modifier for future cultivation integration.", 350, 3, 0f, 8, 0f, 0.15f);
        Add(catalog, "advanced_microscope", "Advanced Imaging Microscope", "Further extend field scanning range.", 420, 4, 6f, 0, 0f, 0f);
        Add(catalog, "automated_lab", "Automated Lab Workflow", "Improve mission research rewards and culture yield.", 600, 6, 0f, 12, 0.15f, 0.20f);

        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = catalog;
        EditorGUIUtility.PingObject(catalog);
        Debug.Log("BioVerse: generated six starter lab upgrades at " + assetPath);
    }

    private static void Add(BioVerseLabUpgradeCatalog catalog, string id, string title, string description,
        int cost, int rank, float scanner, int capacity, float research, float yield)
    {
        catalog.upgrades.Add(new BioVerseLabUpgradeDefinition
        {
            id = id,
            title = title,
            description = description,
            cost = cost,
            requiredResearchRank = rank,
            scannerRangeBonus = scanner,
            cultureCapacityBonus = capacity,
            researchRewardBonus = research,
            cultureYieldBonus = yield
        });
    }
}
#endif
