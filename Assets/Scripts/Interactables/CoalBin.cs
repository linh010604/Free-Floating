using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoalBin : Interactable
{
    // temp added by jay to start with some coal
    void Start()
    {
        InventoryManager.INVENTORY_MANAGER.coalCount += 5;
    }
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
        InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(InventoryManager.eItemType.coal, -1);
        PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.coal);
    }
}
