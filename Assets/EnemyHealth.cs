using UnityEngine;
using System.Collections;

/// <summary>
/// Basic chase and damage behaviour for the Microalgae Hunter mutant.
/// </summary>
public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [Min(1f)] public float health = 100f;

    [Header("Movement")]
    [Min(0f)] public float moveSpeed = 3.5f;
    [Min(0f)] public float chaseRange = 15f;
    [Min(0f)] public float attackRange = 2f;

    private Transform player;
    private Renderer[] enemyRenderers;
    private Color[] originalColors;
    private Coroutine hitFlashRoutine;
    private Coroutine disruptionRoutine;
    private bool isDisrupted;
    private bool isDead;
    [Header("Attack")]
    [Min(0f)] public float attackDamage = 12f;
    [Min(0.1f)] public float attackCooldown = 1.2f;
    private float nextAttackTime;

    private void Awake()
    {
        enemyRenderers = GetComponentsInChildren<Renderer>(true);
        originalColors = new Color[enemyRenderers.Length];

        for (int i = 0; i < enemyRenderers.Length; i++)
        {
            if (enemyRenderers[i] != null && enemyRenderers[i].material != null)
                originalColors[i] = enemyRenderers[i].material.color;
        }
    }

    private void Start()
    {
        CachePlayer();
    }

    private void Update()
    {
        if (isDead || isDisrupted || Time.timeScale <= 0f)
            return;

        if (player == null)
        {
            CachePlayer();
            if (player == null) return;
        }

        Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        Vector3 offset = targetPosition - transform.position;
        float distance = offset.magnitude;

        if (distance <= chaseRange && distance > attackRange)
        {
            if (offset.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(offset.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 8f * Time.deltaTime);
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );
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
        if (isDead || duration <= 0f) return;
        if (disruptionRoutine != null) StopCoroutine(disruptionRoutine);
        disruptionRoutine = StartCoroutine(ScannerDisruption(duration));
    }

    private IEnumerator ScannerDisruption(float duration)
    {
        isDisrupted = true;
        SetEnemyColor(new Color(0.25f, 0.9f, 1f));
        yield return new WaitForSeconds(duration);
        RestoreEnemyColors();
        isDisrupted = false;
        disruptionRoutine = null;
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        health = Mathf.Max(0f, health - amount);

        if (health <= 0f)
        {
            Die();
            return;
        }

        if (hitFlashRoutine != null)
            StopCoroutine(hitFlashRoutine);

        hitFlashRoutine = StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        SetEnemyColor(Color.red);
        yield return new WaitForSeconds(0.1f);
        RestoreEnemyColors();
        hitFlashRoutine = null;
    }

    private void SetEnemyColor(Color color)
    {
        for (int i = 0; i < enemyRenderers.Length; i++)
        {
            if (enemyRenderers[i] != null && enemyRenderers[i].material != null)
                enemyRenderers[i].material.color = color;
        }
    }

    private void RestoreEnemyColors()
    {
        for (int i = 0; i < enemyRenderers.Length; i++)
        {
            if (enemyRenderers[i] != null && enemyRenderers[i].material != null)
                enemyRenderers[i].material.color = originalColors[i];
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (hitFlashRoutine != null)
            StopCoroutine(hitFlashRoutine);
        if (disruptionRoutine != null)
            StopCoroutine(disruptionRoutine);

        Destroy(gameObject);
    }
}
