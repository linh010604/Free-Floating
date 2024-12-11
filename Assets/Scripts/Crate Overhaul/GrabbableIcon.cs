using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabbableIcon : MonoBehaviour
{
    public void SetPositionOnMonitor(float relativeHeight)
    {
        transform.position = AltitudeMonitor.ALTITUDE_MONITOR.GetPositionOnMeter(relativeHeight);
    }
}
