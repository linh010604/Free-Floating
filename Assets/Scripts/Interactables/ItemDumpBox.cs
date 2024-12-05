using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Wwise;

public class ItemDumpBox : Interactable
{
    [SerializeField] private AK.Wwise.Event clunkSoundEvent;

    public override void SimpleInteract()
    {
        base.SimpleInteract();
        InventoryManager.eItemType itemType = PlayerMovement.PLAYER_MOVEMENT.heldItem.itemType;
        PlayerMovement.PLAYER_MOVEMENT.RemovePlayerHeldItem();
        //Debug.Log("deposited held item");

        InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(itemType, 1);
       
    }
}
