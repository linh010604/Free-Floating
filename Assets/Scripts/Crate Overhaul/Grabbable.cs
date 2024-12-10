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
    [SerializeField] private float destroyDistance;

    [SerializeField] private GrabbableIcon myIcon;

    private void Start()
    {
        myIcon.transform.parent = null;
        myIcon.transform.parent = AltitudeMonitor.ALTITUDE_MONITOR.gameObject.transform;
    }

    private void Update()
    {
        myIcon.SetPositionOnMonitor(GetRelativeHeight());
        if (Vector3.Distance(this.transform.position, playerBalloon.transform.position) >= destroyDistance)
        {
            DestroyThis();
        }
    }

    private void DestroyThis()
    {
        Destroy(this.gameObject);
        Destroy(myIcon.gameObject);
        Debug.Log("destroyed crate by distance");
    }

    private float GetRelativeHeight()
    {
        return this.transform.position.y - playerBalloon.transform.position.y;
    }
}
