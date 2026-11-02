using UnityEngine;

public class Projectile : MonoBehaviour
{
    public ProjectileWeapon weapon;
    
    public Vector3 velocity;
    public float life;
    public float noTurnTime;
    public float noTurnTimeCurrent;
    public float turnSpeed; // Degrees per second

    public AsteroidObject target;

    public void Setup(ProjectileWeapon weapon, Vector3 direction, AsteroidObject target)
    {
        this.weapon = weapon;
        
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

    public void EndProjectile()
    {
        Destroy(gameObject);
    }
}
