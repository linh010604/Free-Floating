using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

/// <summary>
/// Notes to self:
/// Cleanup script. Specifically resetting attributes.
/// 
/// 
/// </summary>
public class Fuel : MonoBehaviour
{
    static private Fuel S;

    /// Current fuel of balloon
    [Header("Current fuel of balloon")]
    [SerializeField] float currentFuel;

    /// Max fuel of balloon
    [Header("Max fuel of balloon")]
    [SerializeField] float maxFuel = 100;

    /// Fuel meter slider
    Slider fuelMeter;
    /// Speed of fuel drain
    [Header("Drain speed with lever")]
    [SerializeField] float drainSpeed = 0.000002f;

    /// Speed of refuel
    [Header("Refuel Speed")]
    [SerializeField] float refuelSpeed = 1f;


    /// <summary>
    /// Dynamically adjusted drain/refuel speed.
    /// </summary>
    private float currFuelSpeed;

    /// Used for lerps.
    float timeElapsed = 0f;

    /// If a fall/decrease was initiated.
    bool speedChange = false;

    /// <summary>
    /// New speed applied to balloon.
    /// Gradually is applied as fuel is consumed.
    /// </summary>
    float newSpeed;

    /// <summary>
    /// Current fuel will gradually approach these floats
    /// that's calculated whenever fuel is increased/decreased.
    /// </summary>
    float fuelConsumeGoal = 0;
    float fuelIncreaseGoal = 0;

    /// If fuel increase activated.
    bool consumeFuel = false;
    /// If increase fuel consumption activated, NEEDS TO BE SET TO FALSE SOMEWHERE! in update once meter complete? Watch out for these.
    bool increaseFuel = false;


    void Awake()
    {
        S = this;
        fuelMeter = GetComponentInChildren<Slider>();
        fuelMeter.maxValue = maxFuel;
        fuelMeter.value = currentFuel;
        fuelConsumeGoal = currentFuel;
    }

    /// new speed for climbdd
    float newSpeedLerp = 0f;
    /// how fast new speed is reached
    float newSpeedspeed = 1f;

    float timeElapsed2 = 0f;
    void Update()
    {
        CheckEmpty();
        
        timeElapsed += Time.deltaTime;
        timeElapsed2 += Time.deltaTime;

        // Update our current fuel and meter in ship gradually at same time.
        if(consumeFuel)
        {
            currentFuel = Mathf.Lerp(currentFuel, fuelConsumeGoal, timeElapsed * drainSpeed);
            fuelMeter.value = Mathf.Lerp(fuelMeter.value, fuelConsumeGoal, timeElapsed * drainSpeed);
        } 
        else if(increaseFuel)
        {
            currentFuel = Mathf.Lerp(currentFuel, fuelIncreaseGoal, timeElapsed * refuelSpeed);
            fuelMeter.value = Mathf.Lerp(fuelMeter.value, fuelIncreaseGoal, timeElapsed * refuelSpeed);
        }


        // If a speed change is detected, i.e:
        // Fall: Lever fully reset, out of fuel
        // Climb: Lever resetting with availible fuel
        if(speedChange)
        {
            CamShake.shakecamera();
            //so overheat meter can add speed without it being reset here. hardcoded


            if(newSpeed > oldSpeed)
            {
                Climb.SetClimb(newSpeed);
            }


            if(newSpeed < oldSpeed)
            {
                Climb.SetClimb(oldSpeed);
            }

            if(newSpeed == -5)
            {
                Climb.SetClimb(newSpeed);
            } 
            speedChange = false;
            // if(!Mathf.Approximately(newSpeedLerp, newSpeed))
            // {
            //     newSpeedLerp = Mathf.Lerp(Climb.GetClimb(), newSpeed, timeElapsed2 * newSpeedspeed);
            //     Climb.SetClimb(newSpeedLerp); 

            // } else
            // {
            //     speedChange = false;
            // }
        }



        // may need float approx == to nearest decimal place so not stuck at 0.999...
        // After fuel is done being added/reduced, disable this mono.
        if(fuelMeter.value == fuelConsumeGoal || fuelMeter.value == fuelIncreaseGoal)
        {
            if(consumeFuel)
            {
                fuelConsumeGoal = 0;
                consumeFuel = false;
                //enabled = false;
            }

            if(increaseFuel)
            {
                fuelIncreaseGoal = 0; // reset goal
                increaseFuel = false;
                consumeFuel = true;
                //enabled = false;
            }
        }




    }

