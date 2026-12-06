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
    private bool rescued;
    private string researcherId;

    public static int RescuedResearcherCount { get { return rescuedResearcherIds.Count; } }

    private void Awake()
    {
        researcherId = string.IsNullOrWhiteSpace(researcherName) ? gameObject.name : researcherName.Trim();
        rescued = rescuedResearcherIds.Contains(researcherId);
    }

    private void Update()
    {
        if (rescued || Time.timeScale <= 0f || !InteractPressed())
            return;

        Camera cam = Camera.main;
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
        if (rescued || Time.timeScale <= 0f) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance) &&
            hit.collider.GetComponentInParent<BlackwaterRescueScientist>() == this)
        {
            string prompt = requiresEvidenceTransmission && !BlackwaterEvidenceTerminal.EvidenceTransmitted
                ? researcherName.ToUpper() + " — TRANSMIT FIELD LOG TO UNLOCK RESCUE"
                : "[E] ASSIST " + researcherName.ToUpper() + "  |  " + researcherRole.ToUpper();
            GUI.Box(new Rect(Screen.width * 0.25f, Screen.height * 0.78f,
                Screen.width * 0.5f, 42f), prompt);
        }

        if (!string.IsNullOrEmpty(latestRescueMessage) &&
            Time.unscaledTime - latestRescueMessageTime < 4f)
        {
            GUI.Box(new Rect(Screen.width * 0.2f, Screen.height * 0.86f,
                Screen.width * 0.6f, 48f), latestRescueMessage);
        }
    }
}
