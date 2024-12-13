using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using NaughtyAttributes;
using Wwise;

public class BuildPoint : Interactable
{
    //[SerializeField] private GameObject thingToBuild;
    //[SerializeField] private Transform buildLocation;

    [SerializeField] private int woodCost;
    [SerializeField] private int coalCost;
    [SerializeField] private int scrapCost;
    [SerializeField] private int metalCost;

    [SerializeField] private AK.Wwise.Event buildSoundEvent;
    //[SerializeField] private BuildEffect myBuildEffect;

    public UnityEvent buildCompleted;

    public UnityEvent buildDeleted;

    //private BuildPointCounter buildCounterScript;
    //private BuildPoint bal;

    [Button]
    private void DebugBuild()
    {
        buildCompleted.Invoke();
    }


    private void Start()
    {
        //buildCounterScript = GameObject.Find("EventSystem").GetComponent<BuildPointCounter>();
    }

    public override void SimpleInteract()
    {
        base.SimpleInteract();
        
        if (CheckCost())
        {
            buildCompleted.Invoke();
            buildSoundEvent.Post(this.gameObject);
            PayCost();
            Debug.Log("Built at:" + gameObject.name);
            this.gameObject.SetActive(false);
            //buildCounterScript.AddCounter();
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
        if(scrapCost > InventoryManager.INVENTORY_MANAGER.scrapCount)
        {
            return false;
        }
        if(metalCost > InventoryManager.INVENTORY_MANAGER.metalCount)
        {
            return false;
        }
        return true;
    }

    private void PayCost()
    {
        InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(InventoryManager.eItemType.wood, -woodCost);
        InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(InventoryManager.eItemType.coal, -coalCost);
        InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(InventoryManager.eItemType.scrap, -scrapCost);
        InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(InventoryManager.eItemType.metal, -metalCost);
    }
}
