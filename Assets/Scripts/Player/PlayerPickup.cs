using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerPickup : MonoBehaviour
{
    private List<Item> itemsInRange = new List<Item>();
    private Item currentClosestItem = null;

    [SerializeField] private float itemPickupRange;
    [SerializeField] private LayerMask itemLayers;
    [SerializeField] private TextMeshProUGUI itemPromptText;

    private void Update()
    {
        EasyUpdateItem();
    }

    private void EasyUpdateItem()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, itemPickupRange, itemLayers);
        List<Item> easyItemsInRange = new List<Item>();
        foreach(Collider collider in hitColliders)
        {
            if(collider.gameObject.CompareTag("Item"))
            {
                Item item = collider.gameObject.GetComponent<Item>();
                easyItemsInRange.Add(item);
            }
        }

        Item closestItem = EasyGetClosestItem(easyItemsInRange);
        PlayerMovement.PLAYER_MOVEMENT.closeItem = closestItem;

        //Debug.Log(closestItem);

        if (closestItem != null)
        {
            SetPickupText(closestItem);
        }
        else
        {
            if(PlayerMovement.PLAYER_MOVEMENT.heldItem != null)
            {
                SetDropText(PlayerMovement.PLAYER_MOVEMENT.heldItem);
            }
            else
            {
                itemPromptText.text = " ";
            }
        }

    }

    private void SetPickupText(Item item)
    {
        itemPromptText.text = item.pickupPromptText;
    }

    private void SetDropText(Item item)
    {
        itemPromptText.text = item.dropPromptText;
    }

        /*
    private void UpdateItemPrompt(Item item)
    {
        //Debug.Log(PlayerMovement.PLAYER_MOVEMENT.heldItem);
        //Debug.Log(closestItem);
        if (item != currentClosestItem)
        {
            if (item == null)
            {
                PlayerMovement.PLAYER_MOVEMENT.ClearCloseItem();
                //Debug.Log("clearing closest item");
            }
            else
            {
                PlayerMovement.PLAYER_MOVEMENT.SetCloseItem(closestItem);
                //Debug.Log("setting closest item " + closestItem);
            }

            currentClosestItem = closestItem;
        }
    }
        */

    private Item EasyGetClosestItem(List<Item> easyItemsInRange)
    {
        Item closestItem = null;
        foreach (Item item in easyItemsInRange)
        {
            if (item != PlayerMovement.PLAYER_MOVEMENT.heldItem)
            {
                if (closestItem == null)
                {
                    closestItem = item;
                }
                else
                {
                    if (Vector3.Distance(transform.position, item.transform.position) < Vector3.Distance(transform.position, closestItem.transform.position))
                    {
                        closestItem = item;
                    }
                }
            }
        }

        return closestItem;
    }

    private Item GetClosestItem()
    {
        Item closestItem = null;
        foreach (Item item in itemsInRange)
        {
            if(item != PlayerMovement.PLAYER_MOVEMENT.heldItem)
            {
                if (closestItem == null)
                {
                    closestItem = item;
                }
                else
                {
                    if (Vector3.Distance(transform.position, item.transform.position) < Vector3.Distance(transform.position, closestItem.transform.position))
                    {
                        closestItem = item;
                    }
                }
            }
        }

        return closestItem;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            Item item = other.gameObject.GetComponent<Item>();
            if (itemsInRange.Contains(item) == false)
            {
                itemsInRange.Add(item);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            Item item = other.gameObject.GetComponent<Item>();
            if (itemsInRange.Contains(item))
            {
                itemsInRange.Remove(item);
            }
        }
    }

    public void ForgetItem(Item item)
    {
        //Debug.Log("forgetting item");
        if (itemsInRange.Contains(item))
        {
            itemsInRange.Remove(item);
        }

        if(itemsInRange.Count == 0)
        {
            PlayerMovement.PLAYER_MOVEMENT.ClearCloseItem();
        }
    }

    public void SeeItem(Item item)
    {
        if(itemsInRange.Contains(item) == false)
        {
            itemsInRange.Add(item);
        }
    }
}
