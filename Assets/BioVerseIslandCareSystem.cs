using System;
using UnityEngine;

/// <summary>
/// Persistent player-owned island care loop. Values are game systems, not real
/// environmental measurements. Real water testing remains a separate activity.
/// </summary>
[DisallowMultipleComponent]
public class BioVerseIslandCareSystem : MonoBehaviour
{
    private const string SaveKey = "BioVerse.IslandCare.v1";

    [Serializable]
    public class IslandState
    {
        [Range(0,100)] public int waterQuality = 75;
        [Range(0,100)] public int biodiversity = 35;
        [Range(0,100)] public int cleanliness = 70;
        [Range(0,100)] public int energy = 60;
        public int researchCredits;
        public int decorationCount;
        public int habitatUpgradeLevel;
        public int labUpgradeLevel;
        public int restorationProjectsCompleted;
    }

    [SerializeField] private IslandState state = new IslandState();
    public IslandState State { get { return state; } }
    public event Action OnIslandStateChanged;

    private void Awake() { Load(); }

    public bool RestoreWater(int cost)
    {
        if (!Spend(cost)) return false;
        state.waterQuality = Mathf.Clamp(state.waterQuality + 12, 0, 100);
        state.cleanliness = Mathf.Clamp(state.cleanliness + 5, 0, 100);
        state.restorationProjectsCompleted++;
        Changed();
        return true;
    }

    public bool PlantNativeVegetation(int cost)
    {
        if (!Spend(cost)) return false;
        state.biodiversity = Mathf.Clamp(state.biodiversity + 8, 0, 100);
        state.cleanliness = Mathf.Clamp(state.cleanliness + 3, 0, 100);
        Changed();
        return true;
    }

    public bool CleanShoreline(int cost)
    {
        if (!Spend(cost)) return false;
        state.cleanliness = Mathf.Clamp(state.cleanliness + 15, 0, 100);
        state.waterQuality = Mathf.Clamp(state.waterQuality + 4, 0, 100);
        Changed();
        return true;
    }

    public bool InstallRenewableEnergy(int cost)
    {
        if (!Spend(cost)) return false;
        state.energy = Mathf.Clamp(state.energy + 15, 0, 100);
        Changed();
        return true;
    }

    public bool AddDecoration(int cost)
    {
        if (!Spend(cost)) return false;
        state.decorationCount++;
        Changed();
        return true;
    }

    public bool UpgradeHabitat(int cost)
    {
        if (!Spend(cost)) return false;
        state.habitatUpgradeLevel++;
        state.biodiversity = Mathf.Clamp(state.biodiversity + 5, 0, 100);
        Changed();
        return true;
    }

    public bool UpgradeLaboratory(int cost)
    {
        if (!Spend(cost)) return false;
        state.labUpgradeLevel++;
        Changed();
        return true;
    }

    public bool TrySpendResearchCredits(int amount)
    {
        if (amount < 0 || state.researchCredits < amount) return false;
        state.researchCredits -= amount;
        Changed();
        return true;
    }

    public void AwardResearchCredits(int amount)
    {
        if (amount <= 0) return;
        state.researchCredits += amount;
        Changed();
    }

    private bool Spend(int cost)
    {
        if (cost < 0 || state.researchCredits < cost) return false;
        state.researchCredits -= cost;
        return true;
    }

    private void Changed()
    {
        Save();
        OnIslandStateChanged?.Invoke();
    }

    public void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(state));
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;
        try
        {
            IslandState loaded = JsonUtility.FromJson<IslandState>(PlayerPrefs.GetString(SaveKey));
            if (loaded != null) state = loaded;
        }
        catch (Exception e) { Debug.LogWarning("BioVerse island save could not be loaded: " + e.Message, this); }
    }

    private void OnApplicationPause(bool paused) { if (paused) Save(); }
    private void OnApplicationQuit() { Save(); }
}
