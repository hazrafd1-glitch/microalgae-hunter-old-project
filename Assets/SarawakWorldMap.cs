using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight field navigation map with a live next-objective waypoint and heading cue.
/// M toggles the expanded map; the compact map and compass remain visible during play.
/// </summary>
public class SarawakWorldMap : MonoBehaviour
{
    [Min(100f)] public float worldHalfExtent = 300f;
    public bool showMiniMap = true;
    private bool expanded;
    private FieldVehicleController vehicle;
    private SarawakResearchBoatController boat;
    private GUIStyle titleStyle;
    private GUIStyle labelStyle;
    private GUIStyle compassStyle;
    private GUIStyle objectiveStyle;

    private void Start()
    {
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

    private Vector3 GetPlayerPosition()
    {
        bool inVehicle = vehicle != null && vehicle.IsOccupied;
        bool inBoat = boat != null && boat.IsOccupied;
        return inVehicle ? vehicle.transform.position : inBoat ? boat.transform.position : transform.position;
    }

    private static HashSet<string> GetRecordedHabitats(string[] records)
    {
        HashSet<string> habitats = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        if (records == null) return habitats;

        foreach (string record in records)
        {
            if (string.IsNullOrEmpty(record)) continue;
            string[] lines = record.Split('\n');
            foreach (string line in lines)
            {
                const string prefix = "HABITAT:";
                if (!line.StartsWith(prefix, System.StringComparison.OrdinalIgnoreCase))
                    continue;

                string habitat = line.Substring(prefix.Length).Trim();
                if (!string.IsNullOrEmpty(habitat))
                    habitats.Add(habitat);
                break;
            }
        }

        return habitats;
    }

    private bool TryGetNextObjective(out Vector3 target, out string label)
    {
        target = new Vector3(0f, 0f, 35f);
        label = "FIELD OUTPOST";

        if (!MicroscopeStation.ResearchPrerequisitesComplete)
        {
            string[] securedRecords = CollectAlgae.GetCurrentExpeditionSampleRecords();
            int habitatCount = CollectAlgae.CountDistinctHabitats(securedRecords);
            int reviewedCount = MicroscopeStation.GetExpeditionAnalysedSampleCount();

            // Once three habitats are documented, stop sending the player to
            // collect more samples and direct them to GREEN LAB for slide review.
            if (securedRecords.Length >= 3 && habitatCount >= 3 && reviewedCount < 3)
            {
                MicroscopeStation lab = FindFirstObjectByType<MicroscopeStation>();
                target = lab != null ? lab.transform.position : new Vector3(92f, 0f, -105f);
                label = "GREEN LAB: REVIEW SPECIMEN SLIDES";
                return true;
            }

            // Prefer an unvisited habitat. A nearby specimen from a habitat already
            // represented in the expedition log must not keep pulling the player away
            // from the three-distinct-habitats campaign requirement.
            HashSet<string> recordedHabitats = GetRecordedHabitats(securedRecords);
            CollectAlgae[] samples = FindObjectsByType<CollectAlgae>(FindObjectsSortMode.None);
            CollectAlgae nearestNewHabitat = null;
            CollectAlgae nearestAny = null;
            float nearestNewHabitatDistance = float.MaxValue;
            float nearestAnyDistance = float.MaxValue;
            Vector3 player = GetPlayerPosition();
            foreach (CollectAlgae sample in samples)
            {
                if (sample == null || sample.IsCollected) continue;
                float distance = (sample.transform.position - player).sqrMagnitude;
                if (distance < nearestAnyDistance)
                {
                    nearestAnyDistance = distance;
                    nearestAny = sample;
                }

                string habitat = string.IsNullOrWhiteSpace(sample.habitatType)
                    ? string.Empty : sample.habitatType.Trim();
                if (string.IsNullOrEmpty(habitat) || recordedHabitats.Contains(habitat))
                    continue;

                if (distance < nearestNewHabitatDistance)
                {
                    nearestNewHabitatDistance = distance;
                    nearestNewHabitat = sample;
                }
            }

            CollectAlgae nextSample = nearestNewHabitat != null ? nearestNewHabitat : nearestAny;
            if (nextSample != null)
            {
                target = nextSample.transform.position;
                label = nearestNewHabitat != null
                    ? "NEW HABITAT: " + nextSample.habitatType + " / " + nextSample.sampleName
                    : "FIELD SITE: " + nextSample.sampleName;
                return true;
            }
            MicroscopeStation station = FindFirstObjectByType<MicroscopeStation>();
            if (securedRecords.Length >= 3 && station != null)
            {
                target = station.transform.position;
                label = "GREEN LAB: REVIEW SPECIMENS";
                return true;
            }
            label = "FIELD SITES";
            return true;
        }

        if (!BlackwaterEvidenceTerminal.EvidenceTransmitted ||
            !BlackwaterRescueScientist.AllResearchersRescued)
        {
            BlackwaterEvidenceTerminal terminal = FindFirstObjectByType<BlackwaterEvidenceTerminal>();
            if (!BlackwaterEvidenceTerminal.EvidenceTransmitted && terminal != null)
            {
                target = terminal.transform.position;
                label = "BLACKWATER: FIELD EVIDENCE";
                return true;
            }
            BlackwaterRescueScientist[] researchers = FindObjectsByType<BlackwaterRescueScientist>(FindObjectsSortMode.None);
            BlackwaterRescueScientist nearestRescue = null;
            float nearestRescueDistance = float.MaxValue;
            Vector3 currentPosition = GetPlayerPosition();
            foreach (BlackwaterRescueScientist researcher in researchers)
            {
                if (researcher == null || researcher.IsRescued) continue;
                float distance = (researcher.transform.position - currentPosition).sqrMagnitude;
                if (distance < nearestRescueDistance)
                {
                    nearestRescueDistance = distance;
                    nearestRescue = researcher;
                }
            }
            if (nearestRescue != null)
            {
                target = nearestRescue.transform.position;
                label = "RESCUE: " + nearestRescue.name;
                return true;
            }
            target = new Vector3(-145f, 0f, 170f);
            label = "BLACKWATER FACILITY";
            return true;
        }

        if (!MicroscopeStation.CampaignDebriefFiled)
        {
            MicroscopeStation lab = FindFirstObjectByType<MicroscopeStation>();
            target = lab != null ? lab.transform.position : new Vector3(92f, 0f, -105f);
            label = "GREEN LAB: FILE DEBRIEF";
            return true;
        }

        if (!BlackwaterDirectorEncounter.IsDirectorSecured)
        {
            BlackwaterDirectorEncounter director = FindFirstObjectByType<BlackwaterDirectorEncounter>();
            target = director != null ? director.transform.position : new Vector3(-145f, 0f, 170f);
            label = "BLACKWATER: FINAL REVIEW";
            return true;
        }

        label = "EXPEDITION COMPLETE";
        target = GetPlayerPosition();
        return false;
    }

    private void EnsureStyles()
    {
        if (titleStyle != null) return;
        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold };
        titleStyle.normal.textColor = new Color(0.55f, 1f, 0.82f);
        labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold };
        labelStyle.normal.textColor = Color.white;
        compassStyle = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 13, fontStyle = FontStyle.Bold };
        compassStyle.normal.textColor = new Color(0.94f, 0.98f, 0.96f);
        objectiveStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold, wordWrap = true };
        objectiveStyle.normal.textColor = new Color(0.92f, 0.96f, 0.92f);
    }

    private void OnGUI()
    {
        if (Time.timeScale <= 0f || !showMiniMap) return;
        EnsureStyles();

        float width = expanded ? Mathf.Min(560f, Screen.width - 32f) : 224f;
        float height = expanded ? Mathf.Min(500f, Screen.height - 32f) : 184f;
        float x = expanded ? (Screen.width - width) * 0.5f : Screen.width - width - 18f;
        float y = expanded ? (Screen.height - height) * 0.5f : 18f;
        Rect panel = new Rect(x, y, width, height);
        Color previousPanelColor = GUI.color;
        GUI.color = new Color(0.045f, 0.075f, 0.075f, 0.93f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = previousPanelColor;
        GUI.Label(new Rect(x + 10f, y + 5f, width - 20f, 22f),
            expanded ? "SARAWAK FIELD MAP  |  M CLOSES" : "FIELD MAP  |  M EXPAND", titleStyle);

        Rect map = new Rect(x + 12f, y + 31f, width - 24f, height - 44f);
        GUI.Box(map, GUIContent.none);
        // Fixed world orientation: map top is north (+Z), map right is east (+X).
        GUI.Label(new Rect(map.center.x - 28f, map.yMin + 2f, 56f, 16f), "N  ↑", labelStyle);
        GUI.Label(new Rect(map.center.x - 28f, map.yMax - 18f, 56f, 16f), "S  ↓", labelStyle);
        GUI.Label(new Rect(map.xMin + 3f, map.center.y - 8f, 34f, 16f), "W ←", labelStyle);
        GUI.Label(new Rect(map.xMax - 36f, map.center.y - 8f, 34f, 16f), "→ E", labelStyle);
        DrawMarker(map, new Vector3(0f, 0f, 35f), "FIELD OUTPOST", new Color(0.95f, 0.82f, 0.35f), expanded);
        DrawMarker(map, new Vector3(92f, 0f, -105f), "GREEN LAB", new Color(0.32f, 1f, 0.62f), expanded);
        DrawMarker(map, new Vector3(-145f, 0f, 170f), "BLACKWATER", new Color(1f, 0.42f, 0.32f), expanded);
        DrawMarker(map, new Vector3(61f, 0f, 91f), "RIVER JETTY", new Color(0.45f, 0.82f, 1f), expanded);

        Vector3 player = GetPlayerPosition();
        bool hasTarget = TryGetNextObjective(out Vector3 target, out string objective);
        if (hasTarget)
        {
            DrawRouteLine(map, player, target);
            DrawMarker(map, target, "NEXT", new Color(1f, 0.92f, 0.35f), true);
        }
        DrawMarker(map, player, "YOU", Color.white, expanded);
        DrawPlayerHeading(map, player);

        if (expanded)
        {
            GUI.Label(new Rect(x + 14f, y + height - 29f, width - 28f, 22f),
                hasTarget ? "NEXT  /  " + objective + "  •  Gold = destination | White = you | map top = North." : objective, objectiveStyle);
        }

        DrawCompass(player, hasTarget ? target : player, hasTarget ? objective : "EXPEDITION COMPLETE");
    }

    private void DrawCompass(Vector3 player, Vector3 target, string objective)
    {
        Camera camera = GetComponentInChildren<Camera>();
        if (camera == null) camera = Camera.main;
        if (camera == null) return;

        float width = Mathf.Min(430f, Screen.width - 32f);
        float x = (Screen.width - width) * 0.5f;
        Rect panel = new Rect(x, 16f, width, 42f);
        GUI.Box(panel, GUIContent.none);
        Vector3 direction = target - player;
        direction.y = 0f;
        float bearing = direction.sqrMagnitude > 0.01f
            ? Vector3.SignedAngle(camera.transform.forward, direction.normalized, Vector3.up)
            : 0f;
        string arrow = direction.sqrMagnitude > 0.01f ? (bearing >= 0f ? "➤" : "➤") : "•";
        GUIUtility.RotateAroundPivot(bearing, new Vector2(x + 24f, 37f));
        GUI.Label(new Rect(x + 9f, 18f, 30f, 36f), arrow, compassStyle);
        GUIUtility.RotateAroundPivot(-bearing, new Vector2(x + 24f, 37f));

        float distance = direction.magnitude;
        GUI.Label(new Rect(x + 46f, 18f, width - 58f, 18f),
            "NEXT OBJECTIVE  •  " + objective, labelStyle);
        GUI.Label(new Rect(x + 46f, 36f, width - 58f, 16f),
            (distance < 1f ? "DESTINATION REACHED" : distance.ToString("0") + " m  •  turn toward the gold marker"),
            labelStyle);
    }

    private void DrawPlayerHeading(Rect map, Vector3 player)
    {
        Camera camera = GetComponentInChildren<Camera>();
        if (camera == null) camera = Camera.main;
        if (camera == null) return;

        Vector3 heading = camera.transform.forward;
        heading.y = 0f;
        if (heading.sqrMagnitude < 0.001f) return;
        Vector2 start = WorldToMap(map, player);
        Vector2 end = WorldToMap(map, player + heading.normalized * 24f);
        Vector2 delta = end - start;
        float length = delta.magnitude;
        if (length < 1f) return;

        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        Color previous = GUI.color;
        GUI.color = Color.white;
        GUIUtility.RotateAroundPivot(angle, (start + end) * 0.5f);
        GUI.DrawTexture(new Rect((start.x + end.x) * 0.5f - length * 0.5f,
            (start.y + end.y) * 0.5f - 1.5f, length, 3f), Texture2D.whiteTexture);
        GUIUtility.RotateAroundPivot(-angle, (start + end) * 0.5f);
        GUI.color = previous;
    }

    private void DrawRouteLine(Rect map, Vector3 from, Vector3 to)
    {
        Vector2 a = WorldToMap(map, from);
        Vector2 b = WorldToMap(map, to);
        Vector2 delta = b - a;
        float length = delta.magnitude;
        if (length < 2f) return;
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        Color previous = GUI.color;
        GUI.color = new Color(1f, 0.84f, 0.28f, 0.8f);
        GUIUtility.RotateAroundPivot(angle, (a + b) * 0.5f);
        GUI.DrawTexture(new Rect((a.x + b.x) * 0.5f - length * 0.5f,
            (a.y + b.y) * 0.5f - 1f, length, 2f), Texture2D.whiteTexture);
        GUIUtility.RotateAroundPivot(-angle, (a + b) * 0.5f);
        GUI.color = previous;
    }

    private Vector2 WorldToMap(Rect map, Vector3 world)
    {
        float nx = Mathf.InverseLerp(-worldHalfExtent, worldHalfExtent, world.x);
        float nz = Mathf.InverseLerp(-worldHalfExtent, worldHalfExtent, world.z);
        return new Vector2(map.x + nx * map.width, map.yMax - nz * map.height);
    }

    private void DrawMarker(Rect map, Vector3 world, string label, Color color, bool showLabel)
    {
        Vector2 rawPoint = WorldToMap(map, world);
        const float inset = 9f;
        Vector2 point = new Vector2(
            Mathf.Clamp(rawPoint.x, map.xMin + inset, map.xMax - inset),
            Mathf.Clamp(rawPoint.y, map.yMin + inset, map.yMax - inset));
        bool isAtMapEdge = (point - rawPoint).sqrMagnitude > 0.5f;
        Color previous = GUI.color;
        GUI.color = color;
        float size = label == "YOU" ? 11f : label == "NEXT" ? 10f : 7f;
        GUI.DrawTexture(new Rect(point.x - size * 0.5f, point.y - size * 0.5f, size, size), Texture2D.whiteTexture);
        GUI.color = previous;
        if (!showLabel) return;
        string displayLabel = isAtMapEdge ? label + "  (EDGE)" : label;
        GUI.Label(new Rect(point.x + 7f, point.y - 9f, 124f, 18f), displayLabel, labelStyle);
    }
}
