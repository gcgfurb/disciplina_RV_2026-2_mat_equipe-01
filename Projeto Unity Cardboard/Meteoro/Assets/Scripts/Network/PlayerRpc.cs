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
        RepositionCloneRpc(IsHost);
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

    [Rpc(SendTo.Everyone)]
    void RepositionCloneRpc(bool isHost)
    {
        var gm = GameObject.Find("GameManager");
        gm.GetComponent<GameManager>().RepositionClone(isHost);
    }
}
