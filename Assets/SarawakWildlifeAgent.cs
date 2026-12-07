using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Gentle ambient wildlife movement. Animals roam locally and are observation-only;
/// they do not attack, chase or require NavMesh.
/// </summary>
public class SarawakWildlifeAgent : MonoBehaviour
{
    [Min(1f)] public float roamRadius = 12f;
    [Min(0.1f)] public float moveSpeed = 1.4f;
    [Min(0.1f)] public float turnSpeed = 3f;
    [Min(1f)] public float pauseMin = 2f;
    [Min(1f)] public float pauseMax = 6f;
    public bool useTerrainHeight = true;
    [Header("Field Guide")]
    [Tooltip("Stable identity for this individual in the field journal. Leave blank to use this GameObject name.")]
    public string persistentObservationId = "";
    public string commonName = "Wildlife";
    public string scientificName = "Species not recorded";
    [TextArea] public string observationNote = "Observe quietly from a respectful distance.";
    [Min(1f)] public float observationDistance = 14f;
    [Min(1f)] public float observationRayDistance = 30f;

    private Vector3 home;
    private Vector3 destination;
    private float pauseUntil;
    private Terrain terrain;
    private float seed;
    private bool observationLogged;
    private int observationLoggedExpeditionGeneration = -1;
    private Transform playerTransform;
    private Camera playerCamera;
    private FieldVehicleController vehicleController;
    private SarawakResearchBoatController researchBoatController;
    private bool sceneReferencesSearched;
    private float nextReferenceRetryTime;
    private bool showObservationPrompt;
    private Vector2 observationPromptPosition;
    private string observationPromptText;

    private void Start()
    {
        CacheSceneReferences();
        home = transform.position;
        destination = home;
        seed = Random.value * 10f;
        pauseUntil = Time.time + Random.Range(0.5f, 2f);
    }

