using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
using UnityEngine.Events;

public class Furnace : Interactable
{
    //[SerializeField] private GameObject coalPrefab;

    public UnityEvent addFuel;

    public override void SimpleInteract()
    {
        base.SimpleInteract();
        PlayerMovement.PLAYER_MOVEMENT.heldItem.DestroyItem();
        AddFuel();
    }

    [Button]
    private void AddFuel()
    {
        addFuel.Invoke();
    }
}
