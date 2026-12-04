using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 100f;
    public float moveSpeed = 3.5f;
    public float chaseRange = 15f;
    public float attackRange = 2f;

    private Transform player;
    private Renderer enemyRenderer;
    private Color originalColor;

    void Start()
    {
        if (Camera.main != null)
            player = Camera.main.transform;

        enemyRenderer = GetComponent<Renderer>();
        if (enemyRenderer != null)
            originalColor = enemyRenderer.material.color;
    }

    void Update()
    {
        if (player == null)
        {
            if (Camera.main != null) player = Camera.main.transform;
            return;
        }

        // Kira jarak mendatar antara zombie dan pemain
        Vector3 targetPos = new Vector3(player.position.x, transform.position.y, player.position.z);
        float distance = Vector3.Distance(transform.position, targetPos);

        // Jika pemain masuk dalam kawasan pengesanan (15 meter), zombie akan mengejar
        if (distance <= chaseRange && distance > attackRange)
        {
            transform.LookAt(targetPos);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        }
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        StartCoroutine(HitFlash()); // Berkelip merah bila kena tembak

        if (health <= 0f)
        {
            Die();
        }
    }

    System.Collections.IEnumerator HitFlash()
    {
        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            enemyRenderer.material.color = originalColor;
        }
    }

    void Die()
    {
        // Zombie rebah dan hilang apabila nyawa habis (4 kali tembakan)
        Destroy(gameObject);
    }
}
