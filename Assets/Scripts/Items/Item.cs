using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public InventoryManager.eItemType itemType;

    public string pickupPromptText;
    public string dropPromptText;

    [SerializeField] private Rigidbody itemRigid;

    public void PickUpItem()
    {
        PlayerMovement.PLAYER_MOVEMENT.heldItem = this;
        this.transform.parent = PlayerMovement.PLAYER_MOVEMENT.itemHolder;
        this.transform.position = PlayerMovement.PLAYER_MOVEMENT.itemHolder.position;
        itemRigid.isKinematic = true;
        itemRigid.detectCollisions = false; // added by Jay, this line makes it so items of collider(when kinematic) do not halt ships rigidbody movement

    }

    public void DropItem()
    {
        PlayerMovement.PLAYER_MOVEMENT.heldItem = null;
        this.transform.parent = null;
        this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y, 0);
        itemRigid.isKinematic = false;
        itemRigid.detectCollisions = true; // turn it back on here 
    }

    public void DestroyItem()
    {
        PlayerMovement.PLAYER_MOVEMENT.heldItem = null;
        //PlayerMovement.PLAYER_MOVEMENT.playerPickup.ForgetItem(this);
        Destroy(this.gameObject);
    }


}
 