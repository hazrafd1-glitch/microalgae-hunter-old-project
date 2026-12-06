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
    private bool recorded;

    private void Update()
    {
        if (recorded || Time.timeScale <= 0f) return;
        if (boat == null) boat = FindFirstObjectByType<SarawakResearchBoatController>();
        if (boat == null || !boat.IsOccupied || Camera.main == null) return;
        if (Vector3.Distance(Camera.main.transform.position, transform.position) > interactionDistance) return;
        if (ObservePressed())
        {
            CollectAlgae.RecordRiverTransect(stationId, stationName, habitatNote);
            recorded = true;
        }
    }

    private bool ObservePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.vKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.V);
#endif
    }

    private void OnGUI()
    {
        if (recorded || Time.timeScale <= 0f) return;
        if (boat == null) boat = FindFirstObjectByType<SarawakResearchBoatController>();
        if (boat == null || !boat.IsOccupied || Camera.main == null) return;
        if (Vector3.Distance(Camera.main.transform.position, transform.position) > interactionDistance) return;

        GUI.Box(new Rect(Screen.width * 0.5f - 190f, Screen.height - 145f, 380f, 54f),
            "RIVER TRANSECT  |  " + stationName + "\nPress V to log habitat observation");
    }
}
