using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight schematic navigation map for the 600 m Sarawak open-world field.
/// M toggles a full map; a compact orientation map remains visible while exploring.
/// </summary>
public class SarawakWorldMap : MonoBehaviour
{
    [Min(100f)] public float worldHalfExtent = 300f;
    public bool showMiniMap = true;
    private bool expanded;
    private FieldVehicleController vehicle;
    private SarawakResearchBoatController boat;

    private void Start()
    {
        // Resolve transport references once; OnGUI can run several times per frame.
        vehicle = FindFirstObjectByType<FieldVehicleController>();
        boat = FindFirstObjectByType<SarawakResearchBoatController>();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (MapPressed()) expanded = !expanded;
    }

    private bool MapPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.M);
#endif
    }

    private void OnGUI()
    {
        if (Time.timeScale <= 0f || !showMiniMap) return;

        float width = expanded ? Mathf.Min(560f, Screen.width - 32f) : 218f;
        float height = expanded ? Mathf.Min(500f, Screen.height - 32f) : 174f;
        float x = expanded ? (Screen.width - width) * 0.5f : Screen.width - width - 18f;
        float y = expanded ? (Screen.height - height) * 0.5f : 18f;
        Rect panel = new Rect(x, y, width, height);
        GUI.Box(panel, GUIContent.none);

        GUIStyle title = new GUIStyle(GUI.skin.label)
        {
            fontSize = expanded ? 18 : 12,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft
        };
        title.normal.textColor = Color.white;
        GUI.Label(new Rect(x + 10f, y + 5f, width - 20f, 24f),
            expanded ? "SARAWAK FIELD MAP  |  M CLOSES" : "FIELD MAP  |  M EXPAND", title);

        Rect map = new Rect(x + 12f, y + 32f, width - 24f, height - 44f);
        GUI.Box(map, GUIContent.none);
        DrawMarker(map, new Vector3(0f, 0f, 35f), "FIELD OUTPOST", new Color(0.95f, 0.82f, 0.35f), expanded);
        DrawMarker(map, new Vector3(92f, 0f, -105f), "GREEN LAB", new Color(0.32f, 1f, 0.62f), expanded);
        DrawMarker(map, new Vector3(-145f, 0f, 170f), "BLACKWATER", new Color(1f, 0.42f, 0.32f), expanded);
        DrawMarker(map, new Vector3(61f, 0f, 91f), "RIVER JETTY", new Color(0.45f, 0.82f, 1f), expanded);
        bool inVehicle = vehicle != null && vehicle.IsOccupied;
        bool inBoat = boat != null && boat.IsOccupied;
        Vector3 playerMapPosition = inVehicle ? vehicle.transform.position :
            inBoat ? boat.transform.position : transform.position;
        string playerLabel = inVehicle ? "YOU / 4x4" : inBoat ? "YOU / SKIFF" : "YOU";
        DrawMarker(map, playerMapPosition, playerLabel, Color.white, expanded);
        if (expanded)
        {
            GUIStyle note = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true };
            note.normal.textColor = new Color(0.78f, 0.88f, 0.84f);
            GUI.Label(new Rect(x + 14f, y + height - 29f, width - 28f, 20f),
                "Schematic navigation only • explore trails and landmarks to find field sites.", note);
        }
    }

    private void DrawMarker(Rect map, Vector3 world, string label, Color color, bool showLabel)
    {
        float nx = Mathf.InverseLerp(-worldHalfExtent, worldHalfExtent, world.x);
        float nz = Mathf.InverseLerp(-worldHalfExtent, worldHalfExtent, world.z);
        float px = map.x + nx * map.width;
        float py = map.yMax - nz * map.height;
        Color previous = GUI.color;
        GUI.color = color;
        float size = label.StartsWith("YOU") ? 11f : 8f;
        GUI.DrawTexture(new Rect(px - size * 0.5f, py - size * 0.5f, size, size), Texture2D.whiteTexture);
        GUI.color = previous;

        if (!showLabel) return;
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold };
        style.normal.textColor = color;
        GUI.Label(new Rect(px + 7f, py - 9f, 112f, 18f), label, style);
    }
}
