using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OverheatMeter : MonoBehaviour
{
    // FOR DAMAGE AT MAX PRESSURE
    public BalloonHealth balloonHealth;
    [Header("Speed at which meter increases")]    
    [SerializeField] float meterIncreaseSpeed = 10f;

    /// The pin's transform.
    Transform pinTrans;
    /// The center piece to rotate around
    Transform centerTrans;
    /// Overheat reference
    Overheat overheat;
    /// If at max pressure
    bool maxPressure = false; // POINTLESS ATM, ALWAYS FALSE
    /// If at 0 pressure
    bool zeroPressure = false;
    /// The 0 position (no pressure)
    Quaternion nonPullRotation = Quaternion.Euler(0, 0, -90);
    /// The full position (full pressure)
    Quaternion fullPullRotation = Quaternion.Euler(0, 0, 90);

    // angle difference between left and right max positions
    float totalAngleDif1 = 0;
    float totalAngleDif2 = 0;

    const float AngleStopDist = 1f;

    void Start()
    {
        overheat = transform.parent.GetComponent<Overheat>();
        pinTrans = transform.GetChild(0).transform;
        centerTrans = transform.GetChild(1).transform;

        totalAngleDif1 = Mathf.Abs(Quaternion.Angle(pinTrans.localRotation, nonPullRotation));
        totalAngleDif2 = Mathf.Abs(Quaternion.Angle(pinTrans.localRotation, nonPullRotation));
    }


    // Speed change increase calculated by the meters progress to max.
    float newSpeedChange = 0f;
    // Speed change decrease calculated by the meters progress to min.
    float newSpeedChange2 = 0f;


    // Exponential decay function
    // float expDecay(float current, float target, float decay, float deltaTime)
    // {
    //     return target + (current - target) * Mathf.Exp(-decay * deltaTime);
    // }
    void Update()
    {
        
        // Consuming fuel, meter increase.
        float angleDifference1 = Mathf.Abs(Quaternion.Angle(pinTrans.localRotation, nonPullRotation));
        if(MeterIncreaseConditions() && angleDifference1 > AngleStopDist)
        {
            pinTrans.RotateAround(centerTrans.position, Vector3.back, Time.deltaTime * meterIncreaseSpeed);
            float angleProgress = Mathf.Clamp01((totalAngleDif1 - angleDifference1) / totalAngleDif1); 
            // Stop progressing once we reach halfway mark on meter
            if(angleProgress <= 0.5f)
            {
            newSpeedChange = Climb.GetMinClimb() + (Climb.GetMaxClimb() - Climb.GetMinClimb()) * (angleProgress); 
            Climb.SetClimb(newSpeedChange); 
            //SkyboxScroll.SetScroll(newSpeedChange);
            }
            zeroPressure = false;
        } 

        else if(!maxPressure && !overheat.IsPullingRope() && angleDifference1 <= AngleStopDist)
        {
            pinTrans.RotateAround(centerTrans.position, Vector3.forward, 180);
            MaxPressureEvent();
        }


        
        // Pulling, meter drop.
        float angleDifference2 = Mathf.Abs(Quaternion.Angle(pinTrans.localRotation, fullPullRotation));
        if(!zeroPressure && overheat.IsPullingRope() && angleDifference2 > AngleStopDist)
        {
            float meterFallSpeed = overheat.GetPressReleaseSpeed();
            //Debug.Log(meterFallSpeed);
            float angleProgress2 = Mathf.Clamp01((totalAngleDif2 - angleDifference2) / totalAngleDif2); 
            
            pinTrans.RotateAround(centerTrans.position, Vector3.forward, Time.deltaTime * meterFallSpeed);

            // only adjust speed if greater than min, active adjustment
            if(Climb.GetClimb() > Climb.GetMinClimb())
            {
                newSpeedChange2 = Climb.GetMaxClimb() - ((Climb.GetMaxClimb() - Climb.GetMinClimb()) * (angleProgress2));
                Climb.SetClimb(newSpeedChange2);
            }
            
            // if releasing pressure but at 0 climb speed, i.e. out of fuel or lever not pulled. invisible adjustment
            else if(Climb.GetClimb() <= 0)
            {
                newSpeedChange2 = Climb.GetMaxClimb() - ((Climb.GetMaxClimb() - Climb.GetMinClimb()) * (angleProgress2));
                Fuel.SetOldSpeed(newSpeedChange2);
            }
            //SkyboxScroll.SetScroll(newSpeedChange2);
            //CamShake.shakecamera();
            //maxPressure = false;
        } 
        else if(overheat.IsPullingRope() && angleDifference2 <= AngleStopDist)
        {
            if(Fuel.ConsumingFuel()) // if still consuming fuel, set to min climb
            {
                Climb.SetClimb(Climb.GetMinClimb()); 
            }
            pinTrans.localRotation = fullPullRotation;
            zeroPressure = true;
        }
        
    }

    /// <summary>
    /// What happens when max pressure is reached.
    /// </summary>
    void MaxPressureEvent()
    {
        Fuel.GET_POWER_TEMP().LeverSlam(); // same thing as when run out of fuel, reset lever
        balloonHealth.MaxPressureDamageToMain();
        
        maxPressure = false;
        CamShake.shakecamera();
    }

    /// <summary>
    /// Conditions to be met for meter to increase.
    /// </summary>
    /// <returns>
    /// True if conditions are met, false otherwise.
    /// </returns>
    bool MeterIncreaseConditions()
    {
        return !maxPressure && !overheat.IsPullingRope() && Fuel.ConsumingFuel();
    }
}
