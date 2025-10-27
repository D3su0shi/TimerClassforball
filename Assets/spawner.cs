using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject balll;
    private float xOffset = 11f;
    private float yOffset = 5f;

    Timer SpawnTimer;

    const float minSpawnDelay = 2f;
    const float maxSpawnDelay = 4f;


    // Start is called before the first frame update
    void Start()
    {
        SpawnTimer = gameObject.AddComponent<Timer>();
        SetAndRunNewTimer();
    }

    // Update is called once per frame
    void Update()
    {
        if (SpawnTimer.Finished)
        {
            Debug.Log("SPAWNER: Spawner timer finished. Spawning a new ball.");
            spawnBall();
            SetAndRunNewTimer();
        }
    }


    void SetAndRunNewTimer()
    {
        float randomDelay = Random.Range(minSpawnDelay, maxSpawnDelay);
        SpawnTimer.Duration = randomDelay;
        SpawnTimer.Run();
    }

    void spawnBall()
    {
        float minSpawnX = transform.position.x - xOffset;
        float minSpawnY = transform.position.y - yOffset;

        float maxSpawnX = transform.position.x + xOffset;
        float maxSpawnY = transform.position.y + yOffset;

        float randomX = Random.Range(minSpawnX, maxSpawnX);
        float randomY = Random.Range(minSpawnY, maxSpawnY);

        Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

        Instantiate(balll, spawnPosition, Quaternion.identity);
    }
}
