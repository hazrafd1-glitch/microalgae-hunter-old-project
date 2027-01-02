using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BioVerseLabUpgradeDefinition
{
    public string id;
    public string title;
    [TextArea(2, 4)] public string description;
    [Min(0)] public int cost = 100;
    [Min(1)] public int requiredResearchRank = 1;
    [Min(0)] public float scannerRangeBonus;
    [Min(0)] public int cultureCapacityBonus;
    [Range(0f, 1f)] public float researchRewardBonus;
    [Range(0f, 1f)] public float cultureYieldBonus;
}

[CreateAssetMenu(fileName = "BioVerseLabUpgradeCatalog", menuName = "Microalgae Hunter/BioVerse Lab Upgrade Catalog")]
public class BioVerseLabUpgradeCatalog : ScriptableObject
{
    public List<BioVerseLabUpgradeDefinition> upgrades = new List<BioVerseLabUpgradeDefinition>();
    public BioVerseLabUpgradeDefinition Find(string id)
    {
        return upgrades.Find(u => u != null && string.Equals(u.id, id, StringComparison.OrdinalIgnoreCase));
    }
}

[DisallowMultipleComponent]
public class BioVerseLabUpgradeSystem : MonoBehaviour
{
    private const string SaveKey = "MicroalgaeHunter.BioVerse.LabUpgrades.v1";
    public BioVerseLabUpgradeCatalog catalog;
    public BioVersePlayerProgression progression;
    [SerializeField] private List<string> purchasedUpgradeIds = new List<string>();

    public float ScannerRangeBonus { get; private set; }
    public int CultureCapacityBonus { get; private set; }
    public float ResearchRewardBonus { get; private set; }
    public float CultureYieldBonus { get; private set; }

    public IReadOnlyList<string> PurchasedUpgradeIds { get { return purchasedUpgradeIds; } }

    private void Awake()
    {
        if (progression == null) progression = FindFirstObjectByType<BioVersePlayerProgression>();
        Load();
        RecalculateBonuses();
    }

    public bool IsPurchased(string id)
    {
        return !string.IsNullOrEmpty(id) && purchasedUpgradeIds.Contains(id);
    }

    public bool CanPurchase(BioVerseLabUpgradeDefinition upgrade, out string reason)
    {
        reason = "";
        if (upgrade == null) { reason = "Upgrade data is missing."; return false; }
        if (IsPurchased(upgrade.id)) { reason = "Already purchased."; return false; }
        if (progression == null) { reason = "Player progression is missing."; return false; }
        if (progression.researchRank < upgrade.requiredResearchRank)
        {
            reason = "Requires Research Rank " + upgrade.requiredResearchRank + ".";
            return false;
        }
        if (progression.bioCredits < upgrade.cost)
        {
            reason = "Not enough BioCredits.";
            return false;
        }
        return true;
    }

    public bool Purchase(string id, out string message)
    {
        message = "";
        BioVerseLabUpgradeDefinition upgrade = catalog != null ? catalog.Find(id) : null;
        string reason;
        if (!CanPurchase(upgrade, out reason)) { message = reason; return false; }
        if (!progression.TrySpendBioCredits(upgrade.cost))
        {
            message = "Payment could not be completed.";
            return false;
        }

        purchasedUpgradeIds.Add(upgrade.id);
        Save();
        RecalculateBonuses();

        BioVerseMissionSystem missions = FindFirstObjectByType<BioVerseMissionSystem>();
        if (missions != null) missions.Record(BioVerseMissionObjective.UpgradeLab, upgrade.id);

        message = "Purchased " + upgrade.title + ". Lab upgrade applied.";
        return true;
    }

    private void RecalculateBonuses()
    {
        ScannerRangeBonus = 0f;
        CultureCapacityBonus = 0;
        ResearchRewardBonus = 0f;
        CultureYieldBonus = 0f;
        if (catalog == null || catalog.upgrades == null) return;

        for (int i = 0; i < catalog.upgrades.Count; i++)
        {
            BioVerseLabUpgradeDefinition upgrade = catalog.upgrades[i];
            if (upgrade == null || !IsPurchased(upgrade.id)) continue;
            ScannerRangeBonus += upgrade.scannerRangeBonus;
            CultureCapacityBonus += upgrade.cultureCapacityBonus;
            ResearchRewardBonus += upgrade.researchRewardBonus;
            CultureYieldBonus += upgrade.cultureYieldBonus;
        }
    }

    public void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(new SaveData { purchasedUpgradeIds = purchasedUpgradeIds }));
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;
        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey, ""));
            if (data != null && data.purchasedUpgradeIds != null) purchasedUpgradeIds = data.purchasedUpgradeIds;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("BioVerse lab upgrade save could not be read: " + exception.Message, this);
        }
    }

    [Serializable]
    private class SaveData
    {
        public List<string> purchasedUpgradeIds = new List<string>();
    }

    private void OnApplicationPause(bool paused) { if (paused) Save(); }
    private void OnApplicationQuit() { Save(); }
}
