using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileWeapon", menuName = "Scriptable Objects/Weapon/ProjectileWeapon")]
public class ProjectileWeapon : Weapon
{
    [Space]
    public GameObject projectile = null;
    public Color color = Color.white;
    public float speed = 10.0f;
    public float life = 3.0f;
    public float noTurnTime = 0.3f;
    public float turnSpeed = 120.0f; // Degrees per second

    override public void TryShoot(AsteroidObject target)
    {
        if (PlayerStats.instance.currentCooldown > 0.0f) return;
        PlayerStats.instance.currentCooldown = cooldown;

        Vector3 barrelPosition = PlayerStats.instance.shipWeapon.barrel.position;
        Vector3 direction = (target.transform.position - barrelPosition).normalized;
        float spreadAngle = Random.Range(-spread, spread);
        direction = Quaternion.Euler(0f, 0f, spreadAngle) * direction;

        int weaponIndex = System.Array.IndexOf(GameManager.instance.weapons, (Weapon)this);

        if(ConnectionManager.instance.isSinglePlayer)
            // Se for singleplayer, a lógica inteira do tiro acontece local
            ShipLauncher.instance.FireProjectileSingleplayer(weaponIndex, barrelPosition, direction, target.gameObject);
        else
            // Se for multiplayer, a lógica inteira do tiro acontece no host/server
            ShipLauncher.instance.FireProjectileServerRpc(weaponIndex, barrelPosition, direction, target.NetworkObject);
    }
}