using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lightweight mission-board fallback UI. Press J to show/hide the research mission board.
/// Replace with the final Canvas UI after the mission flow has been play-tested.
/// </summary>
public class BioVerseMissionBoard : MonoBehaviour
{
    public BioVerseMissionSystem missionSystem;
    public KeyCode toggleKey = KeyCode.J;
    private bool visible;
    private bool wasCursorLocked;
    private Vector2 scroll;
    private string feedback = "Press J to view research missions.";

    private void Awake()
    {
        if (missionSystem == null) missionSystem = FindFirstObjectByType<BioVerseMissionSystem>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            if (!visible)
            {
                wasCursorLocked = Cursor.lockState == CursorLockMode.Locked;
                visible = true;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                visible = false;
                if (wasCursorLocked) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
            }
        }
    }

    private void OnGUI()
    {
        if (!visible) return;
        BioVerseVisualTheme.Apply();
        BioVerseVisualTheme.DrawBackdrop();
        if (missionSystem == null || missionSystem.catalog == null)
        {
            GUI.Box(new Rect(20, 20, 540, 150), "BIOVERSE RESEARCH MISSIONS");
            GUI.Label(new Rect(40, 65, 500, 50), "Assign a BioVerseMissionSystem and mission catalog in the Inspector.");
            return;
        }

        Rect panel = new Rect(20, 20, Mathf.Min(650, Screen.width - 40), Mathf.Min(620, Screen.height - 40));
        BioVerseVisualTheme.DrawPanel(panel);
        GUI.Label(new Rect(panel.x + 20, panel.y + 14, panel.width - 40, 34),
            "<size=20><b>RESEARCH MISSION BOARD</b></size>");
        GUI.Label(new Rect(panel.x + 20, panel.y + 48, panel.width - 40, 24), feedback);

        float listHeight = panel.height - 115;
        scroll = GUI.BeginScrollView(new Rect(panel.x + 18, panel.y + 82, panel.width - 36, listHeight),
            scroll, new Rect(0, 0, panel.width - 60, Mathf.Max(listHeight, missionSystem.catalog.missions.Count * 118)));

        for (int i = 0; i < missionSystem.catalog.missions.Count; i++)
        {
            BioVerseMissionDefinition mission = missionSystem.catalog.missions[i];
            if (mission == null) continue;
            BioVerseMissionProgress progress = FindProgress(mission.id);
            int current = progress != null ? progress.currentAmount : 0;
            int required = Mathf.Max(1, mission.requiredAmount);
            bool claimed = progress != null && progress.claimed;
            bool complete = current >= required;

            float y = i * 118;
            GUI.Box(new Rect(0, y, panel.width - 65, 108), "");
            GUI.Label(new Rect(12, y + 8, panel.width - 100, 24), "<b>" + mission.title + "</b>");
            GUI.Label(new Rect(12, y + 32, panel.width - 100, 34), mission.description);
            GUI.Label(new Rect(12, y + 70, 300, 24), "Progress: " + Mathf.Min(current, required) + "/" + required +
                "   Reward: " + mission.researchXPReward + " XP / " + mission.bioCreditsReward + " credits");

            GUI.enabled = complete && !claimed;
            if (GUI.Button(new Rect(panel.width - 190, y + 68, 110, 30), claimed ? "CLAIMED" : "CLAIM"))
            {
                string result;
                missionSystem.Claim(mission.id, out result);
                feedback = result;
            }
            GUI.enabled = true;
        }
        GUI.EndScrollView();
        if (GUI.Button(new Rect(panel.x + panel.width - 120, panel.y + panel.height - 34, 100, 26), "CLOSE"))
            Close();
    }

    private void Close()
    {
        visible = false;
        if (wasCursorLocked) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
    }

    private BioVerseMissionProgress FindProgress(string missionId)
    {
        IReadOnlyList<BioVerseMissionProgress> all = missionSystem.Progress;
        for (int i = 0; i < all.Count; i++)
            if (all[i] != null && all[i].missionId == missionId) return all[i];
        return null;
    }
}
