using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

public class Overheat : Interactable
{
    /// Calculate line
    LineRenderer line;
    /// Max length player can pull the rope
    [Header("Max rope length")]
    [SerializeField] float maxLineLength = 3f;
    /// Barrier to stop player going beyond max pull
    BoxCollider pullBarrier;
    /// If the rope is being pulled.
    bool pullingRope = false;
    /// If the rope was released.
    bool retractingRope = false;

    /// InputActionMap for Ship. In PlayerControls.
    InputActionMap ropeMap;
    /// InputAction for pulling the rope. Mapped to E press.
    private InputAction playerRopePull;    
    [Header("Player speed during pull")]
    [SerializeField] float playerPullSpeed = 1.5f;
    /// Player speed before pull
    float oldPlayerSpeed;

    /// Distance between pressure box and invisible barrier on X axis.
    //float barrierX = 0;

    /// Speed at which pressure is released.
    [Header("Max pressure release speed")]
    [SerializeField] float maxPressSpeed = 0;
    // Calculated speed relative to rope length for pressure release
    float pressReleaseCalc = 0;
    // Curve that sets how fast we reach max pressure release relative to rope
    public AnimationCurve curveToMaxReleaseSpeed;

    // Smoke VEffect, increase rate with meter drop.
    public VisualEffect smoke;
    // Smoke switch so not called to play/stop many frames.
    bool smokeOn = true;
    /// Position to pull from
    Transform pullPos;
    // Temp 
    Power power;

    void Start()
    {   pullPos = transform.GetChild(2).transform;
    
        ropeMap = PlayerMovement.PLAYER_MOVEMENT.playerControls.RopePull;
        playerRopePull = PlayerMovement.PLAYER_MOVEMENT.playerControls.RopePull.RopePull;
        line = transform.GetChild(0).GetComponent<LineRenderer>();
        
        // Setup barrier and place it at maxLineLength
        pullBarrier = transform.GetChild(1).GetComponent<BoxCollider>();
        Transform bTr = pullBarrier.transform;
        bTr.transform.position = new Vector3(pullPos.position.x + maxLineLength, bTr.position.y, bTr.position.z);
        //barrierX = bTr.transform.position.x;
        power = transform.parent.GetChild(3).GetComponent<Power>();

        
        
    }

    /// <summary>
    /// This is enabling the pull and the button press that ends it.
    /// </summary>
    public override void PlayerStartInteraction()
    {
        PlayerMovement.PLAYER_MOVEMENT.SwitchPlayerState(PlayerMovement.ePlayerState.moving); // need the character to move during this interaction
        // Only allow the rope to be pulled if it is fully retracted.
        if(line.enabled == false)
        {
            StartPull();
        }
    }

    public override void PlayerEndInteraction(){}

    float timeElapsed = 0f;
    Vector3 retractingPos;
    Vector3 lastKnownPlayerPos;
    /// <summary>
    /// This float is used to check 
    /// </summary>
    float lineLength;
    /// <summary>
    /// This is needed seperate from line length so that 
    /// when player starts moving back towards the starting pos,
    /// the line updates.
    /// </summary>
    float lineToPlayerLength;


