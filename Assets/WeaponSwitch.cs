using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Selects a weapon from the child objects of this holder.
/// Add each weapon as a child of Weapon_Holder in the Inspector.
/// </summary>
public class WeaponSwitch : MonoBehaviour
{
    [Min(0)] public int selectedWeapon = 0;

    private void Start()
    {
        SelectWeapon();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || transform.childCount == 0)
            return;

        int next = selectedWeapon;

        if (KeyPressed(1)) next = 0;
        if (KeyPressed(2) && transform.childCount >= 2) next = 1;
        if (KeyPressed(3) && transform.childCount >= 3) next = 2;

        if (NextWeaponPressed())
            next = (selectedWeapon + 1) % transform.childCount;

        if (next != selectedWeapon)
        {
            selectedWeapon = Mathf.Clamp(next, 0, transform.childCount - 1);
            SelectWeapon();
        }
    }

    private bool KeyPressed(int number)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null) return false;
        if (number == 1) return Keyboard.current.digit1Key.wasPressedThisFrame || Keyboard.current.numpad1Key.wasPressedThisFrame;
        if (number == 2) return Keyboard.current.digit2Key.wasPressedThisFrame || Keyboard.current.numpad2Key.wasPressedThisFrame;
        if (number == 3) return Keyboard.current.digit3Key.wasPressedThisFrame || Keyboard.current.numpad3Key.wasPressedThisFrame;
        return false;
#else
        return Input.GetKeyDown(number == 1 ? KeyCode.Alpha1 : number == 2 ? KeyCode.Alpha2 : KeyCode.Alpha3);
#endif
    }

    private bool NextWeaponPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Q);
#endif
    }

    private void SelectWeapon()
    {
        int count = transform.childCount;
        if (count == 0)
        {
            selectedWeapon = 0;
            return;
        }

        selectedWeapon = Mathf.Clamp(selectedWeapon, 0, count - 1);
        for (int i = 0; i < count; i++)
            transform.GetChild(i).gameObject.SetActive(i == selectedWeapon);
    }
}
