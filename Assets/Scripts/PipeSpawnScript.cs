using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 5f; // Time in seconds between spawns
    private float nextSpawnTime = 0f;
    private float spawnHeight = 10f; // Height offset for the pipe spawn position

    // Start is called before the first frame update
    void Start()
    {
        SpawnPipe(); // Initial spawn
    }

    // Update is called once per frame
    void Update()
    {
        if (nextSpawnTime < spawnRate) 
        {
            nextSpawnTime += Time.deltaTime;
        }
        else 
        {
            SpawnPipe();
            nextSpawnTime = 0f; // Reset the timer after spawning
        }
    }

    void SpawnPipe()
    {
        float lowestPoint = transform.position.y - spawnHeight;
        float highestPoint = transform.position.y + spawnHeight;
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), transform.position.z), transform.rotation);
    }
}
