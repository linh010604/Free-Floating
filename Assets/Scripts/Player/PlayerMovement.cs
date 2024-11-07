using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement PLAYER_MOVEMENT;
    [Header("Components")]
    [SerializeField] private Rigidbody playerRigid;
    [SerializeField] private Collider playerCollider;

    [Header("Jump")]
    [SerializeField] private float jumpStrength = 3f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("Legacy")]
    [SerializeField] private float playerSpeed = 3f;
    [SerializeField] private bool isGrounded;

    [HideInInspector] public PlayerControls playerControls;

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
    }

    private void Start()
    {

        //enables the Movement action map right off the bat
        playerControls.Movement.Enable();
    }


    // Update is called once per frame
    void Update()
    {
        //what happens if movement is enabled
        if (playerControls.Movement.enabled)
        {
            //checks if jump is triggered
            if (playerControls.Movement.Jump.triggered)
            {
                Jump();
            }

            //reads left/right movement
            float leftRightMovement = playerControls.Movement.MoveLeftRight.ReadValue<float>();
            MoveLeftRight(leftRightMovement);
        }

        //space for other Action Maps
    }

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

    private void MoveLeftRight(float leftRightMovement)
    {
        //if(Physics.CapsuleCast)
        playerRigid.velocity = new Vector3(0, playerRigid.velocity.y, 0);
        playerRigid.velocity = playerRigid.velocity + Vector3.right * leftRightMovement * moveSpeed;
    }

    #endregion Movement

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") && collision.gameObject.transform.position.y < transform.position.y) isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = false;
    }

    /*
    //Jump Coroutine
    private IEnumerator JumpRoutine(float jumpStrength)
    {
        playerRigid.velocity = new Vector3(playerRigid.velocity.x, jumpStrength, playerRigid.velocity.z);
        isGrounded = false;

        yield return new WaitUntil
        (
            OnCollisionEnter(C
        )
    }
    */
}
