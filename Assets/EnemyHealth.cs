using UnityEngine;
using System.Collections;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Non-lethal BLACKWATER security-threat controller.
/// Human security can be captured after being disrupted or incapacitated;
/// security drones can be disabled. This component never destroys a living target.
/// </summary>
public class EnemyHealth : MonoBehaviour
{
    public enum ThreatType
    {
        HumanSecurity,
        SecurityDrone
    }

    [Header("Threat identity")]
    public ThreatType threatType = ThreatType.HumanSecurity;
    public string targetLabel = "BLACKWATER SECURITY";
    [Tooltip("Human security should be captured. Drones should be disabled instead.")]
    public bool requiresCapture = true;

    [Header("Resilience")]
    [Min(1f)] public float health = 100f;
    [Min(0.1f)] public float captureDistance = 3f;

    [Header("Movement")]
    [Min(0f)] public float moveSpeed = 3.5f;
    [Min(0f)] public float chaseRange = 15f;
    [Min(0f)] public float attackRange = 2f;
    [Min(0.1f)] public float obstacleProbeDistance = 2.2f;
    [Min(0.1f)] public float obstacleProbeRadius = 0.38f;
    [Range(0f, 1f)] public float avoidanceStrength = 0.78f;
    [Min(0f)] public float investigateDuration = 4f;
    [Min(0f)] public float patrolRadius = 3.5f;
    [Range(1.1f, 3f)] public float patrolLeashMultiplier = 1.8f;
    [Range(0.1f, 1f)] public float patrolSpeedMultiplier = 0.42f;
    [Min(0f)] public float patrolPause = 1.4f;
    [Min(0f)] public float radioAlertRadius = 22f;

    [Header("Attack")]
    [Min(0f)] public float attackDamage = 12f;
    [Min(0.1f)] public float attackCooldown = 1.2f;

    [Header("Archetype tuning")]
    [Tooltip("Security drones move faster than human guards but deal less damage per contact.")]
    [Range(1f, 2f)] public float droneMovementMultiplier = 1.3f;
    [Range(0.25f, 1f)] public float droneDamageMultiplier = 0.65f;
    [Range(0.5f, 1f)] public float droneAttackRangeMultiplier = 0.8f;

    private Transform player;
    private Renderer[] threatRenderers;
    private Color[] originalColors;
    private Collider[] threatColliders;
    private bool[] originalColliderStates;
    private Vector3 authoredPosition;
    private Quaternion authoredRotation;
    private Coroutine hitFlashRoutine;
    private Coroutine disruptionRoutine;
    private bool isDisrupted;
    private bool isIncapacitated;
    private bool isResolved;
    private bool hasLineOfSight;
    private float maximumHealth = 100f;
    private float nextAttackTime;
    private Vector3 lastKnownPlayerPosition;
    private float lastSeenTime = -999f;
    private bool hasLastKnownPosition;
    private bool isInvestigating;
    private Vector3 patrolOrigin;
    private Vector3 patrolDestination;
    private float nextPatrolMoveTime;
    private bool returningToPatrol;
    private bool receivedRadioAlert;
    private GUIStyle interactionStyle;
    private GUIStyle encounterPromptStyle;
    private int cachedHudWidth = -1;
    private int cachedHudHeight = -1;

    public bool IsResolved { get { return isResolved; } }
    public static int ResolvedThreatCount { get; private set; }

    /// <summary>
    /// Restores every loaded BLACKWATER threat for a fresh expedition without
    /// reloading the field scene. Human guards remain capture objectives; drones
    /// remain disable objectives.
    /// </summary>
    public static void ResetCampaignThreats()
    {
        ResolvedThreatCount = 0;
        EnemyHealth[] threats = Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        foreach (EnemyHealth threat in threats)
        {
            if (threat == null) continue;
            threat.ResetForNewExpedition();
        }
    }

    private void ResetForNewExpedition()
    {
        StopAllCoroutines();
        hitFlashRoutine = null;
        disruptionRoutine = null;
        isDisrupted = false;
        isIncapacitated = false;
        isResolved = false;
        hasLineOfSight = false;
        hasLastKnownPosition = false;
        isInvestigating = false;
        returningToPatrol = false;
        receivedRadioAlert = false;
        lastKnownPlayerPosition = Vector3.zero;
        lastSeenTime = -999f;
        nextAttackTime = Time.time;
        health = maximumHealth;
        transform.position = authoredPosition;
        transform.rotation = authoredRotation;
        patrolOrigin = authoredPosition;
        ChoosePatrolDestination();

        if (threatColliders != null)
        {
            for (int i = 0; i < threatColliders.Length; i++)
                if (threatColliders[i] != null && originalColliderStates != null &&
                    i < originalColliderStates.Length)
                    threatColliders[i].enabled = originalColliderStates[i];
        }

        RestoreThreatColors();
        enabled = true;
    }

