using UnityEngine;

[CreateAssetMenu(fileName = "Asteroid", menuName = "Scriptable Objects/Asteroid")]
public class Asteroid : ScriptableObject
{
    public float maxHealth = 1.0f;
    public float damage = 1.0f;
    public long money = 1;
}
