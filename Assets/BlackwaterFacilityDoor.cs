using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BlackwaterFacilityDoor : MonoBehaviour
{
    public static bool IsOpen { get; private set; }
    private Vector3 closedPosition;
    private bool opening;
    private string message = "Research clearance required: complete the GREEN LAB objectives.";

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
            message = "ACCESS DENIED | Complete 3 samples, review 3 slides and compare 3 habitats at GREEN LAB.";
            return;
        }

        if (!IsOpen)
        {
            IsOpen = true;
            opening = true;
            message = "SECURITY OVERRIDE ACCEPTED | BLACKWATER FACILITY UNLOCKED";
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
        string prompt = IsOpen ? "BLACKWATER SECURITY DOOR OPEN" :
            "[E] SECURITY DOOR | " + (MicroscopeStation.ResearchPrerequisitesComplete
                ? "CLEARANCE GRANTED"
                : "CLEARANCE LOCKED — complete GREEN LAB research objectives");
        GUI.Box(new Rect(Screen.width * 0.25f, Screen.height * 0.78f,
            Screen.width * 0.5f, 48f), prompt, style);
    }
}

/// <summary>
/// Lets the player recover the fictional Blackwater field log after entering
/// the restricted facility. This is story evidence, not a real-world report.
/// </summary>
