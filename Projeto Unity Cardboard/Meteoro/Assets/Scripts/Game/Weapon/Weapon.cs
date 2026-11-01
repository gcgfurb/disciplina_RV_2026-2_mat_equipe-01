using UnityEngine;

public abstract class Weapon : ScriptableObject
{
    public string weaponName = "Weapon";
    public float damage = 1.0f;
    public float cooldown = 1.0f;
    public float spread = 0.0f;
    public long cost = 1;

    public abstract void TryShoot(AsteroidObject target);
}
