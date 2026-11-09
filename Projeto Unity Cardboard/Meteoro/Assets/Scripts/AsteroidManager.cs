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
    private bool thereIsNetworkFeatures;

    private void Awake()
    {
        spawnTimeCooldown = spawnTime;
        var cm = GameObject.Find("ConnectionManager");
        thereIsNetworkFeatures = cm != null;
    }

    private void Update()
    {
        if(NetworkManager.Singleton.IsServer || !thereIsNetworkFeatures)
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
                    new Vector3(spawnVolumeSideLength / 2.0f,         spawnVolumeSideLength / 2.0f,         spawnVolumeSideLength / 2.0f) +
                    transform.position;

                GameObject spawnedGameObject = Instantiate(asteroid, asteroidPosition, Quaternion.identity, transform);
                AsteroidObject spawnedAsteroidObject = spawnedGameObject.GetComponent<AsteroidObject>();

                spawnedAsteroidObject.Setup(GameManager.instance.asteroids[0], Vector3.back * asteroidSpeedMultiplier);

                spawnedAsteroids.Add(spawnedAsteroidObject);
            }

            // If asteroid is behind ShipStats' asteroidTarget Z position, it hit the ship

            for (int i = spawnedAsteroids.Count - 1; i >= 0; i--)
            {
                AsteroidObject asteroid = spawnedAsteroids[i];

                if (asteroid == null)
                {
                    spawnedAsteroids.RemoveAt(i);
                }
                else if (asteroid.destroyed)
                {
                    Destroy(asteroid.gameObject);
                    spawnedAsteroids.RemoveAt(i);
                }
                else if (asteroid.transform.position.z <= ShipStats.instance.asteroidTarget.position.z)
                {
                    asteroid.HitShip();
                    Destroy(asteroid.gameObject);
                    spawnedAsteroids.RemoveAt(i);
                }
            }
    }
}
