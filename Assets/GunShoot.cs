using UnityEngine;
using System.Collections;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GunShoot : MonoBehaviour
{
    [Header("Weapon")]
    [Min(0f)] public float damage = 25f;
    [Min(1f)] public float range = 100f;
    public GameObject muzzleFlash;
    [Min(0.01f)] public float muzzleFlashDuration = 0.05f;

    private Coroutine muzzleFlashRoutine;

    private void Update()
    {
        if (Time.timeScale <= 0f || !IsBioScannerSelected() || !ShootPressed())
            return;

        Shoot();
    }

    private bool IsBioScannerSelected()
    {
        WeaponSwitch switcher = GetComponentInParent<WeaponSwitch>();
        if (switcher == null || switcher.transform.childCount == 0)
            return false;

        Transform holder = switcher.transform;
        int index = Mathf.Clamp(switcher.selectedWeapon, 0, holder.childCount - 1);
        return holder.GetChild(index).name == "Microalgae_Scanner";
    }

    private bool ShootPressed()
    {
#if ENABLE_INPUT_SYSTEM
        bool mousePressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool keyboardPressed = Keyboard.current != null &&
            (Keyboard.current.fKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame);
        return mousePressed || keyboardPressed;
#else
        return Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Return);
#endif
    }

    private void Shoot()
    {
        if (muzzleFlash != null)
        {
            if (muzzleFlashRoutine != null)
                StopCoroutine(muzzleFlashRoutine);

            muzzleFlashRoutine = StartCoroutine(FlashEffect());
        }

        Camera cam = Camera.main;
        if (cam == null) return;

        // Fire from the centre of the camera so the shot follows the crosshair.
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            // Outside restricted combat areas, the scanner can inspect a field sample.
            CollectAlgae sample = hit.collider.GetComponentInParent<CollectAlgae>();
            if (sample != null)
                sample.DisplayScannerObservation();

            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
                enemy.TakeDamage(damage);
        }
    }

    private IEnumerator FlashEffect()
    {
        muzzleFlash.SetActive(true);
        yield return new WaitForSeconds(muzzleFlashDuration);

        if (muzzleFlash != null)
            muzzleFlash.SetActive(false);

        muzzleFlashRoutine = null;
    }
}
