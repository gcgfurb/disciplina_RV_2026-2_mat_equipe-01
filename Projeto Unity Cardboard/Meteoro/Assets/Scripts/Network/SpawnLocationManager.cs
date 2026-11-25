using System.Collections.Generic;
using UnityEngine;

public class SpawnLocationManager : MonoBehaviour
{
    public static SpawnLocationManager instance;
    [SerializeField]
    private List<GameObject> spawnLocations;

    private void Awake() {
        instance = this;
    }

    public void RealocatePlayer(Transform player, Transform weapon, bool isClone)
    {
        foreach (var location in spawnLocations)
        {
            if (!location.GetComponent<SpawnLocation>().taken)
            {
                float yOffset;
                if (isClone)
                    yOffset = 0.6f;
                else
                    yOffset = 1.6f;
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
                location.GetComponent<SpawnLocation>().taken = true;
                break;
            }
        }
    }

    public List<GameObject> GetSpawnLocations()
    {
        return spawnLocations;
    }
    public void SetSpawnLocations(List<GameObject> spawnLocations)
    {
        this.spawnLocations = spawnLocations;
    }
}
