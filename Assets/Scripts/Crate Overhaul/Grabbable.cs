using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grabbable : MonoBehaviour
{
    public enum eGrabbableType
    {
        Crate,
        Asteroid
    }

    public eGrabbableType grabbableType;
    [HideInInspector] public Transform playerBalloon;
    [SerializeField] private Vector2 nonDestroyRangeMinMax;

    [SerializeField] private GrabbableIcon myIcon;
    public Rigidbody rb;

    [Header("Item Info - drop rates are for direct from grapple only!")]
    [HideInInspector] public Dictionary<InventoryManager.eItemType, int> drops = new Dictionary<InventoryManager.eItemType, int>();
    [SerializeField] private List<InventoryManager.eItemType> dropKeys = new List<InventoryManager.eItemType>();
    [SerializeField] private List<Vector2Int> dropValues = new List<Vector2Int>();

    private void Start()
    {
        myIcon.transform.parent = null;
        myIcon.transform.parent = AltitudeMonitor.ALTITUDE_MONITOR.gameObject.transform;

        int index = 0;
        foreach(InventoryManager.eItemType key in dropKeys)
        {
            int value = Random.Range(dropValues[index].x, dropValues[index].y + 1);
            drops.Add(key, value);
            index = index + 1;
        }
    }

    private void Update()
    {
        myIcon.SetPositionOnMonitor(GetRelativeHeight());
        float yDiff = this.transform.position.y - playerBalloon.transform.position.y;
        if(yDiff < nonDestroyRangeMinMax.x || yDiff > nonDestroyRangeMinMax.y)
        {
            DestroySelf();
        }
    }
    
    public void DestroySelf()
    {
        CrateManager.CRATE_MANAGER.grabbableCounter = CrateManager.CRATE_MANAGER.grabbableCounter - 1;
        Destroy(this.gameObject);
        Destroy(myIcon.gameObject);
        Debug.Log("destroyed crate by distance");
    }

    private float GetRelativeHeight()
    {
        return this.transform.position.y - playerBalloon.transform.position.y;
    }
}
