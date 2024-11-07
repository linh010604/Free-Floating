using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interacter : MonoBehaviour
{
    private List<Interactable> interactablesInRange = new List<Interactable>();
    private Interactable currentClosestInteractable = null;

    private void Update()
    {
        Interactable closestInteractable = GetClosestInteractable();
        if(closestInteractable != currentClosestInteractable)
        {
            if(closestInteractable == null)
            {
                PlayerMovement.PLAYER_MOVEMENT.ClearCloseInteractable();
            }
            else
            {
                PlayerMovement.PLAYER_MOVEMENT.SetCloseInteractable(closestInteractable);
            }

            currentClosestInteractable = closestInteractable;
        }
    }

    //gets the interactable closest to the player. If none are in range, returns null
    private Interactable GetClosestInteractable()
    {
        Interactable closestInteractable = null;
        foreach (Interactable interactable in interactablesInRange)
        {
            if (closestInteractable == null)
            {
                closestInteractable = interactable;
            }
            else
            {
                if (Vector3.Distance(transform.position, interactable.transform.position) < Vector3.Distance(transform.position, closestInteractable.transform.position))
                {
                    closestInteractable = interactable;
                }
            }
        }

        return closestInteractable;
    }

    //these two triggerenters add/remove interactables from the interactablesInRange list
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Interactable"))
        {
            Interactable interactable = other.gameObject.GetComponent<Interactable>();
            if(interactablesInRange.Contains(interactable) == false)
            {
                interactablesInRange.Add(interactable);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Interactable"))
        {
            Interactable interactable = other.gameObject.GetComponent<Interactable>();
            if (interactablesInRange.Contains(interactable))
            {
                interactablesInRange.Remove(interactable);
            }
        }
    }
}
