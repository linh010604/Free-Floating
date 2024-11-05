using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    public Engine engine;
    public float moveMult = 9.8f;

    private void Start()
    {
        if (engine == null) Debug.LogWarning("The ShipMovement script needs a reference to the engine!");
    }

    private void Update()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y + ((engine.strength - 3) * moveMult), transform.position.z);
    }



}
