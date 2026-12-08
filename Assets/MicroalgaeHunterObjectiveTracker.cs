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
    private bool visible = false;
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
        return CollectAlgae.CountDistinctHabitats(CollectAlgae.GetCurrentExpeditionSampleRecords());
    }

    private static string ProgressLine(string label, int current, int target)
    {
        return (current >= target ? "[DONE] " : "[NEXT] ") + label + "  " +
            Mathf.Min(current, target) + " / " + target;
    }

    private string BuildObjectiveText()
    {
        int samples = CollectAlgae.GetCurrentExpeditionSampleRecords().Length;
        int habitats = CountDistinctHabitats();
        int reviewed = MicroscopeStation.GetExpeditionAnalysedSampleCount();
        int transects = CollectAlgae.ExpeditionRiverTransectCount;

        string text = "EXPEDITION CHECKLIST\n";
        text += ProgressLine("Secure field samples", samples, 3) + "\n";
        text += ProgressLine("Distinct field habitats sampled", habitats, 3) + "\n";
        text += ProgressLine("Review microscope slides", reviewed, 3) + "\n";
        text += ProgressLine("Current-expedition river transects", transects, 4) + "\n";
        text += SarawakFieldCoordinator.GetObjectiveTrackerSummary() + "\n\n";

        if (!MicroscopeStation.ResearchPrerequisitesComplete)
        {
            text += "CURRENT OBJECTIVE\nCollect samples in different habitats, then use the GREEN LAB microscope.\n";
            text += "TIP  Use the map and gold waypoint to find your next field site.";
        }
        else if (!BlackwaterEvidenceTerminal.EvidenceTransmitted ||
                 !BlackwaterRescueScientist.AllResearchersRescued)
        {
            text += "CURRENT OBJECTIVE  |  BLACKWATER\n";
            text += (BlackwaterEvidenceTerminal.EvidenceTransmitted
                ? "[DONE] Field log transmitted to GREEN LAB\n"
                : "[NEXT] Review all 3 fragments, recover the field log and transmit it to GREEN LAB\n");
            text += ProgressLine("Assist missing researchers", BlackwaterRescueScientist.RescuedResearcherCount, BlackwaterRescueScientist.RequiredResearcherCount) + "\n";
            text += "Use E to interact. Capture security, disable drones and rescue scientists — no kills required.";
        }
        else if (!MicroscopeStation.CampaignDebriefFiled)
        {
            text += "CURRENT OBJECTIVE  |  GREEN LAB\n";
            text += "[DONE] Field log transmitted\n[DONE] All four researchers safe\n";
            text += "Open the GREEN LAB story dossier, verify all 3 post-rescue evidence conclusions, then file the final field debrief.";
        }
        else if (!BlackwaterDirectorEncounter.IsDirectorSecured)
        {
            text += "CURRENT OBJECTIVE\nReturn to BLACKWATER and locate Dr. Viktor Kade. Review the evidence and issue non-lethal custody.";
        }
        else
        {
            text += "EXPEDITION COMPLETE\nThe BLACKWATER director is in non-lethal custody. Your investigation is complete. Begin a New Expedition when ready.";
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
        titleStyle.normal.textColor = new Color(0.52f, 0.94f, 0.78f);
        bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Clamp(Screen.width / 125, 11, 14), wordWrap = true, richText = false };
        bodyStyle.normal.textColor = new Color(0.86f, 0.91f, 0.89f);
    }

    private void OnGUI()
    {
        if (!visible || Time.timeScale <= 0f) return;
        EnsureStyles();
        float width = Mathf.Clamp(Screen.width * 0.34f, 310f, 470f);
        width = Mathf.Min(width, Screen.width - 36f);
        string objectiveText = BuildObjectiveText();
        float contentHeight = bodyStyle.CalcHeight(new GUIContent(objectiveText), width - 28f);
        float height = Mathf.Min(Screen.height - 36f, Mathf.Max(220f, contentHeight + 62f));
        Rect panel = new Rect(18f, 18f, width, height);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 10f, width - 28f, 25f),
            "MICROALGAE HUNTER  |  F1 HIDE", titleStyle);
        GUI.Label(new Rect(panel.x + 14f, panel.y + 39f, width - 28f, height - 50f),
            objectiveText, bodyStyle);
    }
}
