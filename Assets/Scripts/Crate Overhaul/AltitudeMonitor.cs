using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AltitudeMonitor : MonoBehaviour
{
    public static AltitudeMonitor ALTITUDE_MONITOR;

    [SerializeField] private Transform meterTop;
    [SerializeField] private Transform meterBottom;
    [SerializeField] private Transform meterCenter;
    [SerializeField] private float meterRange;

    [SerializeField] float iconZOffset;
    [SerializeField] private Transform loseBar;

    private float meterHeight;

    private void Awake()
    {
        if(ALTITUDE_MONITOR == null)
        {
            ALTITUDE_MONITOR = this;
        }
        else
        {
            Debug.LogWarning("There's already an altitude monitor in the scene. Ignoring this one!");
        }

        meterHeight = meterTop.position.y - meterBottom.position.y;
        meterCenter.transform.position = Vector3.Lerp(meterTop.position, meterBottom.position, 0.5f);
    }

    private void Update()
    {
        //Debug.Log(CrateManager.CRATE_MANAGER.balloonCenterTransform.position.z);
        loseBar.transform.position = GetPositionOnMeter(CrateManager.CRATE_MANAGER.balloonCenterTransform.position.z * -1);
    }

    public Vector3 GetPositionOnMeter(float relativeHeight)
    {
        float lerpVal = relativeHeight / meterRange;
        Vector3 lerpPos;
        //Debug.Log(lerpVal);
        if(relativeHeight >= 0)
        {
            lerpPos = Vector3.Lerp(meterCenter.transform.position, meterTop.transform.position, Mathf.Abs(lerpVal));
        }
        else
        {
            lerpPos = Vector3.Lerp(meterCenter.transform.position, meterBottom.transform.position, Mathf.Abs(lerpVal));
        }

        float meterYOffset = lerpPos.y - meterCenter.position.y;

        Vector3 pos = new Vector3(meterCenter.position.x, meterCenter.position.y, meterCenter.position.z + iconZOffset);
        Vector3 pos2 = pos + (meterCenter.up * meterYOffset);
        //Debug.Log(pos.y);
        return pos2;
    }

    public bool IsOnMeter(Transform thingToCheck)
    {
        if(Vector3.Distance(meterCenter.position, thingToCheck.position) > Vector3.Distance(meterCenter.position, meterTop.position))
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
