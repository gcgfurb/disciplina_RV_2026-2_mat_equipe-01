using Unity.Netcode;
using UnityEngine;

public class ShipWeaponClone : NetworkBehaviour
{
    /* private readonly NetworkVariable<float> xCamAngle = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);

    private readonly NetworkVariable<float> yCamAngle = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner);

    private readonly NetworkVariable<float> zCamAngle = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner); */

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            foreach (var r in GetComponentsInChildren<Renderer>())
                r.enabled = false;
        }
    }

    private void LateUpdate()
    {
        if (IsOwner)
        {
            Vector3 direction = (CustomCardboardReticlePointer.instance.GetPointerPosition() - transform.position).normalized;
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * PlayerStats.instance.shipWeapon.rotationSpeed);
        }
        /* else
        {

        } */
    }
}
