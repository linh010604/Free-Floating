using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Wwise;

public class GameLoss : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event destroyShipSound;

    void OnCollisionEnter(Collision collision){
        // Checks if what has collided is part of the ship
        Rigidbody rigid = collision.gameObject.GetComponentInParent<Rigidbody>();
        if (rigid.gameObject.CompareTag("Ship")) {
            // lose game
            destroyShipSound.Post(this.gameObject);
            Debug.LogWarning("YOU LOSE!");
            Destroy(rigid.gameObject);
            SceneManager.LoadScene(4);
        }

        if(collision.transform.GetComponent<PlayerMovement>() != null)
        {
            SceneManager.LoadScene(4);
        }

    }
}
