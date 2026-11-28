
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject normalZombie;
    public GameObject fastZombie;
    public GameObject tankZombie;

    public float spawnInterval = 2f;
    public float minSpawnInterval = 0.45f;

    public float fastZombieTime = 60f;
    public float tankZombieTime = 120f;
    public float difficultyTime = 180f;

    public float xSpawn = 10.5f;
    public float zSpawn = 6.2f;

    private float elapsedTime = 0f;
    private float spawnTimer = 0f;

    void Update()
    {
        elapsedTime += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        float difficulty = Mathf.Clamp01(
            elapsedTime / difficultyTime);

        float interval = Mathf.Lerp(
            spawnInterval, minSpawnInterval, difficulty);

        if (spawnTimer >= interval)
        {
            SpawnZombie();
            spawnTimer = 0f;
        }
    }

    void SpawnZombie()
    {
        Vector3 pos = new Vector3(0, 1, 0);

        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0:
                pos.x = -xSpawn;
                pos.z = Random.Range(-zSpawn, zSpawn);
                break;

            case 1:
                pos.x = xSpawn;
                pos.z = Random.Range(-zSpawn, zSpawn);
                break;

            case 2:
                pos.x = Random.Range(-xSpawn, xSpawn);
                pos.z = zSpawn;
                break;

            case 3:
                pos.x = Random.Range(-xSpawn, xSpawn);
                pos.z = -zSpawn;
                break;
        }

        GameObject enemy = normalZombie;

        float chance = Random.value;

        if (elapsedTime >= tankZombieTime && chance < 0.2f)
        {
            enemy = tankZombie;
        }
        else if (elapsedTime >= fastZombieTime && chance < 0.5f)
        {
            enemy = fastZombie;
        }

        Instantiate(enemy, pos, Quaternion.identity);
    }
}
