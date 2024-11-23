using System;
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


    /// <summary>
    /// Attributes for rotating lever.
    /// </summary>
    /// The lever object's transform.
    Transform leverTrans;
    /// The starting, non-pulled back lever rotation value.
    Quaternion nonPullRotation = Quaternion.Euler(0, 0, -90);
    /// The fully pulled back lever rotation value.
    Quaternion fullPullRotation = Quaternion.Euler(0, 0, 90);
    /// Time elapsed used for rotation overtime.
    float timeElapsed = 0f;
    /// Rotation speed of lever pull
    [Header("Lever pull speed")]
    public float pullSpeed = 1f;

    /// Rotation speed of lever return
    [Header("Lever return speed")]
    public float returnSpeed = 1f;


    /// If lever is resetting
    bool leverResetting = false;
    /// If lever is currently being pulled
    bool beingPulled = false;

    /// Whether the lever was used. Acts as a 1 call switch.
    bool wasPulled = false;
    /// <summary>
    /// If lever can be pulled, set to to false when max pull is reached.
    /// Reset to true when lever is released.
    /// </summary>
    bool canPull = true;

    /// <summary>
    /// Acts as 1 call switch for using fuel.
    /// </summary>
    bool powerSwitch = true;

    

    void Awake()
    {
        shipMap = PlayerMovement.PLAYER_MOVEMENT.playerControls.Ship;
        playerPull = PlayerMovement.PLAYER_MOVEMENT.playerControls.Ship.LeverPull;
        leverTrans = transform.GetChild(0);
        leverTrans.rotation = nonPullRotation;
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

    void Update()
    {   
        //Debug.Log(leverResetting);
        Powering(leverResetting);

        if(playerPull.IsPressed())
        {
            timeElapsed += Time.deltaTime;
            PullingLever(timeElapsed * pullSpeed);
            //Debug.Log(timeElapsed);
            
        }

        if(playerPull.WasReleasedThisFrame())
        {
            LeverReleased();
        }

        if(!beingPulled)
        {
            timeElapsed += Time.deltaTime;
            ReleasingLeverCheck(timeElapsed * returnSpeed);
        }

    }

    /// <summary>
    /// Disable player movement and start rotating the lever.
    /// </summary>
    void PullingLever(float rotSpeed)
    {
        if(wasPulled)
        {
            wasPulled = false;
            beingPulled = true;
            timeElapsed = 0f;
            PlayerMovement.PLAYER_MOVEMENT.playerControls.Movement.Disable();
        }
        
        float angleDifference = Mathf.Abs(Quaternion.Angle(leverTrans.rotation, fullPullRotation));

        if(angleDifference > 5 && canPull)
        {
            leverTrans.Rotate(0,0, rotSpeed);
        } else
        {
            canPull = false; // This stops bug where lever starts going past desired angle.
        }
        
    }

    void LeverReleased()
    {
        beingPulled = false;
        canPull = true;
        leverResetting = true;

        shipMap.Disable();
        PlayerMovement.PLAYER_MOVEMENT.playerControls.Movement.Enable();
        timeElapsed = 0f;
        
    }

    void ReleasingLeverCheck(float rotSpeed)
    {
        float angleDifference = Mathf.Abs(Quaternion.Angle(leverTrans.rotation, nonPullRotation));
        if(angleDifference > 5 && leverResetting)
        {
            Debug.Log("FIGHT me!");
            leverTrans.Rotate(0,0, -rotSpeed);
        } else
        {
            leverResetting = false; // This stops bug where lever starts going past desired angle.
        }
    }

    void Powering(bool leverResetting)
    {
        if(leverResetting && powerSwitch)
        {
            Fuel.FuelDrainOverTime();
            powerSwitch = false;
        }
        else if(!leverResetting && !powerSwitch)
        {
            Fuel.StopFuelDrain();
            powerSwitch = true;
        }
    }

    /// <summary>
    /// Turn off ability to use lever.
    /// Temp fix for making it so you cannot use lever while rope pulling.
    /// </summary>
    /// <param name="state"></param>
    public void EnableInteraction(bool state)
    {
        if(state)
        {
             canInteract = true;
        }
        else
        {
            canInteract = false;
        }
    }

}

    
//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.8/manual/RespondingToActions.html#:~:text=There%20are%20several%20ways%20to%20do%20this%3A%20You,callback.%20InputActionTrace%20can%20record%20changes%20happening%20on%20Actions.
// pull leverpull out of movement and interacting,

// fuel not consumed until lever released
// lever gradually returns to being unactivated while consuming fuel.