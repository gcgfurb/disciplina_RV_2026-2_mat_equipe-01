using UnityEngine;

public class AsteroidObject : MonoBehaviour
{
    public Asteroid asteroid;
    public float health = 1.0f;
    public Vector3 velocity;

    public bool destroyed = false;

    public void Setup(Asteroid asteroid, Vector3 direction)
    {
        this.asteroid = asteroid;
        health = asteroid.maxHealth;
        velocity = direction;
    }

    private void Update()
    {
        if (health <= 0.0f)
        {
            DestroyAsteroid();
            return;
        }
        else if (health > asteroid.maxHealth) health = asteroid.maxHealth;

        transform.position += velocity * Time.deltaTime;
    }

    public void Damage(float damage)
    {
        health -= damage;
    }

    private void DestroyAsteroid()
    {
        PlayerStats.instance.AddMoney(asteroid.money);

        destroyed = true;
    }

    public void HitShip()
    {
        ShipStats.instance.Damage(asteroid.damage);

        destroyed = true;
    }

    public void OnPointerClick()
    {
        PlayerStats.instance.selectedWeapon.TryShoot(this);
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            Projectile otherProjectile = collision.gameObject.GetComponent<Projectile>();
            Damage(otherProjectile.weapon.damage);
            otherProjectile.EndProjectile();
        }
    }
}
