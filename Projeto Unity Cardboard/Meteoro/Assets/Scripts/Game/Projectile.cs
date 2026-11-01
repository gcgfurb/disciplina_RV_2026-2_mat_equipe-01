using UnityEngine;

public class Projectile : MonoBehaviour
{
    public ProjectileWeapon weapon;
    public Vector3 velocity;
    public float life = 5.0f;

    public AsteroidObject target;

    public const float TURN_SPEED = 360.0f; // Degrees per second

    public void Setup(ProjectileWeapon weapon, Vector3 direction, AsteroidObject target)
    {
        this.weapon = weapon;
        velocity = direction * weapon.speed;
        this.target = target;
    }

    private void Update()
    {
        if (target != null)
        {
            Vector3 direction = (target.transform.position - transform.position).normalized;

            velocity = Vector3.RotateTowards(
                velocity,
                direction * weapon.speed,
                TURN_SPEED * Time.deltaTime,
                0f
            );
        }

        transform.position += velocity * Time.deltaTime;

        life -= Time.deltaTime;

        if (life <= 0.0f) EndProjectile();
    }

    public void EndProjectile()
    {
        Destroy(gameObject);
    }
}
