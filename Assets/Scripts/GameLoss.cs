using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLoss : MonoBehaviour
{
    void OnCollisionEnter(Collision collision){
        // Checks if what has collided is part of the ship
        Rigidbody rigid = collision.gameObject.GetComponentInParent<Rigidbody>();
        if (rigid.gameObject.CompareTag("Ship")) {
            // lose game
            Debug.LogWarning("YOU LOSE!");
            Destroy(rigid.gameObject);
        }

    }
}
