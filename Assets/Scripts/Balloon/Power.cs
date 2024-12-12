using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Wwise;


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
    Quaternion nonPullRotation = Quaternion.Euler(90, -90, 0);
    /// The fully pulled back lever rotation value.
    
    Quaternion fullPullRotation = Quaternion.Euler(-90, -90, 0);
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

    /// <summary>
    /// Gear system for moving/stopping gears
    /// </summary> 
    public GearSystem gears;
    public GearSystem gears2;

    [Header("Sounds")]
    [SerializeField] private AK.Wwise.Event burnerStart;
    [SerializeField] private AK.Wwise.Event burnerStop;
    [SerializeField] private GameObject soundTarget;

    

    void Awake()
    {
        shipMap = PlayerMovement.PLAYER_MOVEMENT.playerControls.Ship;
        playerPull = PlayerMovement.PLAYER_MOVEMENT.playerControls.Ship.LeverPull;
        leverTrans = transform.GetChild(0);
        leverTrans.localRotation = nonPullRotation;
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

        if(playerPull.IsPressed())
        {
            timeElapsed += Time.deltaTime;
            PullingLever(Time.deltaTime * pullSpeed);
        }

        if (playerPull.WasPressedThisFrame())
        {
            burnerStart.Post(soundTarget);
        }

        if(playerPull.WasReleasedThisFrame())
        {
            LeverReleased();
            burnerStop.Post(soundTarget);
        }

        if(!beingPulled)
        {
            timeElapsed += Time.deltaTime;
            ReleasingLeverCheck(Time.deltaTime * returnSpeed);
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
            Powering(false); // fixes issue of player being able to hold lever for unlimited climb
            PlayerMovement.PLAYER_MOVEMENT.playerControls.Movement.Disable();
        }
        
        float angleDiff1 = Mathf.Abs(Quaternion.Angle(leverTrans.localRotation, fullPullRotation));

        if(angleDiff1 > 5 && canPull)
        {
            leverTrans.Rotate(-rotSpeed, 0, 0);
        } else if(canPull) // bool check added to stop lever consistently being set
        {
            leverTrans.localRotation = fullPullRotation;
            canPull = false; // This stops bug where lever starts going past desired angle.
        }
        
    }

    void LeverReleased()
    {
        Powering(true);
        beingPulled = false;
        canPull = true;
        leverResetting = true;
        shipMap.Disable();
        PlayerMovement.PLAYER_MOVEMENT.playerControls.Movement.Enable();
        timeElapsed = 0f;
        
    }

    void ReleasingLeverCheck(float rotSpeed)
    {
        float angleDiff2 = Mathf.Abs(Quaternion.Angle(leverTrans.localRotation, nonPullRotation));
        if(angleDiff2 > 5 && leverResetting)
        {
            // Debug.Log("FIGHT me!");
            leverTrans.Rotate(rotSpeed, 0, 0);
        } else if(leverResetting) // bool check added to stop lever consistently being set
        {
            leverTrans.localRotation = nonPullRotation;
            Powering(false);
            leverResetting = false; // This stops bug where lever starts going past desired angle.
        }
    }

    /// <summary>
    /// Activates fuel drain over time in fuel system.
    /// </summary>
    /// <param name="leverResetting">
    /// True if the lever is resetting, false otherwise.
    /// </param>
    // Power switch, can only turn off when on & viceversa.
    bool onSwitch = true;
    void Powering(bool leverResetting)
    {
        if(leverResetting && onSwitch)
        {
            gears.EnableSystem(true);
            gears2.EnableSystem(true);

            Fuel.FuelDrainOverTime();
            onSwitch = false;
        }
        else if(!leverResetting && !onSwitch)
        {
            gears.EnableSystem(false);
            gears2.EnableSystem(false);

            //Debug.LogError("FUEL STOPPED");
            Fuel.StopFuelDrain();
            onSwitch = true;
        }
    }

    /// <summary>
    /// Called by fuel when no fuel left.
    /// </summary>
    public void LeverNoFuel()
    {
       leverTrans.localRotation = nonPullRotation;
       Powering(false);
       EnableInteraction(false);
    }

    /// <summary>
    /// Called by overheat meter when reach max pressure
    /// </summary>
    public void LeverSlam()
    {
       leverTrans.localRotation = nonPullRotation;
       Powering(false);
    }

    /// <summary>
    /// Turn off ability to use lever.
    /// Temp fix for making it so you cannot use lever while rope pulling.
    /// </summary>
    /// <param name="state">
    /// True to enable interaction, false otherwise.
    /// </param>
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

    public bool IsLeverResetting()
    {
        return leverResetting;
    }

}

    
//https://docs.unity3d.com/Packages/com.unity.inputsystem@1.8/manual/RespondingToActions.html#:~:text=There%20are%20several%20ways%20to%20do%20this%3A%20You,callback.%20InputActionTrace%20can%20record%20changes%20happening%20on%20Actions.
// pull leverpull out of movement and interacting,

// fuel not consumed until lever released
// lever gradually returns to being unactivated while consuming fuel.