using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Interactive GREEN LAB microscope station. It presents cautious, game-simulated
/// morphology observations for samples already secured by the player.
/// </summary>
public class MicroscopeStation : MonoBehaviour
{
    private static readonly HashSet<string> analysedRecords = new HashSet<string>();
    private static MicroscopeStation activeStation;
    private bool panelOpen;
    private bool showFieldCodex;
    private float previousTimeScale = 1f;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private string statusMessage = "Secure field samples first, then analyse them here.";

    private void Update()
    {
        if (panelOpen)
        {
            if (InteractPressed()) ClosePanel();
            return;
        }
        if (Time.timeScale <= 0f)
            return;

        Camera cam = Camera.main;
        if (cam == null || !InteractPressed())
            return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, 4f) &&
            hit.collider.GetComponentInParent<MicroscopeStation>() == this)
        {
            OpenPanel();
        }
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void OpenPanel()
    {
        if (activeStation != null && activeStation != this)
            activeStation.ClosePanel();

        activeStation = this;
        previousTimeScale = Time.timeScale;
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        panelOpen = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ClosePanel()
    {
        panelOpen = false;
        if (activeStation == this)
            activeStation = null;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    private void OnGUI()
    {
        if (!panelOpen)
        {
            DrawPrompt();
            return;
        }

        float width = Mathf.Min(680f, Screen.width - 32f);
        float height = Mathf.Min(560f, Screen.height - 32f);
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);
        GUI.color = new Color(0.015f, 0.055f, 0.065f, 0.98f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;

        GUIStyle heading = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 24,
            fontStyle = FontStyle.Bold
        };
        heading.normal.textColor = new Color(0.35f, 1f, 0.78f);
        GUI.Label(new Rect(panel.x + 18f, panel.y + 12f, width - 36f, 36f),
            "GREEN LAB  |  DIGITAL MICROSCOPE", heading);

        GUIStyle body = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
            fontSize = Mathf.Clamp(Screen.width / 100, 12, 16),
            alignment = TextAnchor.UpperLeft
        };
        body.normal.textColor = Color.white;

        string[] records = CollectAlgae.GetCollectedSampleRecords();
        int analysed = 0;
        foreach (string record in records)
            if (analysedRecords.Contains(record)) analysed++;

        string summary = "FIELD SAMPLES SECURED: " + records.Length +
            "\nSAMPLES ANALYSED: " + analysed +
            "\n\nChoose a secured sample below. The game presents a simulated morphology exercise, not a verified species identification.";
        GUI.Label(new Rect(panel.x + 24f, panel.y + 58f, width - 48f, 76f), summary, body);

        if (showFieldCodex)
        {
            string codex = "MICROALGAE FIELD CODEX\\n\\n" +
                "DIATOMS (Bacillariophyta)\\nPhotosynthetic organisms with silica cell walls called frustules. Their shapes and fine patterns are useful microscopy features. Many occur in freshwater and marine habitats.\\n\\n" +
                "GREEN ALGAE (Chlorophyta and related groups)\\nA diverse group with chlorophyll a and b. Forms range from single cells to colonies and filaments; habitat alone cannot identify a species.\\n\\n" +
                "DINOFLAGELLATES (Dinoflagellata)\\nMany have two flagella and distinctive swimming patterns. Some are photosynthetic, some are mixotrophic or heterotrophic; certain species can form harmful blooms.\\n\\n" +
                "EUGLENOIDS (Euglenophyta and related lineages)\\nOften flagellated; some combine photosynthesis with uptake of organic nutrients. Cell flexibility and eyespot-like structures may be observed in suitable specimens.\\n\\n" +
                "IMPORTANT TAXONOMY NOTE\\nCyanobacteria are photosynthetic bacteria, not algae in the strict taxonomic sense. They are included in environmental monitoring because some can produce toxins. Never identify a species from water colour, habitat, pH or salinity alone. Use suitable microscopy, validated references and expert confirmation.";
            GUIStyle codexStyle = new GUIStyle(body) { fontSize = Mathf.Clamp(Screen.width / 115, 11, 14) };
            GUI.Label(new Rect(panel.x + 24f, panel.y + 142f, width - 48f, height - 205f), codex, codexStyle);
            if (GUI.Button(new Rect(panel.x + width * 0.35f, panel.yMax - 38f,
                width * 0.3f, 30f), "BACK TO SAMPLES"))
                showFieldCodex = false;
            return;
        }

        float listY = panel.y + 140f;
        float rowHeight = 48f;
        float listBottom = panel.y + height - 104f;
        int visible = Mathf.Max(1, Mathf.FloorToInt((listBottom - listY) / rowHeight));
        int first = Mathf.Max(0, records.Length - visible);
        for (int i = first; i < records.Length; i++)
        {
            string record = records[i];
            string sampleName = record.Split('\n')[0];
            bool isAnalysed = analysedRecords.Contains(record);
            Rect row = new Rect(panel.x + 24f, listY + (i - first) * rowHeight,
                width - 48f, 40f);
            GUI.Box(row, GUIContent.none);
            GUI.Label(new Rect(row.x + 10f, row.y + 5f, row.width - 170f, 30f),
                sampleName + (isAnalysed ? "  [ANALYSED]" : ""), body);
            if (!isAnalysed && GUI.Button(new Rect(row.xMax - 148f, row.y + 4f, 138f, 32f), "VIEW SLIDE"))
            {
                analysedRecords.Add(record);
                statusMessage = BuildMorphologyNote(record);
            }
        }

        GUIStyle note = new GUIStyle(body) { alignment = TextAnchor.MiddleCenter };
        note.normal.textColor = new Color(0.65f, 1f, 0.83f);
        GUI.Label(new Rect(panel.x + 24f, panel.y + height - 92f, width - 48f, 48f),
            statusMessage, note);

        if (GUI.Button(new Rect(panel.x + 24f, panel.yMax - 38f,
            width * 0.42f, 30f), "FIELD CODEX"))
            showFieldCodex = true;
        if (GUI.Button(new Rect(panel.x + width * 0.54f, panel.yMax - 38f,
            width * 0.42f, 30f), "CLOSE"))
            ClosePanel();
    }

    private string BuildMorphologyNote(string record)
    {
        string habitat = "unknown";
        int habitatIndex = record.IndexOf("HABITAT: ");
        if (habitatIndex >= 0)
        {
            int start = habitatIndex + "HABITAT: ".Length;
            int end = record.IndexOf('\n', start);
            habitat = end >= 0 ? record.Substring(start, end - start) : record.Substring(start);
        }

        return "SLIDE REVIEW COMPLETE\nHabitat context: " + habitat +
            ". Compare cell shape, size, colony arrangement and visible structures. " +
            "This training simulation does not determine a real species; reliable identification requires suitable microscopy, references and expert verification.";
    }

    private void DrawPrompt()
    {
        if (Time.timeScale <= 0f) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, 4f) ||
            hit.collider.GetComponentInParent<MicroscopeStation>() != this)
            return;

        GUIStyle prompt = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 17,
            fontStyle = FontStyle.Bold
        };
        GUI.Box(new Rect(Screen.width * 0.3f, Screen.height * 0.72f,
            Screen.width * 0.4f, 42f), "[E]  USE DIGITAL MICROSCOPE", prompt);
    }

    private void OnDisable()
    {
        if (panelOpen)
            ClosePanel();
    }
}
