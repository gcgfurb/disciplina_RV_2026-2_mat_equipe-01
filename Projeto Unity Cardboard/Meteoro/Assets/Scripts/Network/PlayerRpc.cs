using Unity.Netcode;
using UnityEngine;

public class PlayerRpc : NetworkBehaviour
{
    public override void OnNetworkSpawn() {
        if (!IsServer)
            RepositionClientCloneRpc(IsServer);
        else
            RepositionServerCloneRpc(IsServer);
    }

    [Rpc(SendTo.Server)]
    void RepositionServerCloneRpc(bool isServer)
    {
        var gm = GameObject.Find("GameManager");
        gm.GetComponent<GameManager>().RepositionClone(isServer);
    }
    [Rpc(SendTo.ClientsAndHost)]
    void RepositionClientCloneRpc(bool isServer)
    {
        var gm = GameObject.Find("GameManager");
        gm.GetComponent<GameManager>().RepositionClone(isServer);
    }
}
