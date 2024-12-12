using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using Wwise;

public class ItemDumpBox : Interactable
{
    [SerializeField] private AK.Wwise.Event clunkSoundEvent;

    [SerializeField] private Animator anim;
    public bool startedOpen = false;
    public bool startedClose = false;

    protected override void Awake() {
        base.Awake();
        if (anim == null) anim = GetComponentInChildren<Animator>();
    }

    void Update() {
        if (playerInFront) {
            startedClose = false;
            if (!startedOpen) {
                startedOpen = true;
                Debug.Log("Start Open Anim!");
                anim.Play("OpenIdle");
            }
        } else {
            startedOpen = false;
            if (!startedClose) {
                Debug.Log("Start Close Anim");
                startedClose = true;
                anim.Play("ClosedIdle");
            }
        }
    }

    public void OnCollisionEnter(Collision coll) {
        // 7 is the player layer
        if (coll.gameObject.layer != 7) return;
        playerInFront = true;
    }

    void OnCollisionExit(Collision coll) {
        // 7 is the player layer
        if (coll.gameObject.layer != 7) return;
        playerInFront = true;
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
