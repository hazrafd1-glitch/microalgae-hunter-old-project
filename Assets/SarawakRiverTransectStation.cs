using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Optional boat-based habitat transect stop. Logs a contextual observation only;
/// it does not collect water or claim a measured environmental result.
/// </summary>
public class SarawakRiverTransectStation : MonoBehaviour
{
    public string stationId = "RIVER-01";
    public string stationName = "Upper Canopy Reach";
    [TextArea(2, 3)] public string habitatNote = "Shaded freshwater reach.";
    [Min(1f)] public float interactionDistance = 13f;

    private SarawakResearchBoatController boat;
    private Camera playerCamera;
    private bool recorded;
    private int recordedExpeditionGeneration = -1;

    private void Start()
    {
        boat = FindFirstObjectByType<SarawakResearchBoatController>();
        playerCamera = Camera.main;
    }

    private void Update()
    {
        int currentGeneration = CollectAlgae.CurrentExpeditionGeneration;
        if (recordedExpeditionGeneration != currentGeneration)
        {
            recordedExpeditionGeneration = currentGeneration;
            recorded = false;
        }
        if (recorded || Time.timeScale <= 0f) return;
        if (boat == null || !boat.IsOccupied || playerCamera == null) return;
        if (Vector3.Distance(boat.transform.position, transform.position) > interactionDistance) return;
        if (ObservePressed())
        {
            CollectAlgae.RecordRiverTransect(stationId, stationName, habitatNote);
            recorded = true;
        }
    }

    private bool ObservePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.B);
#endif
    }

    private void OnGUI()
    {
        if (recorded || Time.timeScale <= 0f) return;
        if (boat == null || !boat.IsOccupied || playerCamera == null) return;
        if (Vector3.Distance(boat.transform.position, transform.position) > interactionDistance) return;

        GUI.Box(new Rect(Screen.width * 0.5f - 190f, Screen.height - 145f, 380f, 54f),
            "RIVER TRANSECT  |  " + stationName + "\nPress B to log habitat transect");
    }
}
