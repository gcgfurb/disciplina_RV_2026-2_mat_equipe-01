using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Weapon weapon;
    public Vector3 velocity;
    public float life = 5.0f;

    public void Setup(Weapon weapon, Vector3 direction)
    {
        ProjectileWeapon projectileWeapon = (ProjectileWeapon)weapon;

        this.weapon = projectileWeapon;
        velocity = direction * projectileWeapon.velocity;
    }

    private void Update()
    {
        transform.position += velocity * Time.deltaTime;
        life -= Time.deltaTime;

        if (life <= 0.0f) EndProjectile();
    }

    public void EndProjectile()
    {
        Destroy(gameObject);
    }
}
