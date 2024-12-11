using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using Wwise;

public class ItemDumpBox : Interactable
{
    [SerializeField] private AK.Wwise.Event clunkSoundEvent;

    [SerializeField] private Animator anim;

    protected override void Awake() {
        base.Awake();
        if (anim == null) anim = GetComponentInChildren<Animator>();
    }

    void Update() {
        if (playerInFront) {
            anim.SetBool("Close", false);
            anim.SetBool("Open", true);
        } else {
            anim.SetBool("Open", false);
            anim.SetBool("Close", true);
        }
    }


    public override void SimpleInteract()
    {
        clunkSoundEvent.Post(gameObject);
        base.SimpleInteract();
        InventoryManager.eItemType itemType = PlayerMovement.PLAYER_MOVEMENT.heldItem.itemType;
        PlayerMovement.PLAYER_MOVEMENT.RemovePlayerHeldItem();
        //Debug.Log("deposited held item");

        InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(itemType, 1);
       
    }

    
}
