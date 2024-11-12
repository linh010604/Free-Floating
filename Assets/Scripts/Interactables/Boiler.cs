using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;

public class Boiler : Interactable
{
    //[SerializeField] private GameObject coalPrefab;

    public override void SimpleInteract()
    {
        base.SimpleInteract();
        PlayerMovement.PLAYER_MOVEMENT.heldItem.DestroyItem();
        AddFuel();
    }

    [Button]
    private void AddFuel()
    {

    }
}