    private void Update()
    {
        showObservationPrompt = false;
        if (Time.timeScale <= 0f) return;
        CacheSceneReferences();
        UpdateObservationPrompt();
        TryLogObservation();
        if (Time.time < pauseUntil) return;

        Vector3 flatTarget = destination - transform.position;
        flatTarget.y = 0f;
        if (flatTarget.sqrMagnitude < 1.2f)
        {
            ChooseDestination();
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(flatTarget.normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        Vector3 next = Vector3.MoveTowards(transform.position, destination, moveSpeed * Time.deltaTime);
        if (useTerrainHeight && terrain != null)
            next.y = terrain.SampleHeight(next) + terrain.transform.position.y;
        transform.position = next;
        float bob = Mathf.Sin(Time.time * 3f + seed) * 0.025f;
        transform.position = new Vector3(transform.position.x, next.y + bob, transform.position.z);
    }

    private void UpdateObservationPrompt()
    {
        if (string.IsNullOrEmpty(commonName) || playerTransform == null || playerCamera == null)
            return;

        Vector3 observerPosition = GetObserverPosition();
        float observationDistanceSqr = observationDistance * observationDistance;
        if ((observerPosition - transform.position).sqrMagnitude > observationDistanceSqr)
            return;
        if (!IsTargetedByPlayerCamera())
            return;

        Vector3 screen = playerCamera.WorldToScreenPoint(transform.position + Vector3.up * 1.9f);
        if (screen.z <= 0f) return;

        observationPromptPosition = new Vector2(
            Mathf.Clamp(screen.x - 132f, 8f, Screen.width - 272f),
            Mathf.Clamp(Screen.height - screen.y - 72f, 80f, Mathf.Max(80f, Screen.height - 116f)));
        observationPromptText = commonName + "\n" + scientificName +
            "\n" + observationNote + "\nHabitat context only — not a microalgae or water-quality test." +
            (observationLogged
                ? "\nALREADY LOGGED THIS EXPEDITION"
                : "\nV  LOG OBSERVATION  |  Keep a respectful distance");
        showObservationPrompt = true;
    }

    private void OnGUI()
    {
        if (Time.timeScale <= 0f || !showObservationPrompt) return;
        GUI.Box(new Rect(observationPromptPosition.x, observationPromptPosition.y, 264f, 104f),
            observationPromptText);
    }

    private void CacheSceneReferences()
    {
        bool referencesComplete = playerTransform != null && playerCamera != null &&
            vehicleController != null && researchBoatController != null && terrain != null;
        if (sceneReferencesSearched && (referencesComplete || Time.unscaledTime < nextReferenceRetryTime))
            return;

        sceneReferencesSearched = true;
        nextReferenceRetryTime = Time.unscaledTime + 2f;

        if (playerTransform == null)
        {
            GameObject player = GameObject.Find("Sarawak Field Player");
            if (player != null) playerTransform = player.transform;
        }
        if (playerCamera == null || !playerCamera.gameObject.activeInHierarchy)
        {
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
                playerCamera = mainCamera;
        }
        if (vehicleController == null)
            vehicleController = Object.FindFirstObjectByType<FieldVehicleController>();
        if (researchBoatController == null)
            researchBoatController = Object.FindFirstObjectByType<SarawakResearchBoatController>();
        if (terrain == null)
            terrain = Object.FindFirstObjectByType<Terrain>();
    }

    private Vector3 GetObserverPosition()
    {
        if (researchBoatController != null && researchBoatController.IsOccupied)
            return researchBoatController.transform.position;
        if (vehicleController != null && vehicleController.IsOccupied)
            return vehicleController.transform.position;
        return playerTransform != null ? playerTransform.position :
            (playerCamera != null ? playerCamera.transform.position : transform.position);
    }

    private void TryLogObservation()
    {
        int currentExpedition = CollectAlgae.CurrentExpeditionGeneration;
        if (observationLoggedExpeditionGeneration != currentExpedition)
        {
            observationLogged = false;
            observationLoggedExpeditionGeneration = currentExpedition;
        }
        if (observationLogged || !ObservationPressed()) return;
        CacheSceneReferences();
        if (playerCamera == null || !IsTargetedByPlayerCamera()) return;
        Vector3 observerPosition = GetObserverPosition();
        float observationDistanceSqr = observationDistance * observationDistance;
        if ((observerPosition - transform.position).sqrMagnitude > observationDistanceSqr)
            return;

        string stableObservationId = !string.IsNullOrWhiteSpace(persistentObservationId)
            ? persistentObservationId.Trim()
            : gameObject.name.Trim();
        if (string.IsNullOrWhiteSpace(stableObservationId))
            stableObservationId = commonName.Trim() + "-" + Mathf.RoundToInt(transform.position.x * 10f) + "-" +
                Mathf.RoundToInt(transform.position.z * 10f);
        string record = "OBSERVATION ID: " + stableObservationId + "\n" +
            commonName + " (" + scientificName + "): " + observationNote +
            " Habitat context only; this sighting does not identify microalgae or establish water quality. " +
            "Observed from a respectful distance; no specimen collected.";
        CollectAlgae.RecordWildlifeObservation(record);
        observationLogged = true;
        observationLoggedExpeditionGeneration = currentExpedition;
    }

    private bool IsTargetedByPlayerCamera()
    {
        if (playerCamera == null) return false;
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, observationRayDistance))
            return false;
        return hit.collider.GetComponentInParent<SarawakWildlifeAgent>() == this;
    }

    private bool ObservationPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.vKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.V);
#endif
    }

    private void ChooseDestination()
    {
        Vector2 offset = Random.insideUnitCircle * roamRadius;
        destination = home + new Vector3(offset.x, 0f, offset.y);
        if (useTerrainHeight && terrain != null)
            destination.y = terrain.SampleHeight(destination) + terrain.transform.position.y;
        pauseUntil = Time.time + Random.Range(pauseMin, pauseMax);
    }
}
