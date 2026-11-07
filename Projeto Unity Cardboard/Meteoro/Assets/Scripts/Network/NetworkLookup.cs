using UnityEngine;
using Unity.Netcode;

public static class NetworkLookup
{
    public static Transform GetTransform(ulong networkObjectId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects
            .TryGetValue(networkObjectId, out NetworkObject obj))
        {
            return obj.transform;
        }
        return null;
    }
}