    private void Awake()
    {
        maximumHealth = Mathf.Max(1f, health);
        authoredPosition = transform.position;
        authoredRotation = transform.rotation;
        threatRenderers = GetComponentsInChildren<Renderer>(true);
        originalColors = new Color[threatRenderers.Length];
        threatColliders = GetComponentsInChildren<Collider>(true);
        originalColliderStates = new bool[threatColliders.Length];
        for (int i = 0; i < threatColliders.Length; i++)
            originalColliderStates[i] = threatColliders[i] != null && threatColliders[i].enabled;

        for (int i = 0; i < threatRenderers.Length; i++)
        {
            if (threatRenderers[i] != null && threatRenderers[i].material != null)
                originalColors[i] = threatRenderers[i].material.color;
        }

        if (threatType == ThreatType.SecurityDrone)
        {
            requiresCapture = false;
            moveSpeed *= Mathf.Max(1f, droneMovementMultiplier);
            attackDamage *= Mathf.Clamp(droneDamageMultiplier, 0.25f, 1f);
            attackRange *= Mathf.Clamp(droneAttackRangeMultiplier, 0.5f, 1f);
            patrolSpeedMultiplier = Mathf.Clamp01(patrolSpeedMultiplier * 1.15f);
        }
    }

    private void Start()
    {
        CachePlayer();
        patrolOrigin = transform.position;
        ChoosePatrolDestination();
    }

