using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BlackwaterFacilityDoor : MonoBehaviour
{
    public static bool IsOpen { get; private set; }
    private Vector3 closedPosition;
    private bool opening;
    private string statusMessage = "";
    private float statusMessageUntil;

    private void Awake()
    {
        closedPosition = transform.localPosition;
        IsOpen = false;
    }

    private void Update()
    {
        if (opening)
        {
            Vector3 target = closedPosition + Vector3.up * 7f;
            transform.localPosition = Vector3.MoveTowards(transform.localPosition,
                target, 4f * Time.deltaTime);
            if (Vector3.Distance(transform.localPosition, target) < 0.02f)
                opening = false;
        }

        if (Time.timeScale <= 0f || !InteractPressed()) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, 4f) ||
            hit.collider.GetComponentInParent<BlackwaterFacilityDoor>() != this) return;

        if (!MicroscopeStation.ResearchPrerequisitesComplete)
        {
            statusMessage = "CLEARANCE DENIED — Complete all three GREEN LAB research objectives.";
            statusMessageUntil = Time.unscaledTime + 3f;
            return;
        }

        if (!IsOpen)
        {
            IsOpen = true;
            opening = true;
            statusMessage = "CLEARANCE ACCEPTED — BLACKWATER security door unlocking.";
            statusMessageUntil = Time.unscaledTime + 3f;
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

    private void OnGUI()
    {
        Camera cam = Camera.main;
        if (cam == null || Time.timeScale <= 0f) return;
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, 5f) ||
            hit.collider.GetComponentInParent<BlackwaterFacilityDoor>() != this) return;

        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 15,
            wordWrap = true
        };
        string prompt;
        if (IsOpen)
        {
            prompt = "BLACKWATER SECURITY DOOR OPEN";
        }
        else if (MicroscopeStation.ResearchPrerequisitesComplete)
        {
            prompt = "[E] OPEN BLACKWATER SECURITY DOOR  |  CLEARANCE GRANTED";
        }
        else
        {
            prompt = "SECURITY CLEARANCE LOCKED  |  " +
                MicroscopeStation.GetResearchProgressSummary();
        }

        if (Time.unscaledTime < statusMessageUntil && !string.IsNullOrEmpty(statusMessage))
            prompt += "\\n" + statusMessage;

        GUI.Box(new Rect(Screen.width * 0.18f, Screen.height * 0.76f,
            Screen.width * 0.64f, 72f), prompt, style);
    }
}

/// <summary>
/// Lets the player recover the fictional Blackwater field log after entering
/// the restricted facility. This is story evidence, not a real-world report.
/// </summary>
