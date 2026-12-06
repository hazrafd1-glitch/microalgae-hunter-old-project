using UnityEngine;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight, non-combat interaction for a missing BLACKWATER researcher.
/// Attach to an NPC root with a collider on the root or a child.
/// Rescue is unlocked only after the field log has been transmitted to GREEN LAB.
/// </summary>
public class BlackwaterRescueScientist : MonoBehaviour
{
    [Header("Researcher File")]
    public string researcherName = "Dr. Liyana";
    public string researcherRole = "Phycologist";
    [TextArea(2, 4)]
    public string rescueMessage = "Thank you. I have the missing research records.";

    [Header("Interaction")]
    [Min(1f)] public float interactionDistance = 3.5f;
    public bool requiresEvidenceTransmission = true;

    private static readonly HashSet<string> rescuedResearcherIds = new HashSet<string>();
    private static string latestRescueMessage = "";
    private static float latestRescueMessageTime;
    private static BlackwaterRescueScientist guiOwner;
    private static Camera cachedPlayerCamera;
    private bool rescued;
    private string researcherId;

    public const int RequiredResearcherCount = 4;
    public static int RescuedResearcherCount { get { return rescuedResearcherIds.Count; } }
    public static bool AllResearchersRescued { get { return RescuedResearcherCount >= RequiredResearcherCount; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSessionProgress()
    {
        rescuedResearcherIds.Clear();
        latestRescueMessage = "";
        latestRescueMessageTime = 0f;
        guiOwner = null;
        cachedPlayerCamera = null;
    }

    private static Camera GetPlayerCamera()
    {
        if (cachedPlayerCamera == null)
            cachedPlayerCamera = Camera.main;
        return cachedPlayerCamera;
    }

    private void Awake()
    {
        researcherId = string.IsNullOrWhiteSpace(researcherName) ? gameObject.name : researcherName.Trim();
        rescued = rescuedResearcherIds.Contains(researcherId);
        if (guiOwner == null) guiOwner = this;
    }

    private bool showRescuePrompt;
    private string cachedRescuePrompt = "";

    private void Update()
    {
        if (guiOwner == this)
            RefreshRescuePrompt();

        if (rescued || Time.timeScale <= 0f || !InteractPressed())
            return;

        Camera cam = GetPlayerCamera();
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
            return;

        BlackwaterRescueScientist target = hit.collider.GetComponentInParent<BlackwaterRescueScientist>();
        if (target != this) return;

        if (requiresEvidenceTransmission && !BlackwaterEvidenceTerminal.EvidenceTransmitted)
        {
            latestRescueMessage = "RESEARCHER RESCUE LOCKED — TRANSMIT THE FIELD LOG TO GREEN LAB FIRST.";
            latestRescueMessageTime = Time.unscaledTime;
            return;
        }

        rescued = true;
        rescuedResearcherIds.Add(researcherId);
        latestRescueMessage = researcherName.ToUpper() + " RESCUED — " + rescueMessage +
            "  (" + RescuedResearcherCount + " RESEARCHER(S) SAFE)";
        latestRescueMessageTime = Time.unscaledTime;
    }

    private void RefreshRescuePrompt()
    {
        showRescuePrompt = false;
        cachedRescuePrompt = "";
        if (Time.timeScale <= 0f) return;

        Camera cam = GetPlayerCamera();
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f)) return;

        BlackwaterRescueScientist target =
            hit.collider.GetComponentInParent<BlackwaterRescueScientist>();
        if (target == null || target.rescued ||
            (cam.transform.position - target.transform.position).sqrMagnitude >
            target.interactionDistance * target.interactionDistance) return;

        cachedRescuePrompt = target.requiresEvidenceTransmission && !BlackwaterEvidenceTerminal.EvidenceTransmitted
            ? target.researcherName.ToUpper() + " — TRANSMIT FIELD LOG TO UNLOCK RESCUE"
            : "[E] ASSIST " + target.researcherName.ToUpper() + "  |  " + target.researcherRole.ToUpper();
        showRescuePrompt = true;
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void OnGUI()
    {
        // Only one component draws the shared HUD, avoiding overlapping copies.
        if (guiOwner == null) guiOwner = this;
        if (guiOwner != this || Time.timeScale <= 0f) return;

        GUI.Box(new Rect(18f, 18f, 340f, 58f),
            "BLACKWATER RESCUE TEAM  " + RescuedResearcherCount + "/" + RequiredResearcherCount +
            (AllResearchersRescued ? "\nALL FOUR RESEARCHERS SAFE — MISSION COMPLETE" : "\nLocate and assist the remaining researchers"));

        if (showRescuePrompt)
        {
            GUI.Box(new Rect(Screen.width * 0.25f, Screen.height * 0.78f,
                Screen.width * 0.5f, 42f), cachedRescuePrompt);
        }

        if (!string.IsNullOrEmpty(latestRescueMessage) &&
            Time.unscaledTime - latestRescueMessageTime < 4f)
        {
            GUI.Box(new Rect(Screen.width * 0.2f, Screen.height * 0.86f,
                Screen.width * 0.6f, 48f), latestRescueMessage);
        }
    }
}
