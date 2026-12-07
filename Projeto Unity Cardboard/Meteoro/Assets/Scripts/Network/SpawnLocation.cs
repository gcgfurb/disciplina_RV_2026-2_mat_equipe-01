using Unity.Netcode;

public class SpawnLocation : NetworkBehaviour
{
    public readonly NetworkVariable<bool> isTaken = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );
    public readonly NetworkVariable<ulong> clientId = new NetworkVariable<ulong>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public override void OnNetworkSpawn()
    {
        if(!NetworkObject.IsSpawned && (IsServer || IsHost))
            NetworkObject.Spawn();
    }
}
