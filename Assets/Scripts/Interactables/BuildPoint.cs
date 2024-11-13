using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildPoint : Interactable
{
    [SerializeField] private GameObject thingToBuild;
    [SerializeField] private Transform buildLocation;

    public override void SimpleInteract()
    {
        base.SimpleInteract();
        GameObject build = Instantiate<GameObject>(thingToBuild);
    }
}
