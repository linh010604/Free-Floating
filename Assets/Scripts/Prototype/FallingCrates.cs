using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingCrates : MonoBehaviour
{
    [SerializeField] private GameObject crate;
    [SerializeField] private GameObject rock;

    [SerializeField] private float spawnRangeCrate = 8f;
    [SerializeField] private float spawnRangeRock = 30f;



    [Header("In Seconds")]
    [SerializeField] private float crateInterval;
    [SerializeField] private float rockInterval;
    [SerializeField] private bool crateSpawning;
    [SerializeField] private bool rockSpawning;

    private float rockTime;
    private float crateTime;
    private float x;
    float randomX;
    float randomSpawn;

    private void Start()
    {
        rockTime = Time.time;
        crateTime = Time.time;
    }

    private void Update()
    {
        SpawnObject();
    }

    void SpawnObject()
    {
        
        if (Time.time >= rockTime + rockInterval && rockSpawning) // Rock spawn
        {
            x = Random.value < 0.5f ? -1 : 1;
            if(x == -1)
            {
                randomX = Random.Range(0, spawnRangeRock);
            }
            else
            {
                randomX = Random.Range(-spawnRangeRock,0);
            }
            // -3 z for jayb scene
            Vector3 spawnPosition = new Vector3(Camera.main.transform.position.x + randomX, Camera.main.transform.position.y + 30, -2f);

            GameObject rockObject = Instantiate(rock, spawnPosition, Quaternion.identity);
            Crate crate = rockObject.GetComponent<Crate>();
            crate.SetWind(true,x);
            rockTime = Time.time;
        }
        if(Time.time >= crateTime + crateInterval && crateSpawning) // Crate spawn
        {
            randomX = Random.Range(-spawnRangeCrate, spawnRangeCrate);
            Vector3 spawnPosition = new Vector3(Camera.main.transform.position.x + randomX, Camera.main.transform.position.y + 20, -2f);
            Instantiate(crate, spawnPosition, Quaternion.identity);
            crateTime = Time.time;
        }

    }

}
