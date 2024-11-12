using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingCrates : MonoBehaviour
{
    public GameObject objectToSpawn;
    public float spawnInterval = 2f; 
    public float spawnRangeX = 8f;

    void Start()
    {
        InvokeRepeating("SpawnObject", 0f, spawnInterval);
    }

    void SpawnObject()
    {

        float randomX = Random.Range(-spawnRangeX, spawnRangeX);


        Vector3 spawnPosition = new Vector3(Camera.main.transform.position.x + randomX, Camera.main.transform.position.y + 40, -3);


        Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
    }
}
