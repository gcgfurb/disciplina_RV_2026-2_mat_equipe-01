using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class AsteroidManager : MonoBehaviour
{
    [SerializeField] private GameObject asteroid;

    public float spawnTime = 1.0f;
    public float asteroidSpeedMultiplier = 1.0f;

    public float spawnVolumeLengthSides = 20.0f;

    public float targetAreaLengthX = 16.0f;
    public float targetAreaLengthY = 3.0f;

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
        bool hasPlayers = NetworkManager.Singleton.ConnectedClients.Count > 0;
        if (isServer && hasPlayers)
            AsteroidUpdate();
    }

    private void AsteroidUpdate()
    {
        spawnTimeCooldown -= Time.deltaTime;
        if (spawnTimeCooldown <= 0.0f)
        {
            spawnTimeCooldown = spawnTime * Mathf.Exp(-0.01f * (GameManager.instance.gameTime / 5.0f));

            Vector3 asteroidPosition =
                new Vector3(Random.value * spawnVolumeLengthSides, Random.value * spawnVolumeLengthSides, Random.value * spawnVolumeLengthSides) -
                new Vector3(spawnVolumeLengthSides / 2.0f, spawnVolumeLengthSides / 2.0f, spawnVolumeLengthSides / 2.0f) +
                transform.position;

            GameObject spawnedGameObject = Instantiate(asteroid, asteroidPosition, Quaternion.identity);

            NetworkObject netObj = spawnedGameObject.GetComponent<NetworkObject>();
            if (netObj != null && NetworkManager.Singleton != null)
                netObj.Spawn(true);

            Vector3 targetPoint = 
                new Vector3(Random.value * targetAreaLengthX, Random.value * targetAreaLengthY, ShipStats.instance.asteroidTarget.transform.position.z) -
                new Vector3(targetAreaLengthX / 2.0f, targetAreaLengthY / 2.0f, 0);
            Vector3 targetDirection = (targetPoint - asteroidPosition).normalized;

            AsteroidObject spawnedAsteroidObject = spawnedGameObject.GetComponent<AsteroidObject>();

            int randomAsteroidType = Random.Range(0, GameManager.instance.asteroids.Length);

            spawnedAsteroidObject.Setup(randomAsteroidType, targetDirection * asteroidSpeedMultiplier);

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