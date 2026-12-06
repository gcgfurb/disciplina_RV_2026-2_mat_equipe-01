using Unity.Netcode;
using UnityEngine;

public class SpawnLocationManager : NetworkBehaviour
{
    public static SpawnLocationManager instance;
    public readonly float cloneYOffset = 0.6f;
    public readonly float playerYOffset = 1.6f;
    [SerializeField]
    public GameObject shipWeaponClone;
    private void Awake()
    {
        instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if(!NetworkObject.IsSpawned && IsServer)
            NetworkObject.Spawn();
        instance = this;
    }

    public void DefineCloneSpawnPosition(Transform player, ulong clientId)
    {
        var locations = GameObject.FindGameObjectsWithTag("SpawnLocation");
        foreach (GameObject location in locations)
        {
            if (!location.GetComponent<SpawnLocation>().isTaken.Value)
            {
                var weapon = Instantiate(shipWeaponClone);
                if(IsServer)
                    weapon.GetComponent<NetworkObject>().SpawnWithOwnership(clientId);
                MovePlayer(location.gameObject, player, weapon.transform);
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

    public void MovePlayer(float x, float y, float z, Transform player, Transform weapon, Transform hud, bool isClone = true)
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
        if (hud)
        {
            hud.transform.position = new Vector3(
                x,
                hud.transform.position.y,
                hud.transform.position.z
                );
        }
    }

    public (float x, float y, float z)? GetPlayerSpawnLocation(ulong clientId)
    {
        var locations = GameObject.FindGameObjectsWithTag("SpawnLocation");
        foreach (var location in locations)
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
