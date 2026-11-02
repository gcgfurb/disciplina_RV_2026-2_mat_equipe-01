using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileWeapon", menuName = "Scriptable Objects/Weapon/ProjectileWeapon")]
public class ProjectileWeapon : Weapon
{
    [Space]
    public GameObject projectile = null;
    public float speed = 3.0f;

    override public void TryShoot(AsteroidObject target)
    {
        if (PlayerStats.instance.currentCooldown > 0.0f) return;
        PlayerStats.instance.currentCooldown = cooldown;

        GameObject spawnedGameObject = Instantiate(projectile, PlayerStats.instance.shipWeapon.barrel.position, Quaternion.identity, GameManager.instance.transform);
        Projectile spawnedProjectile = spawnedGameObject.GetComponent<Projectile>();

        Vector3 direction = (PlayerStats.instance.shipWeapon.barrel.position - target.transform.position).normalized;

        spawnedProjectile.Setup(this, direction, target);
    }
}
