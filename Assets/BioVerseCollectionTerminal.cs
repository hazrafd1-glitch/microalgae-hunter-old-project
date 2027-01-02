using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight in-game BioVerse collection terminal.
/// Press B to open. Uses the existing catalog and collection manager and does not
/// replace the project's existing Codex, field journal, or sample collection.
/// </summary>
public class BioVerseCollectionTerminal : MonoBehaviour
{
    [Header("References")]
    public BioVerseCreatureCollection collection;

    [Header("Controls")]
    public KeyCode toggleKey = KeyCode.B;

    private bool isOpen;
    private float previousTimeScale = 1f;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private Vector2 rosterScroll;
    private Vector2 ownedScroll;
    private string statusMessage = "Discover microalgae-inspired creatures and build your collection.";

    private void Awake()
    {
        if (collection == null)
            collection = FindFirstObjectByType<BioVerseCreatureCollection>();
    }

    private void Update()
    {
        if (TogglePressed())
        {
            if (isOpen) Close();
            else Open();
            return;
        }

        if (isOpen && EscapePressed())
            Close();
    }

    private bool TogglePressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;
        return toggleKey == KeyCode.B && Keyboard.current.bKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(toggleKey);
#endif
    }

    private bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    private void Open()
    {
        if (collection == null)
            collection = FindFirstObjectByType<BioVerseCreatureCollection>();

        if (collection == null || collection.catalog == null)
        {
            statusMessage = "BioVerse is not set up yet. Run the BioVerse catalog setup from the Unity menu.";
            return;
        }

        previousTimeScale = Time.timeScale;
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        isOpen = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Close()
    {
        isOpen = false;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    private void OnDisable()
    {
        if (isOpen) Close();
    }

    private void OnGUI()
    {
        if (!isOpen) return;

        GUI.depth = -100;
        float width = Mathf.Min(1080f, Screen.width - 36f);
        float height = Mathf.Min(700f, Screen.height - 36f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);

        Color oldColor = GUI.color;
        GUI.color = new Color(0.012f, 0.035f, 0.045f, 0.98f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = new Color(0.25f, 0.85f, 0.72f);
        GUI.Box(new Rect(panel.x + 12f, panel.y + 10f, width - 24f, 3f), GUIContent.none);
        GUI.color = oldColor;

        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Clamp(Screen.width / 65, 20, 30),
            fontStyle = FontStyle.Bold
        };
        title.normal.textColor = new Color(0.55f, 1f, 0.84f);

        GUIStyle heading = new GUIStyle(GUI.skin.label)
        {
            fontSize = 16,
            fontStyle = FontStyle.Bold
        };
        heading.normal.textColor = new Color(0.45f, 0.9f, 0.84f);

        GUIStyle body = new GUIStyle(GUI.skin.label) { wordWrap = true, fontSize = 13 };
        body.normal.textColor = Color.white;

        GUI.Label(new Rect(panel.x + 22f, panel.y + 16f, width - 170f, 38f),
            "BIOVERSE  /  CREATURE COLLECTION", title);
        if (GUI.Button(new Rect(panel.xMax - 112f, panel.y + 16f, 88f, 32f), "CLOSE  [B]"))
            Close();

        float contentTop = panel.y + 62f;
        float leftWidth = width * 0.56f;
        Rect rosterArea = new Rect(panel.x + 18f, contentTop + 34f, leftWidth - 24f, height - 150f);
        Rect ownedArea = new Rect(panel.x + leftWidth + 6f, contentTop + 34f,
            width - leftWidth - 24f, height - 150f);

        GUI.Label(new Rect(rosterArea.x, contentTop, rosterArea.width, 28f),
            "DISCOVERY ROSTER  /  " + collection.DiscoveredSpeciesCount + " FOUND OF " + collection.catalog.creatures.Count, heading);
        GUI.Label(new Rect(ownedArea.x, contentTop, ownedArea.width, 28f),
            "YOUR COLLECTION  /  " + collection.OwnedCreatures.Count, heading);

        float cardHeight = 140f;
        float rosterContentHeight = collection.catalog.creatures.Count * cardHeight;
        rosterScroll = GUI.BeginScrollView(rosterArea, rosterScroll,
            new Rect(0f, 0f, rosterArea.width - 18f, rosterContentHeight));

        for (int i = 0; i < collection.catalog.creatures.Count; i++)
        {
            BioVerseCreatureDefinition definition = collection.catalog.creatures[i];
            if (definition == null) continue;

            float y = i * cardHeight;
            Rect card = new Rect(0f, y, rosterArea.width - 28f, cardHeight - 8f);
            GUI.Box(card, GUIContent.none);
            GUI.Label(new Rect(card.x + 10f, card.y + 7f, card.width - 20f, 24f),
                definition.displayName + "  /  " + definition.rarity, heading);
            GUI.Label(new Rect(card.x + 10f, card.y + 32f, card.width - 20f, 20f),
                definition.scientificName + "  •  " + definition.group, body);
            GUI.Label(new Rect(card.x + 10f, card.y + 54f, card.width - 132f, 38f),
                definition.visualDesign, body);
            GUI.Label(new Rect(card.x + 10f, card.y + 96f, card.width - 132f, 24f),
                "ROLE: " + definition.battleRole + "  |  ABILITY: " + definition.abilityName, body);

            int ownedCount = collection.CountSpecies(definition.id);
            bool discovered = collection.IsSpeciesDiscovered(definition.id);
            GUI.Label(new Rect(card.xMax - 116f, card.y + 30f, 105f, 22f),
                discovered ? "DISCOVERED" : "NOT FOUND", body);
            GUI.Label(new Rect(card.xMax - 116f, card.y + 51f, 105f, 20f),
                "Owned: " + ownedCount, body);
            if (discovered)
            {
                if (GUI.Button(new Rect(card.xMax - 116f, card.y + 74f, 105f, 26f), "ADD AGAIN"))
                {
                    BioVerseOwnedCreature added = collection.AddCreature(definition.id);
                    statusMessage = added != null
                        ? definition.displayName + " added as a new individual."
                        : "Could not add this creature. Check the catalog.";
                }
            }
            else
            {
                GUI.Label(new Rect(card.xMax - 116f, card.y + 76f, 105f, 22f), "SCAN IN WORLD", body);
            }
        }
        GUI.EndScrollView();

        float ownedContentHeight = Mathf.Max(ownedArea.height, collection.OwnedCreatures.Count * 106f);
        ownedScroll = GUI.BeginScrollView(ownedArea, ownedScroll,
            new Rect(0f, 0f, ownedArea.width - 18f, ownedContentHeight));

        if (collection.OwnedCreatures.Count == 0)
        {
            GUI.Label(new Rect(8f, 10f, ownedArea.width - 34f, 65f),
                "Your collection is empty. Add a creature from the discovery roster.", body);
        }

        for (int i = 0; i < collection.OwnedCreatures.Count; i++)
        {
            BioVerseOwnedCreature owned = collection.OwnedCreatures[i];
            if (owned == null) continue;
            BioVerseCreatureDefinition definition;
            if (!collection.TryGetDefinition(owned.speciesId, out definition)) continue;

            float y = i * 106f;
            Rect card = new Rect(0f, y, ownedArea.width - 28f, 98f);
            GUI.Box(card, GUIContent.none);
            GUI.Label(new Rect(card.x + 9f, card.y + 6f, card.width - 18f, 22f),
                definition.displayName + "  •  Lv." + owned.level, heading);
            GUI.Label(new Rect(card.x + 9f, card.y + 29f, card.width - 18f, 20f),
                "Vitality " + owned.vitality + "  |  Nutrition " + owned.nutrition +
                "  |  Culture " + owned.cultureCondition, body);
            if (GUI.Button(new Rect(card.x + 9f, card.y + 58f, 88f, 28f), "CARE"))
            {
                collection.CareCreature(owned.instanceId, 20, 20, 15);
                statusMessage = definition.displayName + " cared for. Culture condition improved.";
            }
            if (GUI.Button(new Rect(card.x + 105f, card.y + 58f, 88f, 28f), "TRAIN +XP"))
            {
                collection.AddExperience(owned.instanceId, 50);
                statusMessage = definition.displayName + " gained 50 training XP.";
            }
        }
        GUI.EndScrollView();

        GUI.color = new Color(0.55f, 1f, 0.84f);
        GUI.Label(new Rect(panel.x + 22f, panel.yMax - 70f, width - 44f, 24f), statusMessage, body);
        GUI.color = oldColor;
        GUI.Label(new Rect(panel.x + 22f, panel.yMax - 40f, width - 44f, 22f),
            "B / ESC Close  •  Find species in the world first, then add more individuals here.", body);
    }
}
