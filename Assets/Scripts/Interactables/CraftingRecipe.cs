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

    [SerializeField] private bool antennaRecipe;
    [SerializeField] private bool radioControllerRecipe;
    [SerializeField] private bool shieldingRecipe;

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

            }
            else
            {
                return false;
            }
        }

        return true;
    }

    public void MakeRecipe()
    {
        if (CheckIfCanCraft())
        {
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
