using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Compact, plain-language expedition tracker. It reads existing campaign systems
/// and never changes mission progress; F1 toggles the panel.
/// </summary>
public class MicroalgaeHunterObjectiveTracker : MonoBehaviour
{
    private bool visible = true;
    private GUIStyle panelStyle;
    private GUIStyle titleStyle;
    private GUIStyle bodyStyle;
    private GUISkin cachedSkin;
    private int cachedWidth = -1;
    private int cachedHeight = -1;

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
            visible = !visible;
#else
        if (Input.GetKeyDown(KeyCode.F1)) visible = !visible;
#endif
    }

    private static int CountDistinctHabitats()
    {
        string[] records = CollectAlgae.GetCollectedSampleRecords();
        HashSet<string> habitats = new HashSet<string>();
        foreach (string record in records)
        {
            if (string.IsNullOrEmpty(record)) continue;
            int start = record.IndexOf("HABITAT: ");
            if (start < 0) continue;
            start += "HABITAT: ".Length;
            int end = record.IndexOf('\n', start);
            string habitat = (end >= 0 ? record.Substring(start, end - start) : record.Substring(start)).Trim();
            if (!string.IsNullOrEmpty(habitat)) habitats.Add(habitat);
        }
        return habitats.Count;
    }

    private static string ProgressLine(string label, int current, int target)
    {
        return (current >= target ? "[DONE] " : "[NEXT] ") + label + "  " +
            Mathf.Min(current, target) + " / " + target;
    }

    private string BuildObjectiveText()
    {
        int samples = CollectAlgae.ExpeditionCollectedSampleCount;
        int habitats = CountDistinctHabitats();
        int reviewed = MicroscopeStation.AnalysedSampleCount;
        int transects = CollectAlgae.RiverTransectCount;

        string text = "EXPEDITION CHECKLIST\n";
        text += ProgressLine("Secure field samples", samples, 3) + "\n";
        text += ProgressLine("Habitats documented in Field Journal", habitats, 3) + "\n";
        text += ProgressLine("Review microscope slides", reviewed, 3) + "\n";
        text += ProgressLine("Archived river transect records", transects, 4) + "\n\n";

        if (!MicroscopeStation.ResearchPrerequisitesComplete)
        {
            text += "CURRENT OBJECTIVE\nCollect samples in different habitats, then use the GREEN LAB microscope.\n";
            text += "TIP  J: Field Journal   K: Species Codex";
        }
        else if (!BlackwaterEvidenceTerminal.EvidenceTransmitted ||
                 !BlackwaterRescueScientist.AllResearchersRescued)
        {
            text += "CURRENT OBJECTIVE\nEnter BLACKWATER when clearance is granted. Review and transmit the field log, then rescue the research team.\n";
            text += "Remember: capture security, disable drones and rescue scientists — no kills required.";
        }
        else if (!MicroscopeStation.CampaignDebriefFiled)
        {
            text += "CURRENT OBJECTIVE\nReturn to GREEN LAB. Complete the three evidence conclusions and file the field debrief.";
        }
        else if (!BlackwaterDirectorEncounter.IsDirectorSecured)
        {
            text += "CURRENT OBJECTIVE\nReturn to BLACKWATER and locate Dr. Viktor Kade. Review the evidence and issue non-lethal custody.";
        }
        else
        {
            text += "EXPEDITION COMPLETE\nThe BLACKWATER director is in non-lethal custody. Review your Field Journal or begin a New Expedition.";
        }

        return text;
    }

    private void EnsureStyles()
    {
        if (cachedSkin == GUI.skin && cachedWidth == Screen.width && cachedHeight == Screen.height &&
            panelStyle != null && titleStyle != null && bodyStyle != null) return;
        cachedSkin = GUI.skin;
        cachedWidth = Screen.width;
        cachedHeight = Screen.height;
        panelStyle = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, padding = new RectOffset(14, 14, 12, 12) };
        panelStyle.normal.background = GUI.skin.box.normal.background;
        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Clamp(Screen.width / 105, 14, 18), fontStyle = FontStyle.Bold };
        titleStyle.normal.textColor = new Color(0.55f, 0.95f, 0.78f);
        bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Clamp(Screen.width / 125, 11, 14), wordWrap = true, richText = false };
        bodyStyle.normal.textColor = Color.white;
    }

    private void OnGUI()
    {
        if (!visible || Time.timeScale <= 0f) return;
        EnsureStyles();
        float width = Mathf.Clamp(Screen.width * 0.31f, 300f, 430f);
        float height = Mathf.Clamp(Screen.height * 0.36f, 205f, 285f);
        Rect panel = new Rect(18f, 18f, width, height);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 10f, width - 28f, 25f),
            "MICROALGAE HUNTER  |  F1 HIDE", titleStyle);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 39f, width - 28f, height - 52f),
            BuildObjectiveText(), bodyStyle);
    }
}
