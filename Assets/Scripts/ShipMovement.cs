using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    public Engine engine;

    private void Start()
    {
        if (engine == null) Debug.LogWarning("The ShipMovement script needs a reference to the engine!");
    }

    private void Update()
    {
        
    }



}
