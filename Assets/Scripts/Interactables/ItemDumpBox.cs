using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using Wwise;

public class ItemDumpBox : Interactable
{
    [SerializeField] private AK.Wwise.Event clunkSoundEvent;

    [Header("Animation")]
    [SerializeField] private Animator anim;
    [SerializeField] private float openDistance;
    [SerializeField] private Transform playerTrans;
    private bool chestOpen = false;

    protected override void Awake() {
        base.Awake();
        if (anim == null) anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        float dist = Vector3.Distance(this.transform.position, playerTrans.position);
        if(dist < openDistance && chestOpen == false)
        {
            anim.SetBool("Open", true);
            chestOpen = true;
        }

        if(dist >= openDistance && chestOpen)
        {
            Debug.Log("Closed chest");
            anim.SetBool("Open", false);
            chestOpen = false;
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
