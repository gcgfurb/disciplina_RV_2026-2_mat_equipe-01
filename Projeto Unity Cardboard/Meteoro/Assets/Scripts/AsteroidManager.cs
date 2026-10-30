using UnityEngine;

public class AsteroidManager : MonoBehaviour
{
    [SerializeField] private GameObject asteroid;

    public float spawnTime = 1.0f;
    public float spawnVolumeSideLength = 10.0f;

    [SerializeField] private float spawnTimeCooldown;

    private void Awake()
    {
        spawnTimeCooldown = spawnTime;
    }

    private void Update()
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

            spawnedAsteroidObject.Setup(GameManager.instance.asteroids[0], Vector3.zero);
        }
    }
}
