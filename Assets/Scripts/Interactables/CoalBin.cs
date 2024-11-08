using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoalBin : Interactable
{
    public override void SimpleInteract()
    {
        base.SimpleInteract();
        PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.coal);
    }
}
