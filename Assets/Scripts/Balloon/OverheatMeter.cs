using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OverheatMeter : MonoBehaviour
{


    /// The pin's transform.
    Transform pinTrans;
    /// The center piece to rotate around
    Transform centerTrans;
    /// Overheat reference
    Overheat overheat;
    /// Speed at which pressure is released
    float pressReleaseSpeed;
    /// If at max pressure
    bool maxPressure = false;
    /// If at 0 pressure
    bool zeroPressure = false;
    /// The 0 position (no pressure)
    Quaternion nonPullRotation = Quaternion.Euler(0, 0, -90);
    /// The full position (full pressure)
    Quaternion fullPullRotation = Quaternion.Euler(0, 0, 90);

    /// How fast until rotation reaches max
    [Header("Time in seconds it takes for dial to reach max")]
    [SerializeField] float maxDuration = 20f;
    /// Calculation for how fast we complete the rotation
    float perSecond = 0f;
    /// Calculation for how fast we reach target speed
    float perSecond2 = 0f;
    /// Calculation switch once per scenario
    bool calculatePerSecond = true;

    void Start()
    {
        overheat = transform.parent.GetComponent<Overheat>();
        pinTrans = transform.GetChild(0).transform;
        centerTrans = transform.GetChild(1).transform;
    }

    // Update is called once per frames
    float timeElapsed = 0f;
    float timeElapsed2 = 0f;

    float newSpeedLerp = 0f;

    void Update()
    {
        
        float angleDifference1 = Mathf.Abs(Quaternion.Angle(pinTrans.rotation, nonPullRotation));
        if(!maxPressure && !overheat.IsPullingRope() && Fuel.ConsumingFuel() && !Fuel.FuelIsEmpty() && angleDifference1 > 5f)
        {
            if(calculatePerSecond)
            {
                perSecond = pinTrans.rotation.eulerAngles.z / maxDuration;
                perSecond2 = (10 - Climb.GetClimb()) / 60f;
                calculatePerSecond = false;
            }
            timeElapsed += Time.deltaTime;
            //pinTrans.RotateAround(centerTrans.position, Vector3.back, timeElapsed * 0.002f);
            pinTrans.RotateAround(centerTrans.position, Vector3.back, Time.deltaTime * perSecond);

            //newSpeedLerp = Mathf.Lerp(Climb.GetClimb(), 10, timeElapsed * 0.000022f);
            newSpeedLerp = Mathf.Lerp(Climb.GetClimb(), 10, Time.deltaTime * perSecond2);
            Climb.SetClimb(newSpeedLerp); 

            SkyboxScroll.IncreaseScrolll(Mathf.Lerp(0, 0.01f, timeElapsed * 0.000016f ));
            zeroPressure = false;
        } 

        else if(!maxPressure && !overheat.IsPullingRope() && angleDifference1 < 5f)
        {
            MaxPressureEvent();
        }


            

        float angleDifference2 = Mathf.Abs(Quaternion.Angle(pinTrans.rotation, fullPullRotation));
        if(!zeroPressure && overheat.IsPullingRope() && angleDifference2 > 5f && Climb.GetClimb() > 0)
        {
            if(!calculatePerSecond)
            {
                timeElapsed = 0f;
                calculatePerSecond = true;
            }
            timeElapsed += Time.deltaTime;
            pinTrans.RotateAround(centerTrans.position, Vector3.forward, timeElapsed * 0.006f);
            newSpeedLerp = Mathf.Lerp(Climb.GetClimb(), Climb.GetStartClimb(), timeElapsed * 0.00016f);
            Climb.SetClimb(newSpeedLerp); 

            SkyboxScroll.DecreaseScroll(Mathf.Lerp(0, 0.01f, timeElapsed * 0.000016f ));
            CamShake.shakecamera();
            maxPressure = false;
        } 
        else if(overheat.IsPullingRope() && angleDifference2 < 5f)
        {
            zeroPressure = true;
        }
        
    }

    /// <summary>
    /// What happens when max pressure is reached.
    /// </summary>
    void MaxPressureEvent()
    {
        maxPressure = true;
    }
}
