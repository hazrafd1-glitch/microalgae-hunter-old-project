using UnityEngine;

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

    private Vector3 home;
    private Vector3 destination;
    private float pauseUntil;
    private Terrain terrain;
    private float seed;

    private void Start()
    {
        home = transform.position;
        destination = home;
        terrain = Object.FindFirstObjectByType<Terrain>();
        seed = Random.value * 10f;
        pauseUntil = Time.time + Random.Range(0.5f, 2f);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || Time.time < pauseUntil) return;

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

    private void ChooseDestination()
    {
        Vector2 offset = Random.insideUnitCircle * roamRadius;
        destination = home + new Vector3(offset.x, 0f, offset.y);
        if (useTerrainHeight && terrain != null)
            destination.y = terrain.SampleHeight(destination) + terrain.transform.position.y;
        pauseUntil = Time.time + Random.Range(pauseMin, pauseMax);
    }
}
