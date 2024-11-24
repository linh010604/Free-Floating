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

    // Update is called once per frames
    float timeElapsed = 0f;
    float timeElapsed2 = 0f;

    float newSpeedLerp = 0f;
    void Update()
    {
        timeElapsed += Time.deltaTime;
        float angleDifference1 = Mathf.Abs(Quaternion.Angle(pinTrans.rotation, nonPullRotation));
        if(!overheat.IsPullingRope() && Fuel.ConsumingFuel() && angleDifference1 > 5f)
        {
            pinTrans.RotateAround(centerTrans.position, Vector3.back, timeElapsed * 0.002f);
            Debug.Log(pinTrans.rotation);

            newSpeedLerp = Mathf.Lerp(Climb.GetClimb(), 10, timeElapsed * 0.000017f);
             Climb.SetClimb(newSpeedLerp); 
        } 

     

       

        float angleDifference2 = Mathf.Abs(Quaternion.Angle(pinTrans.rotation, fullPullRotation));
        if(overheat.IsPullingRope() && angleDifference2 > 5f)
        {
            pinTrans.RotateAround(centerTrans.position, Vector3.forward, timeElapsed * 0.02f);
        } 
        
    }
}
