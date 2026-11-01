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

        GameObject spawnedGameObject = Instantiate(projectile, PlayerStats.instance.transform.position, Quaternion.identity, GameManager.instance.transform);
        Projectile spawnedProjectile = spawnedGameObject.GetComponent<Projectile>();
        
        spawnedProjectile.Setup(this, GameManager.instance.mainCamera.transform.forward, target);
    }
}
