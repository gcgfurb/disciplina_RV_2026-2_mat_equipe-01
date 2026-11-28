using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerRpc : NetworkBehaviour
{
    [SerializeField] private Transform headPivot;

    private readonly NetworkVariable<float> xCamAngle = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);
    
    private readonly NetworkVariable<float> yCamAngle = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);

    private Transform sourceCamera;

    public override void OnNetworkSpawn() {
        if (IsOwner)
        {
            sourceCamera = Camera.main.transform;

            foreach (var r in GetComponentsInChildren<Renderer>())
                r.enabled = false;
        }
        if (IsServer)
            SendSpawnLocationsRpc();
        if (!IsHost && SpawnLocationManager.instance.GetPlayerCount() > 1)
            RepositionCloneRpc();
    }

    private void LateUpdate()
    {
        if (IsOwner)
        {
            Vector3 e = sourceCamera.eulerAngles;
            if (sourceCamera == null) return;

            transform.rotation = Quaternion.Euler(0f, e.y, 0f);
            headPivot.localRotation = Quaternion.Euler(e.x, 0f, 0f);
            xCamAngle.Value = e.x;
            yCamAngle.Value = e.y;
        }
        else
        {
            headPivot.localRotation = Quaternion.Euler(xCamAngle.Value, yCamAngle.Value, 0f);
        }
    }

    [Rpc(SendTo.Server)]
    void SendSpawnLocationsRpc()
    {
        var sl = SpawnLocationManager.instance.GetSpawnLocationsAsBoolArr();
        UpdateSpawnLocationsRpc(sl);
    }

    [Rpc(SendTo.NotServer)]
    void UpdateSpawnLocationsRpc(bool[] spawnLocations)
    {
        SpawnLocationManager.instance.SetSpawnLocations(spawnLocations);
    }

    [Rpc(SendTo.Everyone)]
    void RepositionCloneRpc()
    {
        var gm = GameObject.Find("GameManager");
        gm.GetComponent<GameManager>().RepositionClone();
    }
}