    void Update()
    {
        // use line length to set pressure release speed
        lineLength = (line.GetPosition(1) - line.GetPosition(0)).magnitude;
        lineToPlayerLength = (PlayerMovement.PLAYER_MOVEMENT.transform.position - line.GetPosition(0)).magnitude;

        // Attach one end of line to player, other to box.
        line.SetPosition(0, pullPos.position);
        line.SetPosition(1, PlayerMovement.PLAYER_MOVEMENT.transform.position);
        
        /*
        * When the line gets far enough away from starting point, begin dropping
        * pressure. The longer the line, the faster pressure is released.
        */
        if(lineLength > 1.5f && pullingRope)
        {   /* lineLength/MaxLength gives us the progress of line length normalized 0-1
            * thus, when it reaches its max length we also get max release speed
            */
            pressReleaseCalc = curveToMaxReleaseSpeed.Evaluate((lineLength + 0.3f) / (maxLineLength)) * maxPressSpeed;
            smoke.playRate = curveToMaxReleaseSpeed.Evaluate((lineLength + 0.3f) / (maxLineLength)) * 4;
            if(!smokeOn)
            {
                smoke.Play();
                smokeOn = true;
            }
            
        } else
        {
            if(smokeOn)
            {
                smoke.Stop();
                smokeOn = false;
            }
            pressReleaseCalc = 0;
        }

        // Distance between the player end of rope and barrier end point (max pull)
        // float playerToMaxDist = barrierX - line.GetPosition(1).x;
        //Debug.Log(lineLength);

        // Release rope on E press and are pulling the rope.
        if(playerRopePull.WasPressedThisFrame() && pullingRope)
        {
            ReleaseRope();
        }

        // Retract the rope after it is released.
        if(retractingRope)
        {
            Retracting();
        }
    }

    /// <summary>
    /// Activate/deactivate the barrier that stops the player from going beyond the max pull
    /// distance. 
    /// </summary>
    /// <param name="activate">
    /// True to activate, false to deactivate.
    /// </param>
    void ActivateBarrier(bool activate)
    {
        if(activate)
        {
            pullBarrier.enabled = true;
        } else
        {
            pullBarrier.enabled = false;
        }
    }

    /// <summary>
    /// Collection of the functions to perform when the rope is released.
    /// </summary>
    void ReleaseRope()
    {
        ActivateBarrier(false); //activate barrier
        //power.EnableInteraction(true); //enable lever interaction
        PlayerMovement.SetPlayerSpeed(oldPlayerSpeed); // reset player speed
        PlayerMovement.PLAYER_MOVEMENT.playerControls.Movement.Jump.Enable(); // allow player to jump
        pullingRope = false; // indicate we are no longer pulling rope
        retractingRope = true; // indicate rope is being retracted
        lastKnownPlayerPos = PlayerMovement.PLAYER_MOVEMENT.transform.position; // record last known player pos for retract
        ropeMap.Disable(); // disable the control map for rope pull
    }

    /// <summary>
    /// Collection of the functions to perform when the rope pull is started.
    /// </summary>
    void StartPull()
    {
        line.enabled = true;
        ActivateBarrier(true);
        ropeMap.Enable();
        //power.EnableInteraction(false); // stop player from interacting with lever
        oldPlayerSpeed = PlayerMovement.GetPlayerSpeed(); // retrieve curr player speed to set back to later
        PlayerMovement.SetPlayerSpeed(playerPullSpeed); // set player speed to pull speed
        PlayerMovement.PLAYER_MOVEMENT.playerControls.Movement.Jump.Disable(); // disable player jump
        pullingRope = true; // indicate we are pulling the rope
        Debug.Log("ROPE!");
    }

    /// <summary>
    /// Functions to perform when rope is released and retracting.
    /// </summary>
    void Retracting()
    {
        timeElapsed += Time.deltaTime;
        retractingPos = Vector3.Lerp(lastKnownPlayerPos, transform.position, 1f * timeElapsed);
        line.SetPosition(1, retractingPos);
        if(Mathf.Approximately(retractingPos.x, transform.position.x))
        {
            retractingRope = false;
            line.enabled = false;
            timeElapsed = 0f;
        }
    }

    /// <summary>
    /// Getter that determines if we are pulling the rope
    /// </summary>
    /// <returns></returns>
    public bool IsPullingRope()
    {
        return pullingRope;
    }
    /// <summary>
    /// Get pressure release speed calculation, based on length 
    /// of pulled rope.
    /// </summary>
    /// <returns>
    /// Pressure release speed.
    /// </returns>
    public float GetPressReleaseSpeed()
    {
        return pressReleaseCalc;
    }
}
