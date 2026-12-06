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
    private Camera playerCamera;
    private GUIStyle promptStyle;
    private GUISkin cachedGuiSkin;
    private int cachedGuiWidth = -1;
    private int cachedGuiHeight = -1;

    private void Awake()
    {
        closedPosition = transform.localPosition;
        IsOpen = false;
        CachePlayerCamera();
    }

    private void CachePlayerCamera()
    {
        if (playerCamera == null) playerCamera = Camera.main;
    }

    private void EnsurePromptStyle()
    {
        if (promptStyle != null && cachedGuiSkin == GUI.skin &&
            cachedGuiWidth == Screen.width && cachedGuiHeight == Screen.height) return;

        cachedGuiSkin = GUI.skin;
        cachedGuiWidth = Screen.width;
        cachedGuiHeight = Screen.height;
        promptStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Screen.width / 85, 13, 17),
            wordWrap = true
        };
    }

    private void Update()
    {
        if (opening)
        {
            Vector3 target = closedPosition + Vector3.up * 7f;
            transform.localPosition = Vector3.MoveTowards(transform.localPosition,
                target, 4f * Time.deltaTime);
            if ((transform.localPosition - target).sqrMagnitude < 0.0004f)
                opening = false;
        }

        if (Time.timeScale <= 0f || !InteractPressed()) return;
        CachePlayerCamera();
        if (playerCamera == null) return;
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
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
        if (Time.timeScale <= 0f) return;
        CachePlayerCamera();
        if (playerCamera == null) return;
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, 5f) ||
            hit.collider.GetComponentInParent<BlackwaterFacilityDoor>() != this) return;

        EnsurePromptStyle();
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
            prompt += "\n" + statusMessage;

        GUI.Box(new Rect(Screen.width * 0.18f, Screen.height * 0.76f,
            Screen.width * 0.64f, 72f), prompt, promptStyle);
    }
}
