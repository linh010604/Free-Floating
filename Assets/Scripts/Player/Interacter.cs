using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Interacter : MonoBehaviour
{
    private List<Interactable> interactablesInRange = new List<Interactable>();
    private Interactable currentClosestInteractable = null;
    [SerializeField] private float interactRange;
    [SerializeField] private LayerMask interactLayers;
    [SerializeField] private TextMeshProUGUI interactPromptText;
    private Interactable lastInteractable;

    private void Update()
    {
        /*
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
        */
        EasyUpdateInteractable();
    }

    private void EasyUpdateInteractable()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactRange, interactLayers);
        //Debug.Log(hitColliders);
        //Gizmos.DrawWireSphere(transform.position, interactRange);

        List<Interactable> easyInteractablesInRange = new List<Interactable>();
        foreach (Collider collider in hitColliders)
        {
            if (collider.gameObject.CompareTag("Interactable"))
            {
                Interactable interactable = collider.gameObject.GetComponent<Interactable>();
                if(interactable == null)
                {
                    Debug.LogWarning("this thingy doesn't have an interactable script, but is getting picked up by the Interacter script! " + collider.gameObject);
                }
                easyInteractablesInRange.Add(interactable);
            }
        }

        Interactable closestInteractable = EasyGetClosestItem(easyInteractablesInRange);
        PlayerMovement.PLAYER_MOVEMENT.closeInteractable = closestInteractable;

        if(closestInteractable != null)
        {
            if (closestInteractable.CanInteractCheck())
            {
                interactPromptText.text = closestInteractable.interactionPrompt;
                closestInteractable.playerInFront = true;
            }
            else
            {
                interactPromptText.text = " ";
                closestInteractable.playerInFront = false;
            }
            lastInteractable = closestInteractable;
        }
        else
        {
            interactPromptText.text = " ";
            if (lastInteractable != null) lastInteractable.playerInFront = false;
        }
    }

    private Interactable EasyGetClosestItem(List<Interactable> easyInteractablesInRange)
    {
        Interactable closestInteractable = null;
        foreach (Interactable interactable in easyInteractablesInRange)
        {
            if (interactable != PlayerMovement.PLAYER_MOVEMENT.heldItem)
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
        }

        return closestInteractable;
    }

    /*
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

    public void SeeInteractable(Interactable interactable)
    {
        if (interactablesInRange.Contains(interactable) == false)
        {
            interactablesInRange.Add(interactable);
        }
    }
    */

    public void StopDetection()
    {
        enabled = false;
    }
}
