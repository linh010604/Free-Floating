using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;

public class CrateManager : MonoBehaviour
{
    public static CrateManager CRATE_MANAGER;

    [SerializeField] private GameObject cratePrefab;
    [SerializeField] private GameObject asteroidPrefab;
    public Transform balloonCenterTransform;

    public int grabbableCounter = 0;

    [SerializeField] private int grabbableMax;

    [Foldout("Grabbable Spawning Values")]
    [SerializeField] private Vector2 xMinMax;
    [Foldout("Grabbable Spawning Values")]
    [SerializeField] private Vector2 aboveBalloonYMinMax;
    [Foldout("Grabbable Spawning Values")]
    [SerializeField] private Vector2 belowBalloonYMinMax;
    [Foldout("Grabbable Spawning Values")]
    [SerializeField] private float zValue;
    [Foldout("Grabbable Spawning Values")]
    [SerializeField] private float spawnMinimumY;
    [Foldout("Grabbable Spawning Values")]
    [SerializeField] private float spawnMaximumY;

    [Header("Type-Specifics")]
    private float asteroidStartSpawningHeight;

    private IEnumerator grabbableSpawnRoutine;

    private void Awake()
    {
        if(CRATE_MANAGER == null)
        {
            CRATE_MANAGER = this;
        }
        else
        {
            Debug.LogWarning("CRATE_MANAGER is already assigned. Ignoring this one!");
        }
    }

    private void Start()
    {
        asteroidStartSpawningHeight = Altitude.GetTopAltLevel(); // make asteroids spawn beginning at lvl 3
        if(grabbableSpawnRoutine == null)
        {
            grabbableSpawnRoutine = GrabbableSpawnRoutine();
            StartCoroutine(grabbableSpawnRoutine);
        }
        else
        {
            Debug.LogWarning("tried to start the grabbable spawning coroutine twice. oops.");
        }
    }

    //coroutine that runs for the whole game, just keeping the number of grabbables at the maximum
    //I have it in a coroutine to avoid performance hits in case it has to try like 20+ times before it gets a workable position
    //so this should keep it at one spawn try per frame
    //which is reasonable i think

    private IEnumerator GrabbableSpawnRoutine()
    {
        bool spawning = true;
        while (spawning)
        {
            if(grabbableCounter <= grabbableMax)
            {
                //gets a random position relative to where the balloon is currently
                Vector3 posBlnRelative = new Vector3();
                //bool spawnAbove = Random.Range(0f, 1f) > 0.5 ? true : false;
                bool spawnAbove = true;
                if (spawnAbove)
                {
                    posBlnRelative.x = Random.Range(xMinMax.x, xMinMax.y);
                    posBlnRelative.y = Random.Range(aboveBalloonYMinMax.x, aboveBalloonYMinMax.y);
                    posBlnRelative.z = zValue;
                }
                else
                {
                    posBlnRelative.x = Random.Range(xMinMax.x, xMinMax.y);
                    posBlnRelative.y = Random.Range(belowBalloonYMinMax.x, belowBalloonYMinMax.y);
                    posBlnRelative.z = zValue;
                }

                Vector3 targetPos = posBlnRelative + balloonCenterTransform.position;

                //checks if it's in bounds
                if(targetPos.y < spawnMinimumY || targetPos.y > spawnMaximumY)
                {
                    //don't spawn the object if its target pos is below the kill level / above the max height
                }
                else
                {
                    //decides which one to spawn
                    if(targetPos.y < asteroidStartSpawningHeight)
                    {
                        SpawnCrate(targetPos);
                        grabbableCounter = grabbableCounter + 1;
                    }
                    else
                    {
                        //these chances are completely arbitrary. Change the numbers if you like.
                        bool asteroid = Random.Range(0f, 1f) > 0.2 ? true : false;
                        if (asteroid)
                        {
                            SpawnAsteroid(targetPos);
                            grabbableCounter = grabbableCounter + 1;
                        }
                        else
                        {
                            SpawnCrate(targetPos);
                            grabbableCounter = grabbableCounter + 1;
                        }
                    }
                }
            }

            yield return null;
        }
    }

    private void SpawnCrate(Vector3 pos)
    {
        GameObject crate = Instantiate<GameObject>(cratePrefab);
        Grabbable grabScript = crate.GetComponent<Grabbable>();
        if(grabScript == null)
        {
            Debug.LogWarning("Spawned a grabbable without a script. Fix dat.");
        }

        grabScript.playerBalloon = balloonCenterTransform;
        crate.transform.position = pos;
    }

    private void SpawnAsteroid(Vector3 pos)
    {
        GameObject asteroid = Instantiate<GameObject>(asteroidPrefab);
        Grabbable grabScript = asteroid.GetComponent<Grabbable>();
        if (grabScript == null)
        {
            Debug.LogWarning("Spawned a grabbable without a script. Fix dat.");
        }

        grabScript.playerBalloon = balloonCenterTransform;
        asteroid.transform.position = pos;
    }
}
