using UnityEngine;

public class WeaponSwitch : MonoBehaviour
{
    [SerializeField] private TextMesh text;

    public Weapon weapon;
    
    public long cost;
    public bool unlocked = false;

    private void Start()
    {
        text.text = weapon.name;
        cost = weapon.cost;
    }

    public void OnPointerClick()
    {
        if (unlocked) { 
            PlayerStats.instance.selectedWeapon = weapon;

#if UNITY_EDITOR
            Debug.Log("Equipped: " + weapon.weaponName);
#endif
        }
        else
        {
            if (PlayerStats.instance.money >= cost)
            {
                PlayerStats.instance.money -= cost;
                unlocked = true;
#if UNITY_EDITOR
                Debug.Log("Bought " + weapon.weaponName + " for " + cost);
#endif
            }
#if UNITY_EDITOR
            else
            {
                Debug.Log("Not enough money to buy " + weapon.weaponName + ", costs " + cost + ", you have " + PlayerStats.instance.money);
            }
#endif
        }
    }
}
