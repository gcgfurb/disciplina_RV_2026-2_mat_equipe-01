using UnityEngine;

public class ShipStats : MonoBehaviour
{
    public static ShipStats instance;

    public float maxHealth = 100.0f;
    public float health = 100.0f;

    public Transform asteroidTarget;

    private void Awake()
    {
        instance = this;
        health = maxHealth;
    }

    public void Damage(float damage)
    {
        health -= damage;
    }
}
