using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
        MousePos = 0,
    }

    public eInputsUsed inputsUsed;

    public string interactionPrompt;

    //called when the player starts interacting with this object
    public virtual void PlayerStartInteraction()
    {

    }

    //called when the player stops interacting with this object
    public virtual void PlayerEndInteraction()
    {

    }

    #region Input Recieving Functions
    //these all get specific types of input from PlayerMovement
    //it's a little hacky - let me know if you think i should change it

    //gets a Vector2 of the mouseposition
    public virtual void ReceiveMousePosInformation(Vector2 playerInput)
    {

    }
    #endregion Input Receiving Functions
}
