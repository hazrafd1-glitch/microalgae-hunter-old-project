using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BlackwaterEvidenceTerminal : MonoBehaviour
{
    public static bool EvidenceRecovered { get; private set; }
    private bool panelOpen;
    private float previousTimeScale = 1f;
    private CursorLockMode previousLock;
    private bool previousVisible;

    private void Update()
    {
        if (panelOpen)
        {
            if (InteractPressed()) ClosePanel();
            return;
        }
        if (Time.timeScale <= 0f || !InteractPressed() || !BlackwaterFacilityDoor.IsOpen)
            return;

        Camera cam = Camera.main;
        if (cam == null) return;
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, 4f) &&
            hit.collider.GetComponentInParent<BlackwaterEvidenceTerminal>() == this)
            OpenPanel();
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
        previousTimeScale = Time.timeScale;
        previousLock = Cursor.lockState;
        previousVisible = Cursor.visible;
        panelOpen = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ClosePanel()
    {
        panelOpen = false;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousLock;
        Cursor.visible = previousVisible;
    }

    private void OnGUI()
    {
        if (!panelOpen)
        {
            if (Time.timeScale > 0f && BlackwaterFacilityDoor.IsOpen)
            {
                Camera cam = Camera.main;
                if (cam != null)
                {
                    Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                    if (Physics.Raycast(ray, out RaycastHit hit, 4f) &&
                        hit.collider.GetComponentInParent<BlackwaterEvidenceTerminal>() == this)
                        GUI.Box(new Rect(Screen.width * 0.3f, Screen.height * 0.78f,
                            Screen.width * 0.4f, 42f), "[E] RECOVER BLACKWATER FIELD LOG");
                }
            }
            return;
        }

        float width = Mathf.Min(650f, Screen.width - 32f);
        float height = Mathf.Min(430f, Screen.height - 32f);
        Rect panel = new Rect((Screen.width - width) * 0.5f,
            (Screen.height - height) * 0.5f, width, height);
        GUI.Box(panel, GUIContent.none);
        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 23,
            fontStyle = FontStyle.Bold
        };
        title.normal.textColor = new Color(1f, 0.3f, 0.22f);
        GUI.Label(new Rect(panel.x + 20f, panel.y + 18f, width - 40f, 36f),
            "BLACKWATER  |  RECOVERED FIELD LOG", title);
        GUIStyle body = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
            fontSize = 15,
            alignment = TextAnchor.UpperLeft
        };
        string evidence = "FILE: BW-07 / RESTRICTED

" +
            "The research team reported uncontrolled growth in an engineered culture system after a containment and power-management failure. The last transmission requests evacuation and independent review of the facility records.

" +
            "RECOVERED CLUES
• Three culture vessels were isolated from the main system.
• A backup power relay was manually disabled.
• The team left a second set of records below the facility.

" +
            "NEXT OBJECTIVE
Search the lower access area for the missing researchers and transmit this field log to GREEN LAB.

" +
            "STORY NOTE
This document and the engineered-culture incident are fictional game narrative. They are not a real Sarawak research record or a claim about actual microalgae facilities.";
        GUI.Label(new Rect(panel.x + 28f, panel.y + 70f, width - 56f, height - 135f), evidence, body);
        if (GUI.Button(new Rect(panel.x + width * 0.28f, panel.yMax - 48f,
            width * 0.44f, 34f), EvidenceRecovered ? "CLOSE FIELD LOG" : "RECOVER LOG & CLOSE"))
        {
            EvidenceRecovered = true;
            ClosePanel();
        }
    }

    private void OnDisable()
    {
        if (panelOpen) ClosePanel();
    }
}
