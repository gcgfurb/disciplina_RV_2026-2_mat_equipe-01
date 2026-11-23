using Unity.Netcode;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    public ProjectileWeapon weapon;

    public Vector3 velocity;
    public float life;
    public float noTurnTime;
    public float noTurnTimeCurrent;
    public float turnSpeed; // Degrees per second

    public AsteroidObject target;

    private bool ended = false;

    // Essa função assume que você está chamando ela apenas no host
    public void Setup(ProjectileWeapon weapon, Vector3 direction, AsteroidObject target)
    {
        this.weapon = weapon;

        MeshRenderer renderer = GetComponent<MeshRenderer>();
        renderer.material.color = weapon.color;

        velocity = direction * weapon.speed;
        life = weapon.life;
        noTurnTime = weapon.noTurnTime;
        noTurnTimeCurrent = noTurnTime;
        turnSpeed = weapon.turnSpeed;

        this.target = target;

        if (velocity.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(velocity.normalized);
        }
    }

    private void Update()
    {
        // Os clientes só veem o transform. Só o host roda a lógica
        if (!IsServer || weapon == null) return;

        float turnMultiplier = 1.0f;

        if (noTurnTimeCurrent > 0.0f)
        {
            noTurnTimeCurrent -= Time.deltaTime;
            turnMultiplier = 1.0f - Mathf.Clamp01(noTurnTimeCurrent / noTurnTime);
        }

        if (target != null)
        {
            Vector3 direction = (target.transform.position - transform.position).normalized;

            velocity = Vector3.RotateTowards(
                velocity,
                direction * weapon.speed,
                turnSpeed * turnMultiplier * Mathf.Deg2Rad * Time.deltaTime,
                0f
            );
        }

        transform.position += velocity * Time.deltaTime;

        if (velocity.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(velocity.normalized);
        }

        life -= Time.deltaTime;

        if (life <= 0.0f) EndProjectile();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer || ended) return;

        AsteroidObject asteroid = other.GetComponentInParent<AsteroidObject>();
        if (asteroid == null) return;

        asteroid.Damage(weapon.damage);
        EndProjectile();
    }

    public void EndProjectile()
    {
        if (!IsServer || ended) return;

        ended = true;
        NetworkObject.Despawn(); // Garante que o tiro despawne nos clientes tbm
    }
}