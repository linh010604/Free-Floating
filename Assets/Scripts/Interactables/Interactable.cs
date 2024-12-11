using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;

public class Interactable : MonoBehaviour
{
    //IMPORTANT
    //for the coders who aren't familiar with subclasses
    //this is a superclass for the interactables
    //if you're setting up a new interactable, make a new script and cahnge the type (where it says ScriptName : Monobehaviour) from Monobehaviour to Interactable
    //you can then override these virtual functions within your new subclass
    //ask Ethan / someone else who knows subclasses if you want more info, I'm always happy to help out
    //TL:DR don't mess with these functions unless you're sure about what you're doing

    [Flags] public enum eInputsUsed
    {
        CursorDelta = 0,
        Select = 1,
        SelectHold = 2
    }

    public eInputsUsed inputsUsed;

    public string interactionPrompt;
    public string stopInteractionPrompt;

    [Header("Interaction Requirements")]
    public bool needsEmptyHands;
    public bool needsFullHands;
    public List<InventoryManager.eItemType> itemsAccepted = new List<InventoryManager.eItemType>();

    [Header("Simple Interactable")]
    public bool simpleInteractable;
    [SerializeField] float interactCooldownTime;

    //interaction cooldown
    [HideInInspector] public bool canInteract = true;
    private IEnumerator simpleInteractCooldownRoutine;
    
    // whether the player is current in front of the interactable
    [HideInInspector] public bool playerInFront;

    protected float cursorSpeed;

    protected virtual void Awake()
    {
        canInteract = true;
        cursorSpeed = PlayerMovement.PLAYER_MOVEMENT.cursorSpeed;
    }

    //called when the player starts interacting with this object
    public virtual void PlayerStartInteraction()
    {
        PlayerMovement.PLAYER_MOVEMENT.HidePromptText();
    }

    //called when the player stops interacting with this object
    public virtual void PlayerEndInteraction()
    {
        PlayerMovement.PLAYER_MOVEMENT.ShowPromptText();
    }

    public virtual bool CanInteractCheck()
    {
        if(PlayerMovement.PLAYER_MOVEMENT.heldItem != null)
        {
            if (needsEmptyHands)
            {
                return false;
            }
            
            if(itemsAccepted.Contains(PlayerMovement.PLAYER_MOVEMENT.heldItem.itemType) == false)
            {
                return false;
            }
        }

        if(PlayerMovement.PLAYER_MOVEMENT.heldItem == null && needsFullHands)
        {
            return false;
        }

        return true;
    }

    #region Input Recieving Functions
    //these all get specific types of input from PlayerMovement
    //it's a little hacky - let me know if you think i should change it

    //gets a Vector2 of the mouseposition
    public virtual void ReceiveCursorDeltaInformation(Vector2 playerInput)
    {
        //nothing here rn
    }

    public virtual void RecieveSelectInformation(bool playerInput)
    {
        //nothing here rn
    }

    public virtual void RecieveSelectHeldInformation(bool playerInput)
    {
        //nothin rn
    }

    #endregion Input Receiving Functions

    public virtual void SimpleInteract()
    {
        if(simpleInteractCooldownRoutine == null)
        {
            simpleInteractCooldownRoutine = SimpleInteractCooldownRoutine();
            StartCoroutine(simpleInteractCooldownRoutine);
        }
    }

    private IEnumerator SimpleInteractCooldownRoutine()
    {
        //canInteract = false;
        yield return new WaitForSeconds(interactCooldownTime);
        canInteract = true;
        simpleInteractCooldownRoutine = null;
    }
}
