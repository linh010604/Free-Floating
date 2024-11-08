using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager INVENTORY_MANAGER;

    public enum eItemType
    {
        wood,
        coal
    }
    [Header("Text Panels")]
    [SerializeField] private TextMeshProUGUI woodTextPanel;
    [SerializeField] private TextMeshProUGUI coalTextPanel;

    [Header("Prefixes")]
    [SerializeField] private string woodTextPrefix;
    [SerializeField] private string coalTextPrefix;

    //item totals
    private int woodCount;
    private int coalCount;

    private void Awake()
    {
        if(INVENTORY_MANAGER == null)
        {
            INVENTORY_MANAGER = this;
        }
        else
        {
            Debug.LogWarning("There are two InventoryManagers in the scene. Ignoring the one on " + this.gameObject);
        }
        woodTextPanel.text = woodTextPrefix + " " + woodCount;
        coalTextPanel.text = coalTextPrefix + " " + coalCount;
    }

    public void ChangeItemTotal(eItemType itemType, int numberToChange)
    {
        switch (itemType)
        {
            case eItemType.wood:
                woodCount = woodCount + numberToChange;
                woodTextPanel.text = new string(woodTextPrefix + " " + woodCount);
                break;
            case eItemType.coal:
                coalCount = coalCount + numberToChange;
                coalTextPanel.text = new string(woodTextPrefix + " " + woodCount);
                break;
        }
    }

    public bool CheckEnoughItems(eItemType itemType, int numberToCheck)
    {
        switch (itemType)
        {
            case eItemType.wood:
                if(numberToCheck >= woodCount)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            case eItemType.coal:
                if(numberToCheck >= coalCount)
                {
                    return true;
                }
                else
                {
                    return false;
                }
        }

        Debug.LogWarning("Trying to check a type of item that isn't established in the CheckEnoughItems function");
        return false;
    }
}
