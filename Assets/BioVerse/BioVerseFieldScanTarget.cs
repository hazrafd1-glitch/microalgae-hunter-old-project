using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Prototype field-scan interaction for a BioVerse creature preview.
/// Approach a creature and press E (or use the on-screen button) to add it
/// to the existing saved collection.
/// </summary>
public class BioVerseFieldScanTarget : MonoBehaviour
{
    public string speciesId;
    public float scanRange = 4.5f;

    private Camera playerCamera;
    private BioVerseCreatureCollection collection;
    private bool inRange;

    private void Start()
    {
        playerCamera = Camera.main;
        collection = FindFirstObjectByType<BioVerseCreatureCollection>();
    }

    private void Update()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        if (collection == null) collection = FindFirstObjectByType<BioVerseCreatureCollection>();
        if (playerCamera == null) return;

        inRange = Vector3.Distance(playerCamera.transform.position, transform.position) <= scanRange;
        if (inRange && ScanPressed()) ScanAndCollect();
    }

    private bool ScanPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void ScanAndCollect()
    {
        if (collection == null || collection.catalog == null)
        {
            Debug.LogWarning("BioVerse scan: collection manager or catalog is missing.", this);
            return;
        }

        BioVerseCreatureDefinition definition;
        if (!collection.TryGetDefinition(speciesId, out definition))
        {
            Debug.LogWarning("BioVerse scan: species profile not found: " + speciesId, this);
            return;
        }

        BioVerseOwnedCreature added = collection.AddCreature(speciesId);
        if (added != null)
            Debug.Log("BIOVERSE SCAN COMPLETE: " + definition.displayName + " added to your saved collection.", this);
    }

    private void OnGUI()
    {
        if (!inRange) return;

        BioVerseCreatureDefinition definition = null;
        if (collection != null) collection.TryGetDefinition(speciesId, out definition);
        string displayName = definition != null ? definition.displayName : speciesId;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 16;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        Rect prompt = new Rect((Screen.width - 360f) * 0.5f, Screen.height - 118f, 360f, 38f);
        GUI.Box(prompt, "FIELD SCAN  •  " + displayName + "  •  Press E", style);
        Rect button = new Rect((Screen.width - 170f) * 0.5f, Screen.height - 74f, 170f, 34f);
        if (GUI.Button(button, "SCAN & COLLECT"))
            ScanAndCollect();
    }
}
