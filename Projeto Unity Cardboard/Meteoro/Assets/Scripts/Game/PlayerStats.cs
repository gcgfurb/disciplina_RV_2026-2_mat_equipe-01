using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats instance;

    public float money = 0.0f;
    public Weapon selectedWeapon = null;

    public float currentCooldown = 0.0f;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        selectedWeapon = GameManager.instance.weapons[0];
    }

    private void Update()
    {
        if (currentCooldown > 0) currentCooldown -= Time.deltaTime;
        else currentCooldown = 0.0f;
    }
}
