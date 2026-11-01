using UnityEngine;

public class ShipStats : MonoBehaviour
{
    public static ShipStats instance;
    
    public Transform asteroidTarget;
    public TextMesh healthText;

    public float maxHealth = 10.0f;
    public float health = 10.0f;

    public bool dead = false;

    private void Awake()
    {
        instance = this;
        health = maxHealth;
    }

    public void Damage(float damage)
    {
        health -= damage;
    }

    private void Update()
    {
        if (health <= 0.0f) dead = true;

        if (!dead) healthText.text = "Health: " + Mathf.CeilToInt(health).ToString();
        else healthText.text = "Dead";
    }
}
