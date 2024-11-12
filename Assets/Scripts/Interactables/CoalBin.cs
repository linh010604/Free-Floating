using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoalBin : Interactable
{
    private void Update()
    {
        if(InventoryManager.INVENTORY_MANAGER.coalCount == 0)
        {
            canInteract = false;
        }
        if(InventoryManager.INVENTORY_MANAGER.coalCount > 0)
        {
            canInteract = true;
        }
    }

    public override void SimpleInteract()
    {
        base.SimpleInteract();
        PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.coal);
    }
}
