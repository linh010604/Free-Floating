using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// prob smarter to have dial be dependent on actual speed val.
/// </summary>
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


    void Start()
    {
        overheat = transform.parent.GetComponent<Overheat>();
        pinTrans = transform.GetChild(0).transform;
        centerTrans = transform.GetChild(1).transform;
    }

    [SerializeField]
    float meterIncreaseSpeed = 10f;

    [SerializeField]
    float meterFallSpeed = 20f;

    float newSpeedLerp = 0f;
    float newSpeedLerp2 = 0f;

    float remainingDistance2 = 5f; // start min climb


    // Exponential decay function
    float expDecay(float current, float target, float decay, float deltaTime)
    {
        return target + (current - target) * Mathf.Exp(-decay * deltaTime);
    }
    void Update()
    {

        // Consuming fuel, meter increase.
        float angleDifference1 = Mathf.Abs(Quaternion.Angle(pinTrans.rotation, nonPullRotation));
        if(!maxPressure && !overheat.IsPullingRope() && Fuel.ConsumingFuel() && !Fuel.FuelIsEmpty() && angleDifference1 > 0.09f)
        {
            pinTrans.RotateAround(centerTrans.position, Vector3.back, Time.deltaTime * meterIncreaseSpeed);
            //newSpeedLerp = expDecay(Climb.GetClimb(), Climb.GetMaxClimb(), (meterIncreaseSpeed / 30f), Time.deltaTime);
            //newSpeedLerp = Mathf.Lerp(Climb.GetClimb(), Climb.GetMaxClimb(), (meterIncreaseSpeed / 50f) * Time.deltaTime);
            newSpeedLerp = Mathf.MoveTowards(Climb.GetClimb(), Climb.GetMaxClimb(), (meterIncreaseSpeed / 10f) * Time.deltaTime);
            Climb.SetClimb(newSpeedLerp); 
            //SkyboxScroll.IncreaseScrolll(Mathf.Lerp(0, 0.01f, timeElapsed * 0.000016f ));
            zeroPressure = false;
        } 

        else if(!maxPressure && !overheat.IsPullingRope() && angleDifference1 <= 0.09f)
        {
            pinTrans.rotation = nonPullRotation;
            MaxPressureEvent();
        }


        
        // Pulling, meter drop.
        float angleDifference2 = Mathf.Abs(Quaternion.Angle(pinTrans.rotation, fullPullRotation));
        if(!zeroPressure && overheat.IsPullingRope() && angleDifference2 > 0.09f)
        {
            Debug.Log("PULLING");
            pinTrans.RotateAround(centerTrans.position, Vector3.forward, Time.deltaTime * meterFallSpeed);

            // only adjust speed if greater than min, active adjustment
            if(Climb.GetClimb() > Climb.GetMinClimb())
            {
                //newSpeedLerp2 = expDecay(Climb.GetClimb(), Climb.GetMinClimb(), (meterFallSpeed / 50f), Time.deltaTime);
                //newSpeedLerp2 = Mathf.Lerp(Climb.GetClimb(), Climb.GetMinClimb(), (meterFallSpeed / 50f) * Time.deltaTime);
                newSpeedLerp2 = Mathf.MoveTowards(Climb.GetClimb(), Climb.GetMinClimb(), (meterFallSpeed / 9f) * Time.deltaTime);

                Climb.SetClimb(newSpeedLerp2);
            }
            
            // if releasing pressure but at 0 climb speed, i.e. out of fuel or lever not pulled. invisible adjustment
            else if(Climb.GetClimb() <= 0)
            {
                //newSpeedLerp2 = expDecay(Fuel.GetOldSpeed(), Climb.GetMinClimb(), (meterFallSpeed / 50f), Time.deltaTime);
                newSpeedLerp2 = Mathf.MoveTowards(Climb.GetClimb(), Climb.GetMinClimb(), (meterFallSpeed / 9f) * Time.deltaTime);
                Fuel.SetOldSpeed(newSpeedLerp2);
            }
            //SkyboxScroll.DecreaseScroll(Mathft.Lerp(0, 0.01f, timeElpsed * 0.000016f ));
            CamShake.shakecamera();
            maxPressure = false;
        } 
        else if(overheat.IsPullingRope() && angleDifference2 <= 0.09f)
        {
            if(Fuel.ConsumingFuel())
            {
                Climb.SetClimb(Climb.GetMinClimb()); 
            }
            pinTrans.rotation = fullPullRotation;
            zeroPressure = true;
        }
        
    }

    /// <summary>
    /// What happens when max pressure is reached.
    /// </summary>
    void MaxPressureEvent()
    {
        maxPressure = true;
        CamShake.shakecamera();
    }
}
