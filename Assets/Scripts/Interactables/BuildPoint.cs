using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BuildPoint : Interactable
{
    //[SerializeField] private GameObject thingToBuild;
    //[SerializeField] private Transform buildLocation;

    [SerializeField] private int woodCost;
    [SerializeField] private int coalCost;

    public UnityEvent buildCompleted;
    private BuildPointCounter buildCounterScript;


    private void Start()
    {
        Debug.Log("wowie");
        buildCounterScript = GameObject.Find("EventSystem").GetComponent<BuildPointCounter>();
    }

    public override void SimpleInteract()
    {
        base.SimpleInteract();

        if (CheckCost())
        {
            buildCompleted.Invoke();
            PayCost();
            this.gameObject.SetActive(false);
            buildCounterScript.AddCounter();
        }
        else
        {
            return;
        }
    }

    private bool CheckCost()
    {
        if(woodCost > InventoryManager.INVENTORY_MANAGER.woodCount)
        {
            return false;
        }

        if(coalCost > InventoryManager.INVENTORY_MANAGER.coalCount)
        {
            return false;
        }

        return true;
    }

    private void PayCost()
    {
        InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(InventoryManager.eItemType.wood, woodCost);
        InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(InventoryManager.eItemType.coal, coalCost);
    }
}
