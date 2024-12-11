using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using NaughtyAttributes;
using TMPro;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    #region Variables

    //STATIC AND ENUM DECLARATIONS

    public static PlayerMovement PLAYER_MOVEMENT;

    public enum ePlayerState
    {
        moving,
        interacting,
        disabled,
        ladderClimbing
    }

    [SerializeField] private InputActionReference PauseButton;
    //INSCRIBED FIELDS

    [Header("Components")]
    [SerializeField] private Rigidbody playerRigid;
    [SerializeField] private CapsuleCollider playerCollider;
    public PlayerPickup playerPickup;
    [SerializeField] private Interacter playerInteracter;
    public Camera mainCamera;

    [Header("Movement")]
    [SerializeField] private float jumpStrength = 3f;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float wallAvoidanceSize = 0.1f;
    [SerializeField] private float wallAvoidanceHeight = 2f;
    [SerializeField] private LayerMask playerCollisionLayers;

    [Header("Ladder")]
    [SerializeField] private float ladderGrabRange;
    [SerializeField] private float ladderClimbSpeed;
    [SerializeField] private LayerMask ladderLayerMask;

    [Header("Interaction")]
    [SerializeField] private TextMeshProUGUI interactablePromptText;
    public float cursorSpeed;

    [Header("Items")]
    [SerializeField] private TextMeshProUGUI itemPromptText;
    public Transform itemHolder;

    [Header("Animation")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Transform animatorTransform;

    //DYNAMIC FIELDS

    //Controls
    [HideInInspector] public ePlayerState playerState;
    [HideInInspector] public PlayerControls playerControls;
    private InputActionMap movementMap;
    private InputActionMap interactMap;
    private InputActionMap disabledMap;
    private InputActionMap ladderMap;

    private InputActionMap currentMap;

    //Movement
    private bool isGrounded;

    //Ladder
    private Ladder currentLadder;
    private float currentLadderClimbPercent;

    //Interactable Range
    [HideInInspector] public Interactable closeInteractable;
    [HideInInspector] public Interactable activeInteractable;

    //Item Range
    [HideInInspector] public Item closeItem;
    [HideInInspector] public Item heldItem;

    //Animation
    Vector3 pointDirection;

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
        ladderMap = playerControls.LadderClimbing;

        //sets interaction prompt text
        interactablePromptText.text = " ";
        itemPromptText.text = " ";
    }

    private void Start()
    {
        //enables the moving action map, sets the state to moving
        SwitchPlayerState(ePlayerState.moving);

        //overrides typical enabling since it breaks down if the state is switched while a button is being held
        ladderMap.Enable();

        pointDirection = Vector3.forward;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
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
            case ePlayerState.ladderClimbing:
                LadderControlRead();
                break;
        }
    }

    #region Action Map Control

    public void SwitchPlayerState(ePlayerState targetPlayerState)
    {
        Debug.Log("Switching Player State to " + targetPlayerState);
        //turns off the current action map, if it's set to something
        if(currentMap != null)
        {
            if(currentMap != ladderMap)
            {
                currentMap.Disable();
            }
        }

        //sets the playerState, sets the currentMap to the desired movement map, then enables currentMap
        switch (targetPlayerState)
        {
            case ePlayerState.moving:
                playerState = ePlayerState.moving;

                //locks + hides the cursor in movement mode
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                currentMap = movementMap;
                currentMap.Enable();
                break;
            case ePlayerState.interacting:
                playerState = ePlayerState.interacting;
                currentMap = interactMap;
                currentMap.Enable();
                break;
            case ePlayerState.disabled:
                playerState = ePlayerState.disabled;
                currentMap = disabledMap;
                currentMap.Enable();
                break;
            case ePlayerState.ladderClimbing:
                playerState = ePlayerState.ladderClimbing;
                currentMap = ladderMap;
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
            Interact();
            return;
        }

        //here's the movement-specific code that reads the controls
        if (movementMap.FindAction("Jump").triggered)
        {
            Jump();
        }

        if (movementMap.FindAction("Pickup").triggered)
        {
            Pickup();
        }

        //reads left/right movement
        float leftRightMovement = movementMap.FindAction("MoveLeftRight").ReadValue<float>();
        MoveLeftRight(leftRightMovement);

        if (movementMap.FindAction("ClimbUp").triggered)
        {
            CheckStartClimbUp();
        }

        if (movementMap.FindAction("ClimbDown").triggered)
        {
            CheckStartClimbDown();
        }
    }

    //reads player input for the Interact actions map
    private void InteractControlRead()
    {
        if(interactMap.enabled == false)
        {
            Debug.LogWarning("Trying to read controls from the Interact action map, but it's disabled!");
            return;
        }

        if (interactMap.FindAction("EndInteract").triggered)
        {
            EndInteract();
            return;
        }

        if (activeInteractable.inputsUsed.HasFlag(Interactable.eInputsUsed.CursorDelta))
        {
            Vector2 cursorDelta = interactMap.FindAction("CursorDelta").ReadValue<Vector2>();
            activeInteractable.ReceiveCursorDeltaInformation(cursorDelta);
        }

        if (activeInteractable.inputsUsed.HasFlag(Interactable.eInputsUsed.Select))
        {
            bool select = interactMap.FindAction("Select").triggered;
            activeInteractable.RecieveSelectInformation(select);
        }

        if (activeInteractable.inputsUsed.HasFlag(Interactable.eInputsUsed.SelectHold))
        {
            float selectHold = interactMap.FindAction("Select").ReadValue<float>();
            bool held;
            if(selectHold > 0.5f)
            {
                held = true;
            }
            else
            {
                held = false;
            }
            activeInteractable.RecieveSelectHeldInformation(held);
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

    private void LadderControlRead()
    {
        float climb = ladderMap.FindAction("ClimbUpDown").ReadValue<float>();
        ClimbLadder(climb);
    }
    #endregion Control Read Functions

    #region Movement Action Map

    //starts jump
    private void Jump()
    {
        Debug.Log(isGrounded);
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

        //handles animation and movement rotation
        if(leftRightMovement == 0)
        {
            playerAnimator.SetTrigger("Idle");
        }
        else
        {
            playerAnimator.SetTrigger("Walk");
            if (leftRightMovement > 0)
            {
                if(pointDirection != Vector3.right)
                {
                    pointDirection = Vector3.right;
                    Quaternion rot = new Quaternion();
                    rot.SetLookRotation(Vector3.right);

                    animatorTransform.localRotation = rot;
                }
            }
            else
            {
                if(pointDirection != Vector3.left)
                {
                    pointDirection = Vector3.left;
                    Quaternion rot = new Quaternion();
                    rot.SetLookRotation(Vector3.left);

                    animatorTransform.localRotation = rot;
                }
            }
        }

        //quick little capsulecast in the direction of the playermovement so the player doesn't stick to walls
        //works by casting a small sphere where the player would be moving, and then if that moves into a wall, it stops the player moving in that direction
        //otherwise the player would be able to stick to walls by constantly running into them
        // if (Physics.CapsuleCast(transform.position - Vector3.up * (0.5f * wallAvoidanceHeight), transform.position + Vector3.up * (0.5f * wallAvoidanceHeight), playerCollider.radius, transform.right * leftRightMovement, wallAvoidanceSize, playerCollisionLayers))
        // {
        //     return;
        // }
        // else
        // {
            playerRigid.velocity = playerRigid.velocity + Vector3.right * leftRightMovement * moveSpeed;
        //}
    }

    //interacts with nearby objects
    private void Interact()
    {
        //checks if there is a close interactable
        if(closeInteractable == null)
        {
            return;
        }

        //checks if the interactable can be interacted with
        if(closeInteractable.canInteract == false)
        {
            return;
        }

        //checks if players hands are empty or full
        if(closeInteractable.CanInteractCheck() == false)
        {
            return;
        }

        //checks if it's a simple 1-button interactable or a more complicated one
        if (closeInteractable.simpleInteractable)
        {
            closeInteractable.SimpleInteract();
            UpdateInteractablePromptText(closeInteractable);
        }
        else
        {
            
            //zeroes out x-velocity to stop any weird scooting around
            playerRigid.velocity = new Vector3(0, playerRigid.velocity.y, 0);

            //switches the player state to interacting
            SwitchPlayerState(ePlayerState.interacting);
            activeInteractable = closeInteractable;

            //checks if the active interactable uses the cursor, then sets it active if needed
            /*
            if (activeInteractable.inputsUsed.HasFlag(Interactable.eInputsUsed.CursorDelta))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            */

            activeInteractable.PlayerStartInteraction();
        }
    }

    private void Pickup()
    {
        if(heldItem == null)
        {
            Debug.Log("held item null");
            if(closeItem == null)
            {
                //does nothing if there's no held item or item nearby
                return;
            }
            else
            {
                //picks up the closest item if there's no held item
                closeItem.PickUpItem();
            }
        }
        else
        {
            if(closeItem == null)
            {
                Debug.Log("attempting drop item");
                //drops held item if there's no item nearby
                heldItem.DropItem();
            }
            else
            {
                //drops held item, picks up close item
                heldItem.DropItem();
                closeItem.PickUpItem();
            }
        }
        if(closeInteractable != null)
        {
            UpdateInteractablePromptText(closeInteractable);
        }
    }

    private void CheckStartClimbUp()
    {
        Debug.Log("checked climb up");
        Collider[] ladderColliders = Physics.OverlapSphere(transform.position, ladderGrabRange, ladderLayerMask);
        Ladder grabbedLadder;

        foreach(Collider coll in ladderColliders)
        {
            if (coll.gameObject.CompareTag("Ladder"))
            {
                grabbedLadder = coll.gameObject.GetComponentInParent<Ladder>();
                if(grabbedLadder != null)
                {
                    Debug.Log("grabbed ladder");
                    if(coll == grabbedLadder.ladderBottomCollider)
                    {
                        StartClimb(grabbedLadder, true);
                    }
                    else
                    {

                    }
                }
                else
                {
                    Debug.LogWarning("Couldn't find a Ladder script on a grabbed ladder");
                }
            }
        }
    }

    private void CheckStartClimbDown()
    {
        Debug.Log("checked climb down");
        Collider[] ladderColliders = Physics.OverlapSphere(transform.position, ladderGrabRange, ladderLayerMask);
        Ladder grabbedLadder;

        foreach (Collider coll in ladderColliders)
        {
            if (coll.gameObject.CompareTag("Ladder"))
            {
                grabbedLadder = coll.gameObject.GetComponentInParent<Ladder>();
                if (grabbedLadder != null)
                {
                    if (coll == grabbedLadder.ladderTopCollider)
                    {
                        StartClimb(grabbedLadder, false);
                    }
                    else
                    {

                    }
                }
                else
                {
                    Debug.LogWarning("Couldn't find a Ladder script on a grabbed ladder");
                }
            }
        }
    }

    #endregion Movement Action Map

    #region Interact Action Map

    private void EndInteract()
    {
        //calls the end interaction function on the interactable currently being messed with
        activeInteractable.PlayerEndInteraction();
        activeInteractable = null;
        SwitchPlayerState(ePlayerState.moving);
    }

    #endregion Interact Action Map

    #region Ladder Action Map

    private void ClimbLadder(float dir)
    {
        float change = dir * ladderClimbSpeed * Time.deltaTime;
        currentLadderClimbPercent = currentLadderClimbPercent + change;

        if(currentLadderClimbPercent < 0)
        {
            EndClimb(true);
            return;
        }

        if(currentLadderClimbPercent > 1)
        {
            EndClimb(false);
            return;
        }

        transform.position = currentLadder.GetLadderClimbPosition(currentLadderClimbPercent);
    }

    #endregion Ladder Action Map

    #region Interactable/Item Range

    public void SetCloseInteractable(Interactable interactable)
    {
        closeInteractable = interactable;
        UpdateInteractablePromptText(interactable);
        //Debug.Log("set closest interactable");
    }

    public void ClearCloseInteractable()
    {
        closeInteractable = null;
        interactablePromptText.text = " ";
        //Debug.Log("cleared close interactable");
    }

    public void SetCloseItem(Item item)
    {
        closeItem = item;
        itemPromptText.text = item.pickupPromptText;
    }

    public void ClearCloseItem()
    {
        closeItem = null;
        if(heldItem == null)
        {
            itemPromptText.text = " ";
        }
        else
        {
            itemPromptText.text = heldItem.dropPromptText;
        }
    }

    public void RemovePlayerHeldItem()
    {
        if(heldItem == null)
        {
            return;
        }
        heldItem.DestroyItem();
    }

    public void ForceItemIntoHand(InventoryManager.eItemType itemType)
    {
        if(heldItem != null)
        {
            Debug.LogWarning("Trying to give the player an item, but they're already holding something");
            return;
        }

        Item itemToHold = InventoryManager.INVENTORY_MANAGER.CreateItem(itemType, transform.position);

        playerPickup.SeeItem(itemToHold);

        itemToHold.PickUpItem();

        UpdateItemPromptText();
    }

    public void ForceStopInteract()
    {
        if(activeInteractable == null)
        {
            return;
        }
        SwitchPlayerState(ePlayerState.moving);
        activeInteractable.PlayerEndInteraction();
        if(activeInteractable != null)
        {
            //playerInteracter.SeeInteractable(activeInteractable);
            activeInteractable = null;
        }
        else
        {
            Debug.Log("already null");
        }
        
    }

    public void HidePromptText()
    {
        interactablePromptText.gameObject.SetActive(false);
        itemPromptText.gameObject.SetActive(false);
    }

    public void ShowPromptText()
    {
        interactablePromptText.gameObject.SetActive(true);
        itemPromptText.gameObject.SetActive(true);
    }

    public void ShowTextForEndInteract(string text)
    {
        interactablePromptText.text = text;
        interactablePromptText.gameObject.SetActive(true);
    }

    public void UpdateItemPromptText()
    {
        if(closeItem != null)
        {
            itemPromptText.text = closeItem.pickupPromptText;
        }
        else
        {
            if(heldItem != null)
            {
                itemPromptText.text = heldItem.dropPromptText;
            }
            else
            {
                itemPromptText.text = " ";
            }
        }
    }

    public void UpdateInteractablePromptText(Interactable interactable)
    {
        if (interactable.needsEmptyHands && heldItem != null)
        {
            interactablePromptText.text = " ";
            return;
        }

        if (interactable.needsFullHands && heldItem == null)
        {
            interactablePromptText.text = " ";
            return;
        }

        if (heldItem != null)
        {
            if (interactable.itemsAccepted.Contains(heldItem.itemType) == false)
            {
                interactablePromptText.text = " ";
                return;
            }
        }

        interactablePromptText.text = interactable.interactionPrompt;
    }

    #endregion Interactable/Item Range

    #region Ladder

    private void StartClimb(Ladder ladderToClimb, bool bottomTrueTopFalse)
    {
        Debug.Log("started climb");
        SwitchPlayerState(ePlayerState.ladderClimbing);
        currentLadder = ladderToClimb;
        playerRigid.detectCollisions = false;
        playerRigid.isKinematic = true;

        playerAnimator.SetTrigger("Climb");
        if(pointDirection != Vector3.back)
        {
            pointDirection = Vector3.back;
            Quaternion rot = new Quaternion();
            rot.SetLookRotation(Vector3.back);

            animatorTransform.localRotation = rot;
        }

        if (bottomTrueTopFalse)
        {
            currentLadderClimbPercent = 0.1f;
            transform.position = currentLadder.GetLadderClimbPosition(currentLadderClimbPercent);
        }
        else
        {
            currentLadderClimbPercent = 0.9f;
            transform.position = currentLadder.GetLadderClimbPosition(currentLadderClimbPercent);
        }
    }

    private void EndClimb(bool bottomTrueTopFalse)
    {
        playerRigid.isKinematic = false;
        playerRigid.detectCollisions = true;
        SwitchPlayerState(ePlayerState.moving);

        playerAnimator.SetTrigger("Idle");

        if (bottomTrueTopFalse)
        {
            transform.position = currentLadder.ladderExitBottom.position;
        }
        else
        {
            transform.position = currentLadder.ladderExitTop.position;
        }

        currentLadder = null;
    }

    #endregion Ladder

    //collision checks for grounding and jumping
    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log(collision.collider.gameObject.name);
        // Added so the child tag of balloon is compared, not parent.
        GameObject collisionOb = collision.collider.gameObject;
        if (collisionOb.CompareTag("Ground")) isGrounded = true;
        // Jay note: I had to get rid of the 2nd condition bc balloon transform always greater.
        //if (collision.gameObject.CompareTag("Ground") && collision.gameObject.transform.position.y < transform.position.y) isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        Debug.LogWarning("NOT GROUNDED");
        GameObject collisionOb = collision.collider.gameObject;
        if (collisionOb.CompareTag("Ground")) isGrounded = false;
    }

    public static Rigidbody GetPlayerRigid()
    {
        return PLAYER_MOVEMENT.playerRigid;
    }

    /// <summary>
    /// Added by Jay! I'm using this to set the player speed during the rope pull.
    /// </summary>
    public static void SetPlayerSpeed(float newSpeed)
    {
        PLAYER_MOVEMENT.moveSpeed = newSpeed;
    }
    public static float GetPlayerSpeed()
    {
        return PLAYER_MOVEMENT.moveSpeed;
    }
    /// need something that lets me turn off player interactrer!
}
