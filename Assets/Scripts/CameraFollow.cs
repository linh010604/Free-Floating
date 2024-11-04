using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Makes the camera follow the player around
/// </summary>
public class CameraFollow : MonoBehaviour
{
    public Transform playerTrans;

    void Start()
    {
        if (playerTrans == null) Debug.LogWarning("You need to assign the player as a reference in the main camera!");
    }
    
    void Update()
    {
        // Temporary, can change to a nice lerp with bounds on the edges of the ship
        transform.position = new Vector3(playerTrans.position.x, playerTrans.position.y, transform.position.z);
    }
}
