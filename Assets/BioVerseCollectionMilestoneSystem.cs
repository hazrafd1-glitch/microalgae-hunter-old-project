using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Permanent one-time collection milestones based on distinct catalogue species.</summary>
[DisallowMultipleComponent]
public class BioVerseCollectionMilestoneSystem : MonoBehaviour
{
    [Serializable]
    public class Milestone
    {
        public int uniqueSpeciesRequired;
        public string title;
        public string rewardDescription;
        public int researchCreditReward;
        public int decorationReward;
    }

    [SerializeField] private BioVerseCreatureCollection collection;
    [SerializeField] private BioVerseIslandCareSystem island;
    [SerializeField] private List<Milestone> milestones = new List<Milestone>
    {
        new Milestone { uniqueSpeciesRequired = 5, title = "Curious Collector", rewardDescription = "Starter habitat decoration", researchCreditReward = 50, decorationReward = 1 },
        new Milestone { uniqueSpeciesRequired = 10, title = "Field Observer", rewardDescription = "Research credits and island decoration", researchCreditReward = 100, decorationReward = 1 },
        new Milestone { uniqueSpeciesRequired = 20, title = "Microalgae Researcher", rewardDescription = "Expanded habitat funding", researchCreditReward = 200, decorationReward = 2 },
        new Milestone { uniqueSpeciesRequired = 30, title = "Culture Specialist", rewardDescription = "Advanced laboratory funding", researchCreditReward = 300, decorationReward = 2 },
        new Milestone { uniqueSpeciesRequired = 50, title = "Biodiversity Guardian", rewardDescription = "Sanctuary showcase rewards", researchCreditReward = 500, decorationReward = 3 },
        new Milestone { uniqueSpeciesRequired = 75, title = "Principal Explorer", rewardDescription = "Rare island showcase decorations", researchCreditReward = 750, decorationReward = 4 },
        new Milestone { uniqueSpeciesRequired = 100, title = "BioVerse Master", rewardDescription = "Grand Sanctuary project funding", researchCreditReward = 1500, decorationReward = 10 }
    };

    private const string SavePrefix = "BioVerse.MilestoneClaimed.v1.";
    public event Action<Milestone> OnMilestoneClaimed;

    private void Awake()
    {
        if (collection == null) collection = FindFirstObjectByType<BioVerseCreatureCollection>();
        if (island == null) island = FindFirstObjectByType<BioVerseIslandCareSystem>();
    }
    private void Start() { CheckMilestones(); }

    public void CheckMilestones()
    {
        if (collection == null || island == null) return;
        int uniqueCount = collection.CountUniqueSpecies();
        for (int i = 0; i < milestones.Count; i++)
        {
            Milestone milestone = milestones[i];
            if (milestone == null || uniqueCount < milestone.uniqueSpeciesRequired) continue;
            string key = SavePrefix + milestone.uniqueSpeciesRequired;
            if (PlayerPrefs.GetInt(key, 0) == 1) continue;
            PlayerPrefs.SetInt(key, 1);
            island.AwardResearchCredits(milestone.researchCreditReward);
            for (int d = 0; d < milestone.decorationReward; d++) island.AddDecoration(0);
            PlayerPrefs.Save();
            OnMilestoneClaimed?.Invoke(milestone);
            Debug.Log("BioVerse milestone unlocked: " + milestone.title + " — " + milestone.rewardDescription, this);
        }
    }
    public IReadOnlyList<Milestone> Milestones { get { return milestones; } }
}
