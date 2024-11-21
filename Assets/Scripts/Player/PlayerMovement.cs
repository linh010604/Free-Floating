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
        disabled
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

    [Header("Interaction")]
    [SerializeField] private TextMeshProUGUI interactablePromptText;
    public float cursorSpeed;

    [Header("Items")]
    [SerializeField] private TextMeshProUGUI itemPromptText;
    public Transform itemHolder;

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
    public Interactable closeInteractable;
    public Interactable activeInteractable;

    //Item Range
    public Item closeItem;
    public Item heldItem;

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

        //sets interaction prompt text
        interactablePromptText.text = " ";
        itemPromptText.text = " ";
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
        Debug.Log("Switching Player State to " + targetPlayerState);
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

        //quick little capsulecast in the direction of the playermovement so the player doesn't stick to walls
        //works by casting a small sphere where the player would be moving, and then if that moves into a wall, it stops the player moving in that direction
        //otherwise the player would be able to stick to walls by constantly running into them
        if (Physics.CapsuleCast(transform.position - Vector3.up * (0.5f * wallAvoidanceHeight), transform.position + Vector3.up * (0.5f * wallAvoidanceHeight), playerCollider.radius, transform.right * leftRightMovement, wallAvoidanceSize, playerCollisionLayers))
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
}
