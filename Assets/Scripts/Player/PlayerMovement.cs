using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using NaughtyAttributes;

public class PlayerMovement : MonoBehaviour
{
    #region Variables

    //STATIC AND ENUM DECLARATIONS

    public static PlayerMovement PLAYER_MOVEMENT;

    public enum ePlayerState
    {
        moving,
        interacting,
        disabled
    }

    //INSCRIBED FIELDS

    [Header("Components")]
    [SerializeField] private Rigidbody playerRigid;
    [SerializeField] private CapsuleCollider playerCollider;

    [Header("Movement")]
    [SerializeField] private float jumpStrength = 3f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float wallAvoidanceSize = 0.1f;
    [SerializeField] private LayerMask playerCollisionLayers;

    [Header("Legacy")]
    [SerializeField] private float playerSpeed = 3f;

    //DYNAMIC FIELDS

    //Controls
    [HideInInspector] public ePlayerState playerState;
    [HideInInspector] public PlayerControls playerControls;
    private InputActionMap movementMap;
    private InputActionMap interactMap;
    private InputActionMap disabledMap;

    private InputActionMap currentMap;

    //Movement
    private bool isGrounded;

    //Interactable Range
    private Interactable closeInteractable;

    #endregion Variables

    private void Awake()
    {
        //sets the PLAYER_MOVEMENT static
        if(PLAYER_MOVEMENT == null)
        {
            PLAYER_MOVEMENT = this;
        }
        else
        {
            Debug.LogWarning("There are two PlayerMovements in this scene. Ignoring the one on " + this.gameObject);
        }

        //sets the playercontrols so it can get references from the InputSystem
        playerControls = new PlayerControls();

        movementMap = playerControls.Movement;
        interactMap = playerControls.Interacting;
        disabledMap = playerControls.Disabled;
    }

    private void Start()
    {
        //enables the moving action map, sets the state to moving
        SwitchPlayerState(ePlayerState.moving);
    }


    // Update is called once per frame
    void Update()
    {
        switch (playerState)
        {
            case ePlayerState.moving:
                MoveControlRead();
                break;
            case ePlayerState.interacting:
                InteractControlRead();
                break;
            case ePlayerState.disabled:
                DisabledControlRead();
                break;
        }
    }

    #region Action Map Control

    private void SwitchPlayerState(ePlayerState targetPlayerState)
    {
        //turns off the current action map, if it's set to something
        if(currentMap != null)
        {
            currentMap.Disable();
        }

        //sets the playerState, sets the currentMap to the desired movement map, then enables currentMap
        switch (targetPlayerState)
        {
            case ePlayerState.moving:
                playerState = ePlayerState.moving;
                currentMap = movementMap;
                currentMap.Enable();
                break;
            case ePlayerState.interacting:
                currentMap = interactMap;
                currentMap.Enable();
                break;
            case ePlayerState.disabled:
                currentMap = disabledMap;
                currentMap.Enable();
                break;
        }
    }

    #endregion Action Map Control

    #region Control Read Functions
    //reads player input for the Movement action map
    private void MoveControlRead()
    {
        if(movementMap.enabled == false)
        {
            Debug.LogWarning("Trying to read controls from the Movement action map, but it's disabled!");
            return;
        }

        if (movementMap.FindAction("Interact").triggered)
        {
            
        }

        //here's the movement-specific code that reads the controls
        if (movementMap.FindAction("Jump").triggered)
        {
            Jump();
        }

        //reads left/right movement
        float leftRightMovement = movementMap.FindAction("MoveLeftRight").ReadValue<float>();
        MoveLeftRight(leftRightMovement);
    }

    //reads player input for the Interact actions map
    private void InteractControlRead()
    {
        if(interactMap.enabled == false)
        {
            Debug.LogWarning("Trying to read controls from the Interact action map, but it's disabled!");
            return;
        }

        //todo: put in the interact control reading
    }

    //reads player input for the Disabled actions map
    private void DisabledControlRead()
    {
        if(disabledMap.enabled == false)
        {
            Debug.LogWarning("Trying to read controls from the Disabled action map, but it's disabled (like turned off)");
            return;
        }

        //todo: put in disabled control reading
    }
    #endregion Control Read Functions

    #region Movement

    //starts jump
    private void Jump()
    {
        if(isGrounded == false)
        {
            return;
        }

        playerRigid.velocity = playerRigid.velocity + Vector3.up * jumpStrength;
        isGrounded = false;
    }

    //moves the player left and right
    private void MoveLeftRight(float leftRightMovement)
    {
        //zeros out the velocity
        playerRigid.velocity = new Vector3(0, playerRigid.velocity.y, 0);

        //quick little capsulecast in the direction of the playermovement so the player doesn't stick to walls
        //works by casting a small sphere where the player would be moving, and then if that moves into a wall, it stops the player moving in that direction
        //otherwise the player would be able to stick to walls by constantly running into them
        if (Physics.CapsuleCast(transform.position, transform.position, playerCollider.radius, transform.right * leftRightMovement, wallAvoidanceSize, playerCollisionLayers))
        {
            return;
        }
        else
        {
            playerRigid.velocity = playerRigid.velocity + Vector3.right * leftRightMovement * moveSpeed;
        }
    }

    //interacts with nearby objects
    private void Interact()
    {

    }

    #endregion Movement

    #region Interactable Range

    public void SetCloseInteractable(Interactable interactable)
    {
        closeInteractable = interactable;
        Debug.Log("set closest interactable");
    }

    public void ClearCloseInteractable()
    {
        closeInteractable = null;
        Debug.Log("cleared close interactable");
    }

    #endregion Interactable Range

    //collision checks for grounding and jumping
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") && collision.gameObject.transform.position.y < transform.position.y) isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = false;
    }
}
