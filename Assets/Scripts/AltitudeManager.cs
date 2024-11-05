using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AltitudeManager : MonoBehaviour
{
    public static AltitudeManager ALTITUDE_MANAGER;

    public float altitude;

    private void Awake()
    {
        if(ALTITUDE_MANAGER == null)
        {
            ALTITUDE_MANAGER = this;
        }
    }

    public void SetAltitude(float numberToSet)
    {
        altitude = numberToSet;
    }
}
