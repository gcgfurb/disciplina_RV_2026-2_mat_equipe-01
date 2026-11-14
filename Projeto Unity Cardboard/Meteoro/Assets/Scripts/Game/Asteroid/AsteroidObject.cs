using UnityEngine;
using Unity.Netcode;

public class AsteroidObject : NetworkBehaviour
{
    public Asteroid asteroid;
    public float health = 1.0f;
    public Vector3 velocity;

    public bool destroyed = false;

    private readonly NetworkVariable<int> asteroidTypeIndex = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        asteroidTypeIndex.OnValueChanged += (_, newIndex) => ApplyType(newIndex);
        ApplyType(asteroidTypeIndex.Value);
    }

    private void ApplyType(int index)
    {
        asteroid = GameManager.instance.asteroids[index];
    }

    // Assume que é o servidor que está spawnando ele
    public void Setup(int typeIndex, Vector3 direction)
    {
        asteroidTypeIndex.Value = typeIndex;
        ApplyType(typeIndex);

        health = asteroid.maxHealth;
        velocity = direction;
    }

    private void Update()
    {
        if (asteroid == null) return;
        // Só o servidor monitora o ciclo de vida do asteróide
        if (!IsServer) return;

        if (destroyed) return;

        if (health <= 0.0f)
        {
            DestroyAsteroid();
            return;
        }

        if (health > asteroid.maxHealth) health = asteroid.maxHealth;

        transform.position += velocity * Time.deltaTime;
    }

    public void Damage(float damage)
    {
        if (!IsServer) return;
        health -= damage;
    }

    private void DestroyAsteroid()
    {
        if (destroyed) return;

        PlayerStats.instance.AddMoney(asteroid.money);
        destroyed = true;
    }

    public void HitShip()
    {
        if (!IsServer) return;

        ShipStats.instance.Damage(asteroid.damage);
        destroyed = true;
    }

    public void OnPointerClick()
    {
        PlayerStats.instance.equippedWeapon.TryShoot(this);
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (!IsServer) return;

        if (collision.gameObject.CompareTag("Projectile"))
        {
            Projectile otherProjectile = collision.gameObject.GetComponent<Projectile>();
            Damage(otherProjectile.weapon.damage);
            otherProjectile.EndProjectile();
        }
    }
}