using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDumpBox : Interactable
{
    public override void SimpleInteract()
    {
        base.SimpleInteract();
        PlayerMovement.PLAYER_MOVEMENT.RemovePlayerHeldItem();
        Debug.Log("deposited held item");
    }
}
