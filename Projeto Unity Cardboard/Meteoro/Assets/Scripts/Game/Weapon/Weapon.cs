using UnityEngine;

public abstract class Weapon : ScriptableObject
{
    public string weaponName = "Weapon";
    public float damage = 1.0f;
    public float cooldown = 1.0f;
    public float spread = 0.0f;
    public float cost = 1.0f;

    /// <summary>
    /// Shoots if the player's weapon is not on cooldown.
    /// </summary>
    public abstract void TryShoot();
}
