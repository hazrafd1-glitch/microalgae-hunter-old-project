using UnityEngine;

public class BioVerseCreatureIdleMotion : MonoBehaviour
{
    [Header("Gentle idle movement")]
    public float bobHeight = 0.12f;
    public float bobSpeed = 1.4f;
    public float turnSpeed = 18f;

    private Vector3 startPosition;
    private float phase;

    private void Start()
    {
        startPosition = transform.localPosition;
        phase = (GetInstanceID() & 1023) * 0.013f;
    }

    private void Update()
    {
        float wave = Mathf.Sin(Time.time * bobSpeed + phase);
        transform.localPosition = startPosition + Vector3.up * (wave * bobHeight);
        transform.Rotate(Vector3.up, turnSpeed * Time.deltaTime, Space.Self);
    }
}
