using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class AsteroidManager : MonoBehaviour
{
    [SerializeField] private GameObject asteroid;

    public float spawnTime = 1.0f;
    public float spawnVolumeSideLength = 10.0f;
    public float asteroidSpeedMultiplier = 1.0f;

    public List<AsteroidObject> spawnedAsteroids;

    [SerializeField] private float spawnTimeCooldown;

    private void Awake()
    {
        spawnTimeCooldown = spawnTime;
    }

    private void Update()
    {
        // Só o server roda a lógica de spawnar asteróide
        bool isServer = NetworkManager.Singleton == null || NetworkManager.Singleton.IsServer;
        if (isServer)
            AsteroidUpdate();
    }

    private void AsteroidUpdate()
    {
        spawnTimeCooldown -= Time.deltaTime;
        if (spawnTimeCooldown <= 0.0f)
        {
            spawnTimeCooldown = spawnTime;

            Vector3 asteroidPosition =
                new Vector3(Random.value * spawnVolumeSideLength, Random.value * spawnVolumeSideLength, Random.value * spawnVolumeSideLength) -
                new Vector3(spawnVolumeSideLength / 2.0f, spawnVolumeSideLength / 2.0f, spawnVolumeSideLength / 2.0f) +
                transform.position;

            GameObject spawnedGameObject = Instantiate(asteroid, asteroidPosition, Quaternion.identity, transform);

            NetworkObject netObj = spawnedGameObject.GetComponent<NetworkObject>();
            if (netObj != null && NetworkManager.Singleton != null)
                netObj.Spawn(true);

            AsteroidObject spawnedAsteroidObject = spawnedGameObject.GetComponent<AsteroidObject>();
            spawnedAsteroidObject.Setup(0, Vector3.back * asteroidSpeedMultiplier);

            spawnedAsteroids.Add(spawnedAsteroidObject);
        }

        for (int i = spawnedAsteroids.Count - 1; i >= 0; i--)
        {
            AsteroidObject asteroid = spawnedAsteroids[i];

            if (asteroid == null)
            {
                spawnedAsteroids.RemoveAt(i);
            }
            else if (asteroid.destroyed)
            {
                RemoveAsteroid(asteroid);
                spawnedAsteroids.RemoveAt(i);
            }
            else if (asteroid.transform.position.z <= ShipStats.instance.asteroidTarget.position.z)
            {
                asteroid.HitShip();
                RemoveAsteroid(asteroid);
                spawnedAsteroids.RemoveAt(i);
            }
        }
    }

    private void RemoveAsteroid(AsteroidObject asteroid)
    {
        NetworkObject netObj = asteroid.GetComponent<NetworkObject>();
        if (netObj != null && netObj.IsSpawned)
            netObj.Despawn(true); // Despawna pra todo mundo
        else
            Destroy(asteroid.gameObject);
    }
}