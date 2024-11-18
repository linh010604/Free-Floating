using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Power : Interactable
{
    /// InputActionMap for Ship. In PlayerControls.
    private InputActionMap shipMap;
    /// InputAction for pulling the ascend power lever. Mapped to E hold.
    private InputAction playerPull;


    float fullPullRotation = 270f;

    /// Whether the lever is being used.
    bool wasPulled = false;

    void Awake()
    {
        shipMap = PlayerMovement.PLAYER_MOVEMENT.playerControls.Ship;
        playerPull = PlayerMovement.PLAYER_MOVEMENT.playerControls.Ship.LeverPull;
    }

    /// <summary>
    /// When the interaction with lever starts, enable the lever's control map
    /// and indicate it is being pulled.
    /// </summary>
    public override void PlayerStartInteraction()
    {
        shipMap.Enable();
        wasPulled = true;
    }

    // Cannot use End as its being called same time as start.
    // public override void PlayerEndInteraction()
    // {
    //     Debug.Log("INTER END");
    //    base.PlayerEndInteraction();
    // }


    float timeElapsed = 0f;
    void Update()
    {
        timeElapsed += Time.deltaTime;

        if(playerPull.IsPressed())
        {
            Debug.Log("HELLOOO" + " "+ timeElapsed + "IS"); 
            PullingLever();
            
        }

        if(playerPull.WasReleasedThisFrame())
        {
            ReleasingLever();
        }

    }

    void PullingLever()
    {
        if(wasPulled)
        {
            wasPulled = false;
            PlayerMovement.PLAYER_MOVEMENT.playerControls.Movement.Disable();
        }
        
    }

    void ReleasingLever()
    {
        shipMap.Disable();
        PlayerMovement.PLAYER_MOVEMENT.playerControls.Movement.Enable();
    }

}

    
//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.8/manual/RespondingToActions.html#:~:text=There%20are%20several%20ways%20to%20do%20this%3A%20You,callback.%20InputActionTrace%20can%20record%20changes%20happening%20on%20Actions.
// pull leverpull out of movement and interacting,

// fuel not consumed until lever released
// lever gradually returns to being unactivated while consuming fuel.