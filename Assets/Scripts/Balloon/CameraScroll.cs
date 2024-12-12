using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraScroll : MonoBehaviour
{
    InputAction zoom;

    
    // Start is called before the first frame update
    void Start()
    {
        zoom = PlayerMovement.PLAYER_MOVEMENT.playerControls.ShipZoom.Zoom;
       //PlayerMovement.PLAYER_MOVEMENT.playerControls.ShipZoom.Enable();
        zoom.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(transform.localPosition.z);
        if(zoom.WasPressedThisFrame() && zoom.ReadValue<Vector2>().y == 120 && transform.localPosition.z < -15)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z + 0.3f);
        }
        if(zoom.WasPressedThisFrame() && zoom.ReadValue<Vector2>().y == -120 && transform.localPosition.z > -50)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, transform.position.z - 0.3f);
        }
    }
}
