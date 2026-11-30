using Unity.Netcode;
using UnityEngine;

public class SpawnLocationManager : NetworkBehaviour
{
    public static SpawnLocationManager instance;
    public readonly float cloneYOffset = 0.6f;
    public readonly float playerYOffset = 1.6f;
    private void Awake()
    {
        instance = this;
    }

    public void RealocateClone(Transform player, Transform weapon, ulong clientId)
    {
        if(!NetworkObject.IsSpawned)
            NetworkObject.Spawn();
        foreach (Transform location in gameObject.transform)
        {
            if (!location.GetComponent<SpawnLocation>().isTaken.Value)
            {
                MovePlayer(location.gameObject, player, weapon);
                if (!location.GetComponent<SpawnLocation>().NetworkObject.IsSpawned)
                {
                    location.GetComponent<SpawnLocation>().NetworkObject.Spawn();
                    location.GetComponent<SpawnLocation>().NetworkObject.TrySetParent(NetworkObject);
                }
                location.GetComponent<SpawnLocation>().clientId.Value = clientId;
                location.GetComponent<SpawnLocation>().isTaken.Value = true;
                break;
            }
        }
    }

    public void MovePlayer(GameObject location, Transform player, Transform weapon, bool isClone = true)
    {
        float yOffset;
        if (isClone)
            yOffset = cloneYOffset;
        else
            yOffset = playerYOffset;
        player.transform.position = new Vector3(
            location.transform.position.x,
            location.transform.position.y + yOffset,
            location.transform.position.z
            );
        if (weapon)
        {
            weapon.transform.position = new Vector3(
                location.transform.position.x,
                weapon.transform.position.y,
                weapon.transform.position.z
                );
        }
    }

    public void MovePlayer(float x, float y, float z, Transform player, Transform weapon, bool isClone = true)
    {
        float yOffset;
        if (isClone)
            yOffset = cloneYOffset;
        else
            yOffset = playerYOffset;
        player.transform.position = new Vector3(
            x,
            y + yOffset,
            z
            );
        if (weapon)
        {
            weapon.transform.position = new Vector3(
                x,
                weapon.transform.position.y,
                weapon.transform.position.z
                );
        }
    }

    public (float x, float y, float z)? GetPlayerSpawnLocation(ulong clientId)
    {
        foreach (Transform location in gameObject.transform)
        {
            if (location.GetComponent<SpawnLocation>().isTaken.Value
            && location.GetComponent<SpawnLocation>().clientId.Value == clientId)
            {
                return (location.transform.position.x,
                location.transform.position.y,
                location.transform.position.z);
            }
        }
        return null;
    }
}
