using UnityEngine;

public enum RaycastWeaponType
{
    Bullet,
    Ray
}

[CreateAssetMenu(fileName = "RaycastWeapon", menuName = "Scriptable Objects/Weapon/RaycastWeapon")]
public class RaycastWeapon : Weapon
{
    [Space]
    public float range = 1000.0f;
    public Color color = Color.white;
    public float tracerTime = 0.1f;
    public RaycastWeaponType raycastWeaponType = RaycastWeaponType.Bullet;

    override public void TryShoot(AsteroidObject target)
    {
        if (PlayerStats.instance.currentCooldown > 0.0f) return;
        PlayerStats.instance.currentCooldown = cooldown;

        if (Physics.Raycast(GameManager.instance.mainCamera.transform.position, GameManager.instance.mainCamera.transform.forward, out RaycastHit hit, range))
        {
            if (hit.collider.gameObject.CompareTag("Asteroid")) {
                AsteroidObject asteroidObject = hit.collider.gameObject.GetComponent<AsteroidObject>();

                PlayerStats.instance.shipWeapon.ShootTrace(target.transform.position, color, tracerTime);

                asteroidObject.Damage(damage);
            }
        }
    }
}
