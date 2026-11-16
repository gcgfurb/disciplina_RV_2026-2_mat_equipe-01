using UnityEngine;

public class WeaponSwitch : MonoBehaviour
{
    [SerializeField] private TextMesh text;

    public Weapon weapon;
    
    public long cost;
    public bool unlocked = false;
    public bool equipped = false;

    private void Awake()
    {
        cost = weapon.cost;
    }

    private void Start()
    {
        equipped = unlocked = (weapon == GameManager.instance.weapons[GameManager.instance.startingWeaponIndex]);
        UpdateText();
    }

    public void OnPointerClick()
    {
        if (unlocked) { 
            PlayerStats.instance.equippedWeapon = weapon;
            WeaponSwitchManager.instance.ResetAllWeaponSwitches();
            equipped = true;
            UpdateText();

            Debug.Log("Equipped: " + weapon.weaponName);
        }
        else
        {
            if (PlayerStats.instance.money >= cost)
            {
                PlayerStats.instance.money -= cost;
                unlocked = true;
                UpdateText();

                Debug.Log("Bought " + weapon.weaponName + " for " + cost);
            }
            else
            {
                Debug.Log("Not enough money to buy " + weapon.weaponName + ", costs " + cost + ", you have " + PlayerStats.instance.money);
            }
        }
    }

    public void UpdateText()
    {
        if (!unlocked)
        {
            text.text = weapon.weaponName + "\n Costs: " + weapon.cost;
        }
        else
        {
            if (!equipped)
            {
                text.text = weapon.weaponName + "\n Unlocked";
            }
            else
            {
                text.text = weapon.weaponName + "\n Equipped";
            }
        }
    }
}
