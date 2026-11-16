using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats instance;

    public TextMesh moneyText;
    public ShipWeapon shipWeapon;
    [Space]

    public long money = 0;
    public Weapon equippedWeapon = null;

    public float currentCooldown = 0.0f;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        equippedWeapon = GameManager.instance.weapons[GameManager.instance.startingWeaponIndex];
    }

    public void AddMoney(long money)
    {
        this.money += money;
    }

    private void Update()
    {
        if (currentCooldown > 0) currentCooldown -= Time.deltaTime;
        else currentCooldown = 0.0f;

        moneyText.text = "Money: " + money;
    }
}
