using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using NaughtyAttributes;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager INVENTORY_MANAGER;

    public enum eItemType
    {
        wood,
        scrap,
        coal,
        metal,
        asteroid
    }

    [Header("Text Panels")]
    [SerializeField] private TextMeshProUGUI woodTextPanel;
    [SerializeField] private TextMeshProUGUI scrapTextPanel;
    [SerializeField] private TextMeshProUGUI coalTextPanel;
    [SerializeField] private TextMeshProUGUI metalTextPanel;

    [Header("Prefixes")]
    [SerializeField] private string woodTextPrefix;
    [SerializeField] private string scrapTextPrefix;
    [SerializeField] private string coalTextPrefix;
    [SerializeField] private string metalTextPrefix;

    [Header("Prefabs")]
    public GameObject woodItemPrefab;
    public GameObject scrapItemPrefab;
    public GameObject coalItemPrefab;
    public GameObject metalItemPrefab;
    public GameObject asteroidItemPrefab;

    //item totals
    [HideInInspector] public int woodCount;
    [HideInInspector] public int scrapCount;
    [HideInInspector] public int coalCount;
    [HideInInspector] public int metalCount;

    [SerializeField] private int startingCoal;

    [Header("Testing")]
    [SerializeField] private Transform testSpawnPosition;
    [Button]
    private void TestSpawnAsteroid()
    {
        INVENTORY_MANAGER.CreateItem(eItemType.asteroid, testSpawnPosition.position);
    }

    [Button]
    public void MAKE_ME_RICH()
    {
        woodCount = 100;
        scrapCount = 100;
        coalCount = 100;
        metalCount = 100;
    }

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
        coalCount = startingCoal;
        woodTextPanel.text = woodTextPrefix + " " + woodCount;
        scrapTextPanel.text = scrapTextPrefix + " " + scrapCount;
        coalTextPanel.text = coalTextPrefix + " " + coalCount;
        metalTextPanel.text = metalTextPrefix + " " + metalCount;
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
            case eItemType.metal:
                metalCount = metalCount + numberToChange;
                metalTextPanel.text = new string(metalTextPrefix + " " + metalCount);
                break;
        }
    }

    public bool CheckEnoughItems(eItemType itemType, int numberToCheck)
    {
        switch (itemType)
        {
            case eItemType.wood:
                if(numberToCheck <= woodCount)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            case eItemType.scrap:
                if(numberToCheck <= scrapCount)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            case eItemType.coal:
                if(numberToCheck <= coalCount)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            case eItemType.metal:
                if(numberToCheck <= metalCount)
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
            case eItemType.metal:
                item = Instantiate<GameObject>(metalItemPrefab);
                break;
            case eItemType.asteroid:
                item = Instantiate<GameObject>(asteroidItemPrefab);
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
