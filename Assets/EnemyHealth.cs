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

    [Header("Attack")]
    [Min(0f)] public float attackDamage = 12f;
    [Min(0.1f)] public float attackCooldown = 1.2f;

    private Transform player;
    private Renderer[] threatRenderers;
    private Color[] originalColors;
    private Coroutine hitFlashRoutine;
    private Coroutine disruptionRoutine;
    private bool isDisrupted;
    private bool isIncapacitated;
    private bool isResolved;
    private float nextAttackTime;
    private GUIStyle interactionStyle;

    public bool IsResolved { get { return isResolved; } }
    public static int ResolvedThreatCount { get; private set; }

    private void Awake()
    {
        threatRenderers = GetComponentsInChildren<Renderer>(true);
        originalColors = new Color[threatRenderers.Length];

        for (int i = 0; i < threatRenderers.Length; i++)
        {
            if (threatRenderers[i] != null && threatRenderers[i].material != null)
                originalColors[i] = threatRenderers[i].material.color;
        }

        if (threatType == ThreatType.SecurityDrone)
            requiresCapture = false;
    }

    private void Start()
    {
        CachePlayer();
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
        if (CanResolve() && distance <= captureDistance && InteractPressed())
        {
            ResolveThreat();
            return;
        }

        if (isIncapacitated || isDisrupted)
            return;

        Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        Vector3 offset = targetPosition - transform.position;
        distance = offset.magnitude;

        if (distance <= chaseRange && distance > attackRange)
        {
            if (offset.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(offset.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 8f * Time.deltaTime);
            }

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        }
        else if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            PlayerHealth playerHealth = player.GetComponentInParent<PlayerHealth>();
            if (playerHealth == null)
                playerHealth = player.gameObject.AddComponent<PlayerHealth>();

            playerHealth.TakeDamage(attackDamage);
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void CachePlayer()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
            player = mainCamera.transform;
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
        if (isResolved || !CanResolve() || player == null ||
            Vector3.Distance(player.position, transform.position) > captureDistance)
            return;

        if (interactionStyle == null)
        {
            interactionStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Screen.width / 100, 13, 18),
                fontStyle = FontStyle.Bold,
                wordWrap = true
            };
            interactionStyle.normal.textColor = Color.white;
        }

        string action = requiresCapture ? "CAPTURE" : "DISABLE";
        GUI.Box(new Rect(Screen.width * 0.5f - 170f, Screen.height * 0.68f, 340f, 48f),
            "PRESS E TO " + action + "  •  " + targetLabel, interactionStyle);
    }
}
