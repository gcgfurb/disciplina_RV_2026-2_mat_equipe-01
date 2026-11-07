using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu(fileName = "Asteroid", menuName = "Scriptable Objects/Asteroid")]
public class Asteroid : ScriptableObject, INetworkSerializable
{
    public float maxHealth = 1.0f;
    public float damage = 1.0f;
    public long money = 1;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref maxHealth);
        serializer.SerializeValue(ref damage);
        serializer.SerializeValue(ref money);
    }
}
