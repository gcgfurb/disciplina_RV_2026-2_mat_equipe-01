using Unity.Netcode;
using Unity.Netcode.Transports.SinglePlayer;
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

    public override void OnNetworkSpawn()
    {
        if(IsHost && !ConnectionManager.instance.isSinglePlayer)
        {
            DefineCloneSpawnPositionRpc(OwnerClientId);
        }
        if (IsOwner)
        {
            sourceCamera = Camera.main.transform;

            foreach (var r in GetComponentsInChildren<Renderer>())
                r.enabled = false;
        }
    }

    [Rpc(SendTo.Server)]
    public void DefineCloneSpawnPositionRpc(ulong clientId)
    {
        SpawnLocationManager.instance.DefineCloneSpawnPosition(transform, clientId);
        var coordinates = SpawnLocationManager.instance.GetPlayerSpawnLocation(clientId);
        if(coordinates != null)
            RealocatePlayerRpc(coordinates.Value.x, coordinates.Value.y, coordinates.Value.z);
    }

    [Rpc(SendTo.ClientsAndHost)]
    public void RealocatePlayerRpc(float x, float y, float z)
    {
        if (IsOwner)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            var weapon = GameObject.Find("ShipWeapon");
            var hud = GameObject.Find("ControlStation");
            Debug.Log("Realocated Player! Client ID:"+OwnerClientId);
            SpawnLocationManager.instance.MovePlayer(x, y, z, player.transform, weapon.transform, hud.transform, false);
        }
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
}
