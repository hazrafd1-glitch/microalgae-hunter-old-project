using UnityEngine;

/// <summary>In-game companion roster and care panel. Attach beside BioVerseCreatureCollection.</summary>
[DisallowMultipleComponent]
public class BioVerseCompanionPanel : MonoBehaviour
{
    [SerializeField] private BioVerseCreatureCollection collection;
    private bool isOpen;
    private Vector2 scroll;
    private CursorLockMode previousLock;
    private bool previousVisible;

    private void Awake()
    {
        if (collection == null) collection = GetComponent<BioVerseCreatureCollection>();
        if (collection == null) collection = FindFirstObjectByType<BioVerseCreatureCollection>();
    }

    private void OnGUI()
    {
        if (collection == null) return;
        GUI.depth = 20;
        if (GUI.Button(new Rect(14, 14, 174, 34), isOpen ? "CLOSE COMPANIONS [PANEL]" : "COMPANIONS  [" + collection.OwnedCreatures.Count + "]"))
        {
            if (!isOpen)
            {
                previousLock = Cursor.lockState;
                previousVisible = Cursor.visible;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                isOpen = true;
            }
            else ClosePanel();
        }

        if (!isOpen) return;
        float w = Mathf.Min(520f, Screen.width - 28f);
        float h = Mathf.Min(590f, Screen.height - 70f);
        Rect panel = new Rect(14f, 58f, w, h);
        GUI.Box(panel, GUIContent.none);
        GUILayout.BeginArea(new Rect(panel.x + 12f, panel.y + 10f, panel.width - 24f, panel.height - 20f));
        GUILayout.Label("YOUR BIOVERSE COMPANIONS");
        GUILayout.Label("Each individual has its own name, bond, personality and growth.");
        GUILayout.Label("Owned individuals: " + collection.OwnedCreatures.Count + "   |   Distinct species: " + collection.CountUniqueSpecies());
        scroll = GUILayout.BeginScrollView(scroll);
        for (int i = 0; i < collection.OwnedCreatures.Count; i++)
        {
            BioVerseOwnedCreature owned = collection.OwnedCreatures[i];
            if (owned == null) continue;
            BioVerseCreatureDefinition species;
            if (!collection.TryGetDefinition(owned.speciesId, out species)) continue;
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label((string.IsNullOrEmpty(owned.companionName) ? "Unnamed Companion" : owned.companionName) + "  |  " + species.scientificName);
            GUILayout.Label("Lv " + owned.level + "   Bond " + owned.bond + "/100   Potential " + owned.potential + "/5");
            GUILayout.Label("Temperament: " + owned.temperament + "   Trait: " + owned.individualTrait);
            GUILayout.Label("Vitality " + owned.vitality + "   Nutrition " + owned.nutrition + "   Culture " + owned.cultureCondition);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("CARE + BOND")) collection.CareCreature(owned.instanceId, 15, 12, 8);
            if (GUILayout.Button("TRAIN +25 XP")) collection.AddExperience(owned.instanceId, 25);
            if (GUILayout.Button("BOND +5")) collection.AddBond(owned.instanceId, 5);
            GUILayout.EndHorizontal();
            if (!string.IsNullOrEmpty(species.nextEvolutionSpeciesId))
                GUILayout.Label("Evolution path: " + species.nextEvolutionSpeciesId + " | Required Lv " + species.evolutionRequiredLevel + " | Bond 60+ | Credits " + species.evolutionResearchCredits);
            GUILayout.EndVertical();
        }
        GUILayout.EndScrollView();
        if (GUILayout.Button("CLOSE COMPANION PANEL")) ClosePanel();
        GUILayout.EndArea();
    }

    private void ClosePanel()
    {
        isOpen = false;
        Cursor.lockState = previousLock;
        Cursor.visible = previousVisible;
    }

    private void OnDisable()
    {
        if (isOpen) ClosePanel();
    }
}
