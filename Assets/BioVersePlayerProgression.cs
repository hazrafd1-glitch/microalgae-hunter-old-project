using System;
using UnityEngine;

/// <summary>Persistent player research progression and non-premium BioCredits prototype.</summary>
[DisallowMultipleComponent]
public class BioVersePlayerProgression : MonoBehaviour
{
    private const string SaveKey = "MicroalgaeHunter.BioVerse.PlayerProgression.v1";
    public int researchXP;
    public int bioCredits;
    public int researchRank = 1;

    public int XPToNextRank
    {
        get { return researchRank >= 100 ? 0 : researchRank * 250; }
    }

    public float RankProgress
    {
        get { return researchRank >= 100 ? 1f : Mathf.Clamp01((float)researchXP / Mathf.Max(1, XPToNextRank)); }
    }

    [Serializable]
    private class SaveData
    {
        public int researchXP;
        public int bioCredits;
        public int researchRank = 1;
    }

    private void Awake() { Load(); }

    public void Award(int xp, int credits)
    {
        researchXP = Mathf.Max(0, researchXP + Mathf.Max(0, xp));
        bioCredits = Mathf.Max(0, bioCredits + Mathf.Max(0, credits));
        while (researchRank < 100 && researchXP >= researchRank * 250)
        {
            researchXP -= researchRank * 250;
            researchRank++;
        }
        Save();
    }

    public bool TrySpendBioCredits(int amount)
    {
        if (amount < 0 || bioCredits < amount) return false;
        bioCredits -= amount;
        Save();
        return true;
    }

    public void Save()
    {
        var data = new SaveData { researchXP = researchXP, bioCredits = bioCredits, researchRank = researchRank };
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;
        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey, ""));
            if (data == null) return;
            researchXP = Mathf.Max(0, data.researchXP);
            bioCredits = Mathf.Max(0, data.bioCredits);
            researchRank = Mathf.Clamp(data.researchRank, 1, 100);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("BioVerse progression save could not be read: " + exception.Message, this);
        }
    }

    private void OnApplicationPause(bool paused) { if (paused) Save(); }
    private void OnApplicationQuit() { Save(); }
}
