using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileWeapon", menuName = "Scriptable Objects/Weapon/ProjectileWeapon")]
public class ProjectileWeapon : Weapon
{
    [Space]
    public GameObject projectile = null;
    public float speed = 10.0f;
    public float life = 3.0f;
    public float noTurnTime = 0.3f;
    public float turnSpeed = 120.0f; // Degrees per second

    override public void TryShoot(AsteroidObject target)
    {
        if (PlayerStats.instance.currentCooldown > 0.0f) return;
        PlayerStats.instance.currentCooldown = cooldown;

        GameObject spawnedGameObject = Instantiate(projectile, PlayerStats.instance.shipWeapon.barrel.position, Quaternion.identity, GameManager.instance.transform);
        Projectile spawnedProjectile = spawnedGameObject.GetComponent<Projectile>();

        Vector3 direction = (target.transform.position - PlayerStats.instance.shipWeapon.barrel.position).normalized;

        float spreadAngle = Random.Range(-spread, spread);
        direction = Quaternion.Euler(0f, 0f, spreadAngle) * direction;

        spawnedProjectile.Setup(this, direction, target);
    }
}
