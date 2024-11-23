using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class Overheat : Interactable
{
    /// Line rendered that acts as the pullable rope.
    LineRenderer line;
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

    // temp
    Power power;
    // Start is called before the first frame update
    void Start()
    {
        ropeMap = PlayerMovement.PLAYER_MOVEMENT.playerControls.RopePull;
        playerRopePull = PlayerMovement.PLAYER_MOVEMENT.playerControls.RopePull.RopePull;
        line = GetComponentInChildren<LineRenderer>();
        power = transform.parent.GetChild(3).GetComponent<Power>();
        
    }

    /// <summary>
    /// This is enabling the pull, and enables the button press that ends it.
    /// </summary>
    public override void PlayerStartInteraction()
    {
        line.enabled = true;
        ropeMap.Enable();
        power.EnableInteraction(false);
        PlayerMovement.PLAYER_MOVEMENT.SwitchPlayerState(PlayerMovement.ePlayerState.moving); // need the character to move during this interaction
        oldPlayerSpeed = PlayerMovement.GetPlayerSpeed(); // retrieve curr player speed to set back to later
        PlayerMovement.SetPlayerSpeed(playerPullSpeed);

        PlayerMovement.PLAYER_MOVEMENT.playerControls.Movement.Jump.Disable();
        pullingRope = true;
        Debug.Log("ROPE!");

    }

    public override void PlayerEndInteraction()
    {
       
    }

    // Update is called once per frame
    float timeElapsed = 0f;
    Vector3 retractingPos;
    Vector3 lastKnownPlayerPos;
    void Update()
    {



        if(pullingRope)
        {
            line.SetPosition(0, transform.position);
            line.SetPosition(1, PlayerMovement.PLAYER_MOVEMENT.transform.position);
        }

        if(playerRopePull.WasPressedThisFrame() && pullingRope)
        {
            power.EnableInteraction(true);
            PlayerMovement.SetPlayerSpeed(oldPlayerSpeed);
            PlayerMovement.PLAYER_MOVEMENT.playerControls.Movement.Jump.Enable();
            pullingRope = false;
            retractingRope = true;
            lastKnownPlayerPos = PlayerMovement.PLAYER_MOVEMENT.transform.position;
            ropeMap.Disable();
            // line.SetPosition(0, transform.position);
            // line.SetPosition(1, transform.position);
        }

        if(retractingRope)
        {
            timeElapsed += Time.deltaTime;
            retractingPos = Vector3.Lerp(lastKnownPlayerPos, transform.position, 1f * timeElapsed);
            
            line.SetPosition(1, retractingPos);

            if(Mathf.Approximately(retractingPos.x, transform.position.x))
            {
                Debug.Log("HIIIIIII");
                retractingRope = false;
                line.enabled = false;
                timeElapsed = 0f;
            }
        }
    }


}
