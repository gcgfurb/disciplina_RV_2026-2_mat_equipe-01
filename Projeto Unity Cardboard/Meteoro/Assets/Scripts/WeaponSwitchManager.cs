using UnityEngine;

public class WeaponSwitchManager : MonoBehaviour
{
    public static WeaponSwitchManager instance;

    public WeaponSwitch[] weaponSwitches;

    private void Awake()
    {
        instance = this;
    }

    public void ResetAllWeaponSwitches()
    {
        foreach (WeaponSwitch weaponSwitch in weaponSwitches)
        {
            weaponSwitch.equipped = false;
            weaponSwitch.UpdateText();
        }
    }
}
