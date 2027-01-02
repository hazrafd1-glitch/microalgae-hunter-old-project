using UnityEngine;

/// <summary>
/// Temporary in-game lab upgrade shop. Press U to open/close.
/// </summary>
public class BioVerseLabUpgradeShop : MonoBehaviour
{
    public BioVerseLabUpgradeSystem upgradeSystem;
    public KeyCode toggleKey = KeyCode.U;
    private bool visible;
    private bool wasCursorLocked;
    private Vector2 scroll;
    private string feedback = "Press U to open the lab upgrade shop.";

    private void Awake()
    {
        if (upgradeSystem == null) upgradeSystem = FindFirstObjectByType<BioVerseLabUpgradeSystem>();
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
        if (upgradeSystem == null || upgradeSystem.catalog == null)
        {
            GUI.Box(new Rect(20, 20, 540, 150), "BIOVERSE LAB UPGRADES");
            GUI.Label(new Rect(40, 65, 500, 50), "Assign a BioVerseLabUpgradeSystem and upgrade catalog.");
            return;
        }

        float width = Mathf.Min(700, Screen.width - 40);
        float height = Mathf.Min(620, Screen.height - 40);
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        BioVerseVisualTheme.DrawPanel(panel);
        GUI.Label(new Rect(panel.x + 20, panel.y + 14, width - 40, 32),
            "<size=20><b>LAB UPGRADE FACILITY</b></size>");
        GUI.Label(new Rect(panel.x + 20, panel.y + 48, width - 40, 24),
            "BioCredits: " + (upgradeSystem.progression != null ? upgradeSystem.progression.bioCredits.ToString() : "Unavailable"));
        GUI.Label(new Rect(panel.x + 20, panel.y + 72, width - 40, 24), feedback);

        float listHeight = height - 145;
        scroll = GUI.BeginScrollView(new Rect(panel.x + 18, panel.y + 102, width - 36, listHeight),
            scroll, new Rect(0, 0, width - 60, Mathf.Max(listHeight, upgradeSystem.catalog.upgrades.Count * 112)));

        for (int i = 0; i < upgradeSystem.catalog.upgrades.Count; i++)
        {
            BioVerseLabUpgradeDefinition upgrade = upgradeSystem.catalog.upgrades[i];
            if (upgrade == null) continue;
            float y = i * 112;
            GUI.Box(new Rect(0, y, width - 65, 102), "");
            GUI.Label(new Rect(12, y + 8, width - 100, 22), "<b>" + upgrade.title + "</b>");
            GUI.Label(new Rect(12, y + 31, width - 100, 38), upgrade.description);
            GUI.Label(new Rect(12, y + 72, width - 240, 22),
                upgrade.cost + " BioCredits | Research Rank " + upgrade.requiredResearchRank);

            bool purchased = upgradeSystem.IsPurchased(upgrade.id);
            string reason;
            bool canPurchase = upgradeSystem.CanPurchase(upgrade, out reason);
            GUI.enabled = canPurchase;
            if (GUI.Button(new Rect(width - 205, y + 63, 125, 30), purchased ? "INSTALLED" : "PURCHASE"))
            {
                upgradeSystem.Purchase(upgrade.id, out feedback);
            }
            GUI.enabled = true;
        }
        GUI.EndScrollView();

        GUI.Label(new Rect(panel.x + 20, panel.y + height - 37, width - 160, 24),
            "Bonuses: Scan +" + upgradeSystem.ScannerRangeBonus.ToString("0.#") +
            " | Culture capacity +" + upgradeSystem.CultureCapacityBonus +
            " | Research +" + (upgradeSystem.ResearchRewardBonus * 100f).ToString("0") + "%");
        if (GUI.Button(new Rect(panel.x + width - 115, panel.y + height - 38, 95, 28), "CLOSE"))
            Close();
    }

    private void Close()
    {
        visible = false;
        if (wasCursorLocked) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
    }
}
