using System;
using System.Collections.Generic;
using UnityEngine;

public enum BioVerseMissionObjective
{
    ExploreZone,
    ScanSample,
    CollectCreature,
    WinBattle,
    UpgradeLab,
    CultivateHarvest
}

[Serializable]
public class BioVerseMissionDefinition
{
    public string id;
    public string title;
    [TextArea(2, 4)] public string description;
    public BioVerseMissionObjective objective;
    public string targetId;
    [Min(1)] public int requiredAmount = 1;
    [Min(0)] public int researchXPReward = 100;
    [Min(0)] public int bioCreditsReward = 50;
}

[CreateAssetMenu(fileName = "BioVerseMissionCatalog", menuName = "Microalgae Hunter/BioVerse Mission Catalog")]
public class BioVerseMissionCatalog : ScriptableObject
{
    public List<BioVerseMissionDefinition> missions = new List<BioVerseMissionDefinition>();

    public BioVerseMissionDefinition Find(string missionId)
    {
        return missions.Find(m => m != null && string.Equals(m.id, missionId, StringComparison.OrdinalIgnoreCase));
    }
}

[Serializable]
public class BioVerseMissionProgress
{
    public string missionId;
    public int currentAmount;
    public bool claimed;
}

/// <summary>
/// Persistent, data-driven research mission tracker.
/// Gameplay systems call Record(objective, targetId, amount) when an objective occurs.
/// </summary>
[DisallowMultipleComponent]
public class BioVerseMissionSystem : MonoBehaviour
{
    private const string SaveKey = "MicroalgaeHunter.BioVerse.Missions.v1";
    public BioVerseMissionCatalog catalog;
    public BioVersePlayerProgression progression;
    [SerializeField] private List<BioVerseMissionProgress> progress = new List<BioVerseMissionProgress>();

    public IReadOnlyList<BioVerseMissionProgress> Progress { get { return progress; } }

    private void Awake()
    {
        if (progression == null) progression = FindFirstObjectByType<BioVersePlayerProgression>();
        Load();
        EnsureEntries();
    }

    public void Record(BioVerseMissionObjective objective, string targetId = "", int amount = 1)
    {
        if (catalog == null || catalog.missions == null || amount <= 0) return;
        EnsureEntries();
        for (int i = 0; i < catalog.missions.Count; i++)
        {
            BioVerseMissionDefinition mission = catalog.missions[i];
            if (mission == null || mission.objective != objective) continue;
            if (!string.IsNullOrEmpty(mission.targetId) &&
                !string.Equals(mission.targetId, targetId, StringComparison.OrdinalIgnoreCase)) continue;

            BioVerseMissionProgress entry = FindProgress(mission.id);
            if (entry == null || entry.claimed) continue;
            entry.currentAmount = Mathf.Min(Mathf.Max(1, mission.requiredAmount), entry.currentAmount + amount);
        }
        Save();
    }

    public bool IsComplete(BioVerseMissionDefinition mission)
    {
        BioVerseMissionProgress entry = mission != null ? FindProgress(mission.id) : null;
        return mission != null && entry != null && entry.currentAmount >= Mathf.Max(1, mission.requiredAmount);
    }

    public bool IsClaimed(string missionId)
    {
        BioVerseMissionProgress entry = FindProgress(missionId);
        return entry != null && entry.claimed;
    }

    public bool Claim(string missionId, out string message)
    {
        message = "";
        BioVerseMissionDefinition mission = catalog != null ? catalog.Find(missionId) : null;
        BioVerseMissionProgress entry = FindProgress(missionId);
        if (mission == null || entry == null)
        {
            message = "Mission data not found.";
            return false;
        }
        if (entry.claimed)
        {
            message = "This mission reward has already been claimed.";
            return false;
        }
        if (!IsComplete(mission))
        {
            message = "Complete the mission objective before claiming its reward.";
            return false;
        }
        if (progression == null) progression = FindFirstObjectByType<BioVersePlayerProgression>();
        if (progression == null)
        {
            message = "Player progression component is missing.";
            return false;
        }

        BioVerseLabUpgradeSystem upgrades = FindFirstObjectByType<BioVerseLabUpgradeSystem>();
        float researchBonus = upgrades != null ? upgrades.ResearchRewardBonus : 0f;
        int awardedXP = Mathf.RoundToInt(mission.researchXPReward * (1f + researchBonus));

        entry.claimed = true;
        progression.Award(awardedXP, mission.bioCreditsReward);
        Save();
        message = "Reward claimed: +" + awardedXP + " Research XP and +" +
            mission.bioCreditsReward + " BioCredits.";
        return true;
    }

    private void EnsureEntries()
    {
        if (catalog == null || catalog.missions == null) return;
        if (progress == null) progress = new List<BioVerseMissionProgress>();
        for (int i = 0; i < catalog.missions.Count; i++)
        {
            BioVerseMissionDefinition mission = catalog.missions[i];
            if (mission == null || string.IsNullOrEmpty(mission.id) || FindProgress(mission.id) != null) continue;
            progress.Add(new BioVerseMissionProgress { missionId = mission.id });
        }
    }

    private BioVerseMissionProgress FindProgress(string missionId)
    {
        if (string.IsNullOrEmpty(missionId) || progress == null) return null;
        return progress.Find(p => p != null && string.Equals(p.missionId, missionId, StringComparison.OrdinalIgnoreCase));
    }

    public void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(new SaveData { progress = progress }));
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;
        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey, ""));
            if (data != null && data.progress != null) progress = data.progress;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("BioVerse mission save could not be read: " + exception.Message, this);
        }
    }

    [Serializable]
    private class SaveData
    {
        public List<BioVerseMissionProgress> progress = new List<BioVerseMissionProgress>();
    }

    private void OnApplicationPause(bool paused) { if (paused) Save(); }
    private void OnApplicationQuit() { Save(); }
}
