using UnityEngine;
using System.Collections;

public class GunShoot : MonoBehaviour
{
    public float damage = 25f;
    public float range = 100f;
    public GameObject muzzleFlash;

    void Update()
    {
        // Boleh menembak guna Klik Kiri ATAU kekunci F ATAU kekunci Enter
        if (Time.timeScale > 0f && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Return)))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (muzzleFlash != null)
            StartCoroutine(FlashEffect());

        Camera cam = Camera.main;
        if (cam == null) return;

        RaycastHit hit;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, range))
        {
            EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }

    IEnumerator FlashEffect()
    {
        muzzleFlash.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        muzzleFlash.SetActive(false);
    }
}
