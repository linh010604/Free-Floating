using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CraftingRecipe : MonoBehaviour
{
    [SerializeField] private List<InventoryManager.eItemType> priceKeys;
    [SerializeField] private List<int> priceValues;

    private Dictionary<InventoryManager.eItemType, int> itemsToUse = new Dictionary<InventoryManager.eItemType, int>();
    [SerializeField] private InventoryManager.eItemType product;
    [SerializeField] private CraftingBench craftingBench;
    [SerializeField] private float timeToCraft;

    [SerializeField] private bool dishRecipe;
    [SerializeField] private bool housingRecipe;
    [SerializeField] private bool thrusterRecipe;

    private void Awake()
    {
        int counter = 0;
        foreach(InventoryManager.eItemType key in priceKeys)
        {
            itemsToUse.Add(key, priceValues[counter]);
            counter = counter + 1;
        }
    }

    private bool CheckIfCanCraft()
    {
        foreach(KeyValuePair<InventoryManager.eItemType, int> pair in itemsToUse)
        {
            if(InventoryManager.INVENTORY_MANAGER.CheckEnoughItems(pair.Key, pair.Value))
            {
                //nothin' lol
            }
            else
            {
                Debug.Log("Not enough stuff");
                return false;
            }
        }

        return true;
    }

    public void MakeRecipe()
    {
        if (CheckIfCanCraft())
        {
            if (dishRecipe)
            {
                craftingBench.StartEndgameItem(false, true, false, timeToCraft);
                foreach (KeyValuePair<InventoryManager.eItemType, int> pair in itemsToUse)
                {
                    InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(pair.Key, pair.Value * -1);
                }
                return;
            }
            if (housingRecipe)
            {
                craftingBench.StartEndgameItem(false, false, true, timeToCraft);
                foreach (KeyValuePair<InventoryManager.eItemType, int> pair in itemsToUse)
                {
                    InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(pair.Key, pair.Value * -1);
                }
                return;
            }
            if (thrusterRecipe)
            {
                craftingBench.StartEndgameItem(true, false, false, timeToCraft);
                foreach (KeyValuePair<InventoryManager.eItemType, int> pair in itemsToUse)
                {
                    InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(pair.Key, pair.Value * -1);
                }
                return;
            }

            craftingBench.StartCrafting(product, timeToCraft);
            foreach(KeyValuePair<InventoryManager.eItemType, int> pair in itemsToUse)
            {
                InventoryManager.INVENTORY_MANAGER.ChangeItemTotal(pair.Key, pair.Value * -1);
            }
        }
        else
        {
            return;
        }
    }
}
