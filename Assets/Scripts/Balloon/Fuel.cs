using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

/// <summary>
/// Notes to self:
/// UseFuel needs its own drain speed seperate from lever speed.
/// 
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
    float drainSpeed = 0.00002f;

    /// Speed of refuel
    [Header("Refuel Speed")]
    float refuelSpeed = 1f;


    /// <summary>
    /// Dynamically adjusted drain/refuel speed.
    /// </summary>
    private float currFuelSpeed;

    /// Used for lerps.
    float timeElapsed = 0f;

    /// If a decrease to 0 was initiated.
    bool decreaseInitiate = false;
    /// If a increase from 0 was initiated
    bool increaseInitiate = false;

    /// <summary>
    /// New speed applied to balloon.
    /// Gradually is applied as fuel is consumed.
    /// </summary>
    float newSpeed;

    /// <summary>
    /// Current fuel will gradually approach this float
    /// that's calculated whenever fuel is increased/decreased.
    /// </summary>
    float fuelGoal;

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
        fuelGoal = currentFuel;
        enabled = false;
    }

    /// new speed for climbdd
    float decreaseSpeed = 0f;
    /// how fast new speed is reached
    float newSpeedspeed = 0.05f;
    void Update()
    {
        CheckEmpty();
        
        timeElapsed += Time.deltaTime;

        // Update our current fuel and meter in ship gradually at same time.
        if(consumeFuel || increaseFuel)
        {
        currentFuel = Mathf.Lerp(currentFuel, fuelGoal, timeElapsed * drainSpeed);
        fuelMeter.value = Mathf.Lerp(fuelMeter.value, fuelGoal, timeElapsed * currFuelSpeed);
        }

        if(decreaseInitiate)
        {
            // With decrease climb, must lerp from 0 to the deduction amount,
            // not the total speed we looking for. CHANGED TO SET NVM
            decreaseSpeed = Mathf.Lerp(Climb.GetClimb(), newSpeed, timeElapsed * newSpeedspeed);
            Climb.SetClimb(decreaseSpeed); 
        }


        //Climb.IncreaseClimb(Mathf.Lerp(Climb.GetClimb(), 50, timeElapsed * sliderSpeed));


        // may need float approx == to nearest decimal place so not stuck at 0.999...
        // After fuel is done being added/reduced, disable this mono.
        if(currentFuel == fuelGoal && fuelMeter.value == fuelGoal)
        {
            enabled = false;
            consumeFuel = false;
            increaseFuel = false;
        }

        // For when 0 fuel is hit, disable once we reach the new fall speed.
        // if(decreaseInitiate && decreaseSpeed == newSpeed)
        // {
        //     decreaseInitiate = false;
        //     enabled = false;
        // }


    }

    /// <summary>
    /// Use/deduct from the availible amount of fuel.
    /// </summary>
    /// <param name="fuel">
    /// Amount of fuel to use/deduct.
    /// </param>
    static public void UseFuel(float fuel)
    {
        S.consumeFuel = true;

        if(S.currentFuel - fuel >= 1)
        {
            S.fuelGoal -= fuel;
            S.timeElapsed = 0;
            S.enabled = true;
        } else
        {
            // Ran out of fuel!
            S.fuelGoal = 0;
            S.timeElapsed = 0;
            S.decreaseInitiate = true;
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
    static public void Refuel(int fuel)
    {
        S.increaseFuel = true;
        S.currFuelSpeed = S.refuelSpeed;

        if(((S.currentFuel + fuel) <= S.maxFuel) && S.currentFuel >= 1)
        {
            S.fuelGoal += fuel;
            S.timeElapsed = 0;
            S.enabled = true;
        } else if(S.currentFuel + fuel <= S.maxFuel)
        {
            // Increasing from 0
            S.fuelGoal += fuel;
            S.timeElapsed = 0;
            Climb.IncreaseClimb(25f);
            SkyboxScroll.NormalScroll();
            S.enabled = true;
        }
    }

    /// <summary>
    /// Used by lever to use fuel without a specified value.
    /// Called once for every lever release.
    /// </summary>
    /// <param name="fuel"></param>
    static public void FuelDrainOverTime()
    {
        S.currFuelSpeed = S.drainSpeed;
        S.fuelGoal = 0;
        S.timeElapsed = 0;
        S.consumeFuel = true;
        S.enabled = true;
        if(!S.CheckEmpty())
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

    bool CheckEmpty()
    {
        if(currentFuel < 1.5f)
        {
            fuelGoal = 0;
            currentFuel = 0;
            timeElapsed = 0;
            InitiateFall();
            return true;
        } else
        {
             return false;
        }
       
    }

    void InitiateFall()
    {
        timeElapsed = 0;
        decreaseInitiate = true;
        newSpeed = -5;
        SkyboxScroll.ReverseScroll();
    }

    //testing
    void InitiateClimb()
    {
        newSpeed = 5;
        decreaseInitiate = true;
        //Climb.IncreaseClimb(25f);
        SkyboxScroll.NormalScroll();
    }

    static public float GetCurrentFuel()
    {
        return S.currentFuel;
    }


    
}
