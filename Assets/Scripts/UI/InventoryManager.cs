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
        scrap,
        coal,
        item1,
        item2
    }

    [Header("Text Panels")]
    [SerializeField] private TextMeshProUGUI woodTextPanel;
    [SerializeField] private TextMeshProUGUI scrapTextPanel;
    [SerializeField] private TextMeshProUGUI coalTextPanel;

    [Header("Prefixes")]
    [SerializeField] private string woodTextPrefix;
    [SerializeField] private string scrapTextPrefix;
    [SerializeField] private string coalTextPrefix;

    [Header("Prefabs")]
    public GameObject woodItemPrefab;
    public GameObject scrapItemPrefab;
    public GameObject coalItemPrefab;

    //item totals
    [HideInInspector] public int woodCount;
    [HideInInspector] public int scrapCount;
    [HideInInspector] public int coalCount;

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
        scrapTextPanel.text = scrapTextPrefix + " " + scrapCount;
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
            case eItemType.scrap:
                scrapCount = scrapCount + numberToChange;
                scrapTextPanel.text = new string(scrapTextPrefix + " " + scrapCount);
                break;
            case eItemType.coal:
                coalCount = coalCount + numberToChange;
                coalTextPanel.text = new string(coalTextPrefix + " " + coalCount);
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
            case eItemType.scrap:
                if(numberToCheck >= scrapCount)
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

    public Item CreateItem(eItemType itemType, Vector3 position)
    {
        GameObject item = null;
        switch (itemType)
        {
            case eItemType.wood:
                item = Instantiate<GameObject>(woodItemPrefab);
                break;
            case eItemType.scrap:
                item = Instantiate<GameObject>(scrapItemPrefab);
                break;
            case eItemType.coal:
                item = Instantiate<GameObject>(coalItemPrefab);
                break;
        }

        if(item != null)
        {
            item.transform.position = position;
            Item itemScript = item.GetComponent<Item>();
            return itemScript;
        }
        else
        {
            Debug.LogWarning("Trying to create an item with a type that hasn't been set up yet in the CreateItem function. Go set it up/tell Ethan to do it");
            return null;
        }
    }
}