    private void Update()
    {
        if (isResolved || Time.timeScale <= 0f)
            return;

        if (player == null)
            CachePlayer();

        if (player == null)
            return;

        float distance = Vector3.Distance(player.position, transform.position);
        bool canInteract = CanResolve() && distance <= captureDistance && HasLineOfSight(distance);
        if (canInteract && InteractPressed())
        {
            ResolveThreat();
            return;
        }

        if (isIncapacitated || isDisrupted)
            return;

        Vector3 visibleTarget = new Vector3(player.position.x, transform.position.y, player.position.z);
        distance = Vector3.Distance(transform.position, visibleTarget);
        bool previouslyVisible = hasLineOfSight;
        hasLineOfSight = distance <= chaseRange && HasLineOfSight(distance);

        if (hasLineOfSight)
        {
            if (!previouslyVisible && threatType == ThreatType.HumanSecurity)
                BroadcastRadioAlert(visibleTarget);
            receivedRadioAlert = false;
            lastKnownPlayerPosition = visibleTarget;
            lastSeenTime = Time.time;
            hasLastKnownPosition = true;
            isInvestigating = false;
        }
        else
        {
            // A short search phase makes a threat react to losing sight instead of
            // freezing instantly. It never attacks while the player is behind cover.
            isInvestigating = hasLastKnownPosition && Time.time - lastSeenTime <= investigateDuration;
            if (!isInvestigating)
                hasLastKnownPosition = false;
        }

        if (hasLineOfSight && distance <= attackRange)
        {
            if (Time.time >= nextAttackTime)
            {
                PlayerHealth playerHealth = player.GetComponentInParent<PlayerHealth>();
                if (playerHealth == null)
                    playerHealth = player.gameObject.AddComponent<PlayerHealth>();

                playerHealth.TakeDamage(attackDamage);
                nextAttackTime = Time.time + attackCooldown;
            }
            return;
        }

        Vector3 movementTarget = hasLineOfSight ? visibleTarget : lastKnownPlayerPosition;
        Vector3 offset = movementTarget - transform.position;
        offset.y = 0f;
        if (offset.magnitude <= 0.65f)
        {
            if (!hasLineOfSight) isInvestigating = false;
            return;
        }

        if (hasLineOfSight || isInvestigating)
        {
            Vector3 desiredDirection = offset.normalized;
            Vector3 moveDirection = GetObstacleAvoidanceDirection(desiredDirection);
            if (moveDirection.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 6f * Time.deltaTime);
                float speed = isInvestigating ? moveSpeed * 0.72f : moveSpeed;
                transform.position += moveDirection * speed * Time.deltaTime;
            }
        }
        else
        {
            UpdatePatrol();
        }
    }

    /// <summary>
    /// Nearby human guards share a short radio alert when one guard first spots
    /// the player. Receivers investigate the last known position rather than
    /// magically gaining line of sight or immediately knowing the player's route.
    /// </summary>
    private void BroadcastRadioAlert(Vector3 position)
    {
        EnemyHealth[] nearbyThreats = Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        for (int i = 0; i < nearbyThreats.Length; i++)
        {
            EnemyHealth receiver = nearbyThreats[i];
            if (receiver == null || receiver == this || receiver.isResolved ||
                receiver.isIncapacitated || receiver.isDisrupted ||
                receiver.threatType != ThreatType.HumanSecurity)
                continue;

            float radius = Mathf.Max(0f, receiver.radioAlertRadius);
            if (Vector3.SqrMagnitude(receiver.transform.position - transform.position) > radius * radius)
                continue;

            receiver.ReceiveRadioAlert(position);
        }
    }

    private void ReceiveRadioAlert(Vector3 position)
    {
        lastKnownPlayerPosition = position;
        lastSeenTime = Time.time;
        hasLastKnownPosition = true;
        isInvestigating = true;
        receivedRadioAlert = true;
    }

    private void ChoosePatrolDestination()
    {
        Vector2 offset = Random.insideUnitCircle * Mathf.Max(0f, patrolRadius);
        patrolDestination = patrolOrigin + new Vector3(offset.x, 0f, offset.y);
        nextPatrolMoveTime = Time.time + Mathf.Max(0f, patrolPause);
    }

    private void UpdatePatrol()
    {
        if (patrolRadius <= 0.05f || Time.time < nextPatrolMoveTime)
            return;

        Vector3 fromOrigin = transform.position - patrolOrigin;
        fromOrigin.y = 0f;
        float patrolLeash = Mathf.Max(1f, patrolRadius * patrolLeashMultiplier);
        if (fromOrigin.magnitude > patrolLeash)
            returningToPatrol = true;

        Vector3 destination = returningToPatrol ? patrolOrigin : patrolDestination;
        Vector3 offset = destination - transform.position;
        offset.y = 0f;
        if (offset.magnitude <= 0.45f)
        {
            if (returningToPatrol)
                returningToPatrol = false;
            ChoosePatrolDestination();
            return;
        }

        Vector3 direction = GetObstacleAvoidanceDirection(offset.normalized);
        if (direction.sqrMagnitude <= 0.0001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 4f * Time.deltaTime);
        transform.position += direction * moveSpeed * patrolSpeedMultiplier * Time.deltaTime;
    }

    private Vector3 GetObstacleAvoidanceDirection(Vector3 desiredDirection)
    {
        Vector3 origin = transform.position + Vector3.up * 1.0f;
        float probeDistance = Mathf.Max(0.5f, obstacleProbeDistance);
        float probeRadius = Mathf.Max(0.1f, obstacleProbeRadius);

        if (!TryGetObstacleHit(origin, probeRadius, desiredDirection, probeDistance, out RaycastHit hit))
            return desiredDirection;

        // Probe both sides and steer toward the clearer route. This is deliberately
        // lightweight steering for the demo; it is not a replacement for NavMesh.
        Vector3 left = Vector3.Cross(Vector3.up, desiredDirection).normalized;
        Vector3 right = -left;
        bool leftBlocked = TryGetObstacleHit(origin, probeRadius, left, probeDistance * 0.8f, out RaycastHit leftHit);
        bool rightBlocked = TryGetObstacleHit(origin, probeRadius, right, probeDistance * 0.8f, out RaycastHit rightHit);

        float leftClearance = leftBlocked ? leftHit.distance : probeDistance;
        float rightClearance = rightBlocked ? rightHit.distance : probeDistance;
        Vector3 preferredSide = leftClearance >= rightClearance ? left : right;
        Vector3 steer = (desiredDirection + preferredSide * avoidanceStrength).normalized;

        // If the blended direction is still obstructed, take the clearer side directly.
        if (TryGetObstacleHit(origin, probeRadius, steer, probeDistance * 0.75f, out RaycastHit steerHit))
            steer = preferredSide;

        return steer;
    }

    private bool TryGetObstacleHit(Vector3 origin, float radius, Vector3 direction,
        float distance, out RaycastHit nearestHit)
    {
        nearestHit = new RaycastHit();
        RaycastHit[] hits = Physics.SphereCastAll(origin, radius, direction, distance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        bool found = false;
        float nearestDistance = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider candidate = hits[i].collider;
            if (candidate == null) continue;

            Transform hitTransform = candidate.transform;
            // Ignore this threat's own body and the player capsule. Neither is scenery.
            if (hitTransform == transform || hitTransform.IsChildOf(transform)) continue;
            if (player != null &&
                (hitTransform == player || hitTransform.IsChildOf(player) ||
                 player.IsChildOf(hitTransform))) continue;

            if (hits[i].distance < nearestDistance)
            {
                nearestDistance = hits[i].distance;
                nearestHit = hits[i];
                found = true;
            }
        }

        return found;
    }

    private void CachePlayer()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
            player = mainCamera.transform;
    }

    private bool HasLineOfSight(float distance)
    {
        if (player == null || distance <= 0.01f) return false;
        Vector3 origin = transform.position + Vector3.up * 1.25f;
        Vector3 target = player.position;
        Vector3 direction = target - origin;
        float rayDistance = direction.magnitude;
        if (rayDistance <= 0.01f) return true;

        if (!Physics.Raycast(origin, direction.normalized, out RaycastHit hit,
            rayDistance + 0.2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return true;

        return hit.collider != null &&
            (hit.collider.GetComponentInParent<PlayerHealth>() != null ||
             hit.transform == player || hit.transform.IsChildOf(player));
    }

    public void ApplyScannerDisruption(float duration)
    {
        if (isResolved || isIncapacitated || duration <= 0f) return;
        if (disruptionRoutine != null) StopCoroutine(disruptionRoutine);
        disruptionRoutine = StartCoroutine(ScannerDisruption(duration));
    }

    private IEnumerator ScannerDisruption(float duration)
    {
        isDisrupted = true;
        SetThreatColor(new Color(0.25f, 0.9f, 1f));
        yield return new WaitForSeconds(duration);
        if (!isResolved && !isIncapacitated)
            RestoreThreatColors();
        isDisrupted = false;
        disruptionRoutine = null;
    }

    /// <summary>
    /// Legacy damage calls now incapacitate a threat; they never kill or destroy it.
    /// </summary>
    public void TakeDamage(float amount)
    {
        if (isResolved || isIncapacitated || amount <= 0f)
            return;

        health = Mathf.Max(0f, health - amount);
        if (health <= 0f)
        {
            Incapacitate();
            return;
        }

        if (hitFlashRoutine != null)
            StopCoroutine(hitFlashRoutine);
        hitFlashRoutine = StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        SetThreatColor(new Color(1f, 0.55f, 0.25f));
        yield return new WaitForSeconds(0.1f);
        if (!isResolved && !isIncapacitated && !isDisrupted)
            RestoreThreatColors();
        hitFlashRoutine = null;
    }

    private void Incapacitate()
    {
        isIncapacitated = true;
        if (hitFlashRoutine != null) StopCoroutine(hitFlashRoutine);
        if (disruptionRoutine != null) StopCoroutine(disruptionRoutine);
        isDisrupted = false;
        SetThreatColor(new Color(0.25f, 0.9f, 1f));
    }

    private bool CanResolve()
    {
        return !isResolved && (isDisrupted || isIncapacitated);
    }

    private bool InteractPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void ResolveThreat()
    {
        if (!CanResolve()) return;

        isResolved = true;
        ResolvedThreatCount++;
        if (hitFlashRoutine != null) StopCoroutine(hitFlashRoutine);
        if (disruptionRoutine != null) StopCoroutine(disruptionRoutine);

        Collider[] colliders = GetComponentsInChildren<Collider>(true);
        for (int i = 0; i < colliders.Length; i++)
            colliders[i].enabled = false;

        if (requiresCapture)
            Debug.Log("Microalgae Hunter: " + targetLabel + " captured and secured. No lethal force used.", this);
        else
            Debug.Log("Microalgae Hunter: " + targetLabel + " disabled and secured for recovery.", this);

        // Keep the resolved actor in the scene for narrative continuity, but remove its threat behaviour.
        enabled = false;
        RestoreThreatColors();
    }

    private void SetThreatColor(Color color)
    {
        for (int i = 0; i < threatRenderers.Length; i++)
            if (threatRenderers[i] != null && threatRenderers[i].material != null)
                threatRenderers[i].material.color = color;
    }

    private void RestoreThreatColors()
    {
        for (int i = 0; i < threatRenderers.Length; i++)
            if (threatRenderers[i] != null && threatRenderers[i].material != null)
                threatRenderers[i].material.color = originalColors[i];
    }

    private void OnGUI()
    {
        if (isResolved || player == null || Camera.main == null)
            return;

        if (cachedHudWidth != Screen.width || cachedHudHeight != Screen.height)
        {
            cachedHudWidth = Screen.width;
            cachedHudHeight = Screen.height;
            interactionStyle = null;
            encounterPromptStyle = null;
        }

        float distance = Vector3.Distance(player.position, transform.position);
        if (distance > chaseRange + 3f)
            return;

        Vector3 screenPoint = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.2f);
        if (screenPoint.z <= 0f)
            return;

        float x = screenPoint.x;
        float y = Screen.height - screenPoint.y;
        Rect labelRect = new Rect(x - 86f, y - 34f, 172f, 22f);
        Rect barBack = new Rect(x - 62f, y - 10f, 124f, 9f);
        Rect barFill = new Rect(barBack.x, barBack.y, barBack.width * Mathf.Clamp01(health / maximumHealth), barBack.height);

        GUI.color = new Color(0.015f, 0.055f, 0.06f, 0.88f);
        GUI.Box(new Rect(labelRect.x - 4f, labelRect.y, labelRect.width + 8f, 42f), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(labelRect, targetLabel, GetEncounterLabelStyle());
        GUI.color = new Color(0.08f, 0.12f, 0.14f, 1f);
        GUI.DrawTexture(barBack, Texture2D.whiteTexture);
        GUI.color = isIncapacitated ? new Color(0.25f, 0.9f, 1f) :
            isDisrupted ? new Color(0.35f, 1f, 0.78f) : new Color(1f, 0.55f, 0.25f);
        GUI.DrawTexture(barFill, Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (distance <= captureDistance && CanResolve() && HasLineOfSight(distance))
        {
            string action = requiresCapture ? "CAPTURE" : "DISABLE";
            float promptWidth = Mathf.Max(190f, Mathf.Min(340f, Screen.width - 24f));
            GUI.Box(new Rect((Screen.width - promptWidth) * 0.5f,
                Mathf.Clamp(Screen.height - 116f, 8f, Screen.height - 52f), promptWidth, 44f),
                "PRESS E TO " + action + "  •  " + targetLabel, GetEncounterPromptStyle());
        }
        else if (distance <= chaseRange)
        {
            string status;
            if (CanResolve() && distance <= captureDistance && !HasLineOfSight(distance))
                status = "CLEAR THE OBSTRUCTION TO " + (requiresCapture ? "CAPTURE" : "DISABLE");
            else if (isIncapacitated)
                status = "INCAPACITATED  •  APPROACH TO " + (requiresCapture ? "CAPTURE" : "DISABLE");
            else if (isDisrupted)
                status = "SCANNER DISRUPTION ACTIVE  •  CLOSE IN";
            else if (isInvestigating)
                status = receivedRadioAlert ? "RADIO ALERT  •  INVESTIGATING LAST KNOWN POSITION" : "SEARCHING LAST KNOWN POSITION";
            else if (!hasLineOfSight && !hasLastKnownPosition)
                status = "PATROLLING  •  STAY OUT OF SIGHT";
            else if (!hasLineOfSight)
                status = "SEARCH ENDED  •  THREAT RETURNING TO PATROL";
            else
                status = "THREAT ACTIVE  •  USE BIO-SCANNER [F]";

            float statusWidth = Mathf.Max(190f, Mathf.Min(340f, Screen.width - 24f));
            GUI.Box(new Rect((Screen.width - statusWidth) * 0.5f,
                Mathf.Clamp(Screen.height - 68f, 8f, Screen.height - 38f), statusWidth, 32f),
                status, GetEncounterPromptStyle());
        }
    }

    private GUIStyle GetEncounterLabelStyle()
    {
        if (interactionStyle == null)
        {
            interactionStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Screen.width / 115, 10, 14),
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };
            interactionStyle.normal.textColor = Color.white;
        }
        return interactionStyle;
    }

    private GUIStyle GetEncounterPromptStyle()
    {
        if (encounterPromptStyle == null)
        {
            encounterPromptStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Screen.width / 105, 12, 17),
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };
            encounterPromptStyle.normal.textColor = Color.white;
        }
        return encounterPromptStyle;
    }
}