    /// <summary>
    /// Use/deduct from the availible amount of fuel. 
    /// May not be supported with new lever integration.
    /// </summary>
    /// <param name="fuel">
    /// Amount of fuel to use/deduct.
    /// </param>
    static public void UseFuel(float fuel)
    {
        S.consumeFuel = true;
        S.increaseFuel = false;

        if(S.currentFuel - fuel >= 1)
        {
            S.fuelConsumeGoal -= fuel;
            S.timeElapsed = 0;
            S.enabled = true;
        }
         else
        {
            // Ran out of fuel!
            S.fuelConsumeGoal = 0;
            S.timeElapsed = 0;
            S.speedChange = true;
            S.newSpeed = -5;
            SkyboxScroll.ReverseScroll();
            S.enabled = true;
        }
    }

    /// <summary>
    /// Add fuel to the availible amount of fuel.
    /// </summary>
    /// <param name="fuel">
    /// Amount of fuel to add.
    /// </param>
    static public void Refuel(float fuel)
    {
        if(S.currentFuel < 1)
        {
            S.InitiateClimb();
        }

        if((S.currentFuel + fuel) <= S.maxFuel)
        {
            S.increaseFuel = true;
            S.consumeFuel = false;
            S.currFuelSpeed = S.refuelSpeed;
            S.fuelIncreaseGoal = S.currentFuel + fuel;
            S.timeElapsed = 0;

        }
        else // adding fuel over max. needs testing!!!!!!!!!!!!!!
        {
            S.increaseFuel = true;
            S.consumeFuel = false;
            S.currFuelSpeed = S.refuelSpeed;
            S.fuelIncreaseGoal = S.maxFuel;
            S.timeElapsed = 0;
            
        }
        // } else if(S.currentFuel + fuel <= S.maxFuel)
        // {
        //     // Increasing from 0
        //     S.fuelGoal += fuel;
        //     S.timeElapsed = 0;
        //     Climb.IncreaseClimb(25f);
        //     SkyboxScroll.NormalScroll();
        //     S.enabled = true;
        // }
    }

    /// <summary>
    /// Primary means of draining fuel.
    /// Used by lever to use fuel without a specified value.
    /// Called once for every lever release.
    /// </summary>
    /// <param name="fuel"></param>dd
    static public void FuelDrainOverTime()
    {
        S.currFuelSpeed = S.drainSpeed;
        S.fuelConsumeGoal = 0;
        S.timeElapsed = 0;
        S.consumeFuel = true;

        if(S.currentFuel > 1f)
        {
            S.InitiateClimb();
        }
    }

    /// <summary>
    /// Used by lever to stop the draining of fuel.
    /// </summary>
    static public void StopFuelDrain()
    {
        S.fuelMeter.value = S.currentFuel;
        S.consumeFuel = false;
        S.InitiateFall();
    }


    // so empty functionality only triggered once, needs refactor of seperate isEmptyFunction
    bool emptyInit = true;
    bool CheckEmpty()
    {
        if(currentFuel < 1f && !S.increaseFuel && emptyInit)
        {
            fuelConsumeGoal = 0;
            currentFuel = 0;
            timeElapsed = 0;
            emptyInit = false;
            InitiateFall();
            
            return true;
        }
        
        else if(currentFuel > 1f)
        {
            emptyInit = true;
            return false;
        }
        return false; // this should never be hit. REFACTOR
       
    }

    // float to catch the speed before fall
    float oldSpeed;
    void InitiateFall()
    {
        oldSpeed = Climb.GetClimb();
        timeElapsed = 0;
        speedChange = true;
        timeElapsed2 = 0f;
        
        newSpeed = -5;
        SkyboxScroll.ReverseScroll();
    }

    //testing
    void InitiateClimb()
    {
        newSpeed = 5;
        speedChange = true;
        timeElapsed2 = 0f;
        //Climb.IncreaseClimb(25f);
        SkyboxScroll.NormalScroll();
    }

    static public float GetCurrentFuel()
    {
        return S.currentFuel;
    }

    static public bool ConsumingFuel()
    {
        return S.consumeFuel;
    }

    static public bool FuelIsEmpty()
    {
        if(S.currentFuel < 1f)
        {
            return true;
        }
        return false;
    }


    
}
