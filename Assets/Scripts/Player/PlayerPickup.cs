using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    private List<Item> itemsInRange = new List<Item>();
    private Item currentClosestItem = null;

    private void Update()
    {
        UpdateItemPrompt();
    }

    private void UpdateItemPrompt()
    {
        Item closestItem = GetClosestItem();
        //Debug.Log(PlayerMovement.PLAYER_MOVEMENT.heldItem);
        //Debug.Log(closestItem);
        if (closestItem != currentClosestItem)
        {
            if (closestItem == null)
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
