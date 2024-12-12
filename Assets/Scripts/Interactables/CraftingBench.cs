using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CraftingBench : Interactable
{
    [SerializeField] private GameObject recipePanel;
    [SerializeField] private Transform itemDropPoint;

    private IEnumerator craftingRoutine = null;

    protected override void Awake()
    {
        base.Awake();
        recipePanel.SetActive(false);
    }

    public override bool CanInteractCheck()
    {
        if(craftingRoutine != null)
        {
            return false;
        }

        return base.CanInteractCheck();
    }

    public override void PlayerStartInteraction()
    {
        base.PlayerStartInteraction();
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        recipePanel.SetActive(true);
    }

    public override void PlayerEndInteraction()
    {
        base.PlayerEndInteraction();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        recipePanel.SetActive(false);
    }

    public void StartCrafting(InventoryManager.eItemType product, float timeToCraft)
    {
        if(craftingRoutine == null)
        {
            craftingRoutine = CraftingRoutine(product, timeToCraft);
            StartCoroutine(craftingRoutine);
        }
        else
        {
            Debug.LogWarning("Tried to start crafting while a recipe is already being made!");
        }
    }

    public void StartEndgameItem(bool thruster, bool dish, bool housing, float timeToCraft)
    {
        if(craftingRoutine == null)
        {
            Debug.Log("Started endgame item");
            craftingRoutine = MakeEndgameItemRoutine(thruster, dish, housing, timeToCraft);
            StartCoroutine(craftingRoutine);
        }
    }

    private IEnumerator CraftingRoutine(InventoryManager.eItemType product, float timeToCraft)
    {
        PlayerMovement.PLAYER_MOVEMENT.ForceStopInteract();
        float timer = 0;
        bool crafting = true;
        while (crafting)
        {
            yield return null;
            timer = timer + Time.deltaTime;
            if(timer >= timeToCraft)
            {
                crafting = false;
            }
        }
        EndCrafting(product);
        craftingRoutine = null;
    }

    private void EndCrafting(InventoryManager.eItemType product)
    {
        InventoryManager.INVENTORY_MANAGER.CreateItem(product, itemDropPoint.position);
    }

    private void EndCraftingNoProduct()
    {

    }

    private IEnumerator MakeEndgameItemRoutine(bool thruster, bool dish, bool housing, float timeToCraft)
    {
        PlayerMovement.PLAYER_MOVEMENT.ForceStopInteract();
        float timer = 0;
        bool crafting = true;
        while (crafting)
        {
            yield return null;
            timer = timer + Time.deltaTime;
            if(timer >= timeToCraft)
            {
                crafting = false;
            }
        }

        if (thruster)
        {
            Debug.Log("built thruster");
            WinManager.WIN_MANAGER.BuildThruster();
        }
        if (dish)
        {
            Debug.Log("built dish");
            WinManager.WIN_MANAGER.BuildDish();
        }
        if (housing)
        {
            Debug.Log("built housing");
            WinManager.WIN_MANAGER.BuildHousing();
        }
        EndCraftingNoProduct();
        craftingRoutine = null;
    }
}
