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
            if (!location.GetComponent<SpawnLocation>().isTaken)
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
                location.GetComponent<SpawnLocation>().isTaken = true;
                break;
            }
        }
    }

    public List<GameObject> GetSpawnLocations()
    {
        return spawnLocations;
    }

    public int GetPlayerCount()
    {
        int playerCount = 0;
        foreach (var sL in spawnLocations)
        {
            if (sL.GetComponent<SpawnLocation>().isTaken)
                playerCount++;
        }
        return playerCount;
    }

    public bool[] GetSpawnLocationsAsBoolArr()
    {
        bool[] arr = new bool[spawnLocations.Count-1];
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = spawnLocations[i].GetComponent<SpawnLocation>().isTaken;
        }
        return arr;
    }
    public void SetSpawnLocations(List<GameObject> spawnLocations)
    {
        this.spawnLocations = spawnLocations;
    }
    public void SetSpawnLocations(bool[] spawnLocations)
    {
        for (int i = 0; i < spawnLocations.Length; i++)
        {
            this.spawnLocations[i].GetComponent<SpawnLocation>().isTaken = spawnLocations[i];
        }
    }
}
