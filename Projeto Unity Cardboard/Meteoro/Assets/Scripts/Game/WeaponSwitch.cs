using UnityEngine;

public class WeaponSwitch : MonoBehaviour
{
    [SerializeField] private TextMesh text;

    public Weapon weapon;
    
    public long cost;
    public bool unlocked = false;

    private void Awake()
    {
        UpdateText();
        cost = weapon.cost;
    }

    public void OnPointerClick()
    {
        if (unlocked) { 
            PlayerStats.instance.selectedWeapon = weapon;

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

    private void UpdateText()
    {
        if (!unlocked) text.text = weapon.name + "\n Costs: " + weapon.cost;
        else text.text = weapon.name + "\n Unlocked";
    }
}
