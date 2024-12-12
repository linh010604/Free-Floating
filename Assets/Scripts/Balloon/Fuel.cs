using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

/// <summary>
/// Fuel script for the ship system.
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
    [SerializeField] float drainSpeed = 2;

    /// Time it takes (in secondds) for the ship to refuel to a goal value
    [Header("Time to refuel")]
    [SerializeField] float refuelSpeed = 1f;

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

    /// Power lever for resetting. TEMP PUBLIC FOR OVERHEAT METER
    Power powerLever;


    void Awake()
    {
        S = this;
        fuelMeter = GetComponentInChildren<Slider>();
        fuelMeter.maxValue = maxFuel;
        fuelMeter.value = currentFuel;
        fuelConsumeGoal = currentFuel;

        powerLever = transform.parent.GetChild(3).GetComponent<Power>();
    }

    
    void Update()
    {
        //Debug.Log(consumeFuel);
        CheckEmpty();
        DetectSpeedChange();
        if(consumeFuel)
        {
            ConsumeFuelLerp();
        } 
        else if(increaseFuel)
        {
            IncreaseFuelLerp();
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

        if(S.currentFuel - fuel >= 2)
        {
            S.fuelConsumeGoal -= fuel;
        }
         else
        {
            // Ran out of fuel!
            S.fuelConsumeGoal = 0;
            S.speedChange = true;
            S.newSpeed = -5;
            //SkyboxScroll.ReverseScroll();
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
        // Re-enable lever interaction.
        if(FuelIsEmpty())
        {
            S.powerLever.EnableInteraction(true);
        }

        if((S.currentFuel + fuel) <= S.maxFuel)
        {
            S.increaseFuel = true;
            S.consumeFuel = false;
            S.fuelIncreaseGoal = S.currentFuel + fuel;
        }
        else // adding fuel over max
        {
            S.increaseFuel = true;
            S.consumeFuel = false;
            S.fuelIncreaseGoal = S.maxFuel;
        }
    }

    /// <summary>
    /// Primary means of draining fuel.
    /// Used by lever to use fuel without a specified value.
    /// Called once for every lever release.
    /// </summary>
    /// <param name="fuel"></param>dd
    static public void FuelDrainOverTime()
    {
        S.fuelConsumeGoal = 0;
        S.consumeFuel = true;

        if(!FuelIsEmpty())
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


    // Bool reset after gaining fuel from empty.
    bool emptyInit = true;
    void CheckEmpty()
    {
        if(FuelIsEmpty() && emptyInit)
        {
            currentFuel = 0;
            emptyInit = false;
            powerLever.LeverNoFuel();
            InitiateFall();
        }
        else if(!FuelIsEmpty() && !emptyInit)
        {
            powerLever.EnableInteraction(true);
            emptyInit = true;
        }
    }

    // float to catch the speed before fall
    float oldSpeed;
    void InitiateFall()
    {
        oldSpeed = Climb.GetClimb();
        speedChange = true; 
        newSpeed = Climb.GetFallSpeed();
        //SkyboxScroll.ReverseScroll();
    }

    //testing
    void InitiateClimb()
    {
        newSpeed = Climb.GetMinClimb();
        speedChange = true;
        //SkyboxScroll.NormalScroll();
    }

    // Exponential decay function
    float expDecay(float current, float target, float decay, float deltaTime)
    {
        return target + (current - target) * Mathf.Exp(-decay * deltaTime);
    }
    /// <summary>
    /// Lerp function that drains the ships fuel overrtime.
    /// This is a fixed speed lerp.
    /// </summary>
    float drainDivider = 100f;
    float actualDrainSpeed = 0f;
    bool oneTimer = true;
    void ConsumeFuelLerp()
    {   
        if(oneTimer)
        {
            actualDrainSpeed = drainSpeed / drainDivider;
            oneTimer = false;
        }
        currentFuel = Mathf.MoveTowards(currentFuel, fuelConsumeGoal, drainSpeed * Time.deltaTime);
        fuelMeter.value = Mathf.MoveTowards(currentFuel, fuelConsumeGoal, actualDrainSpeed * Time.deltaTime);
        //currentFuel = expDecay(currentFuel, fuelConsumeGoal, actualDrainSpeed, Time.deltaTime);
        //fuelMeter.value = expDecay(currentFuel, fuelConsumeGoal, actualDrainSpeed, Time.deltaTime);
    }

    /// <summary>
    /// Lerp function that increases fuel.
    /// This is a fixed time lerp.
    /// </summary>
    bool beginFuelLerp = true;
    float timeElapsed2 = 0f;
    void IncreaseFuelLerp()
    {   
        // This if statement is reset every time this lerp finishes.
        if(beginFuelLerp)
        {
            timeElapsed2 = 0f;
            beginFuelLerp = false;
        }
        timeElapsed2 += Time.deltaTime;
        currentFuel = Mathf.Lerp(currentFuel, fuelIncreaseGoal, timeElapsed2 * refuelSpeed);
        fuelMeter.value = Mathf.Lerp(fuelMeter.value, fuelIncreaseGoal, timeElapsed2 * refuelSpeed);

        // Check if we have reached our goal, if we have stop increasing and go back to consuming. NO!
        if(fuelMeter.value == fuelIncreaseGoal)
        {
            if(increaseFuel)
            {
                fuelIncreaseGoal = 0; // reset goal
                increaseFuel = false;
                beginFuelLerp = true; 
                
                // Only resume fuel drain if lever resetting.
                if(powerLever.IsLeverResetting())
                {
                    consumeFuel = true;
                }
            }
        }
    }


    /// <summary>
    /// If a speed change is detected, i.e:
    /// Fall: Lever fully reset, out of fuel
    /// Climb: Lever resetting with availible fuel
    /// </summary>
    void DetectSpeedChange()
    {
        if(speedChange)
        {
            CamShake.shakecamera();
            //Debug.LogError(oldSpeed + "OLD SPEED" + oldSpeed > newSpeed);
            // Account for pressure speed. If starting ascent, use pressure speed. Otherwise, 
            // use drop speed.
            if(oldSpeed > newSpeed && Mathf.Sign(newSpeed) == 1)
            {
                Climb.SetClimb(oldSpeed);
            } else
            {
                Climb.SetClimb(newSpeed);
            }

            // if(newSpeed < oldSpeed)
            // {
            //     Climb.SetClimb(5f);
            // }

            // if(newSpeed == -5)
            // {
            //     Climb.SetClimb(newSpeed);
            // } 
            speedChange = false;
        }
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
        if(S.currentFuel < 2f)
        {
            return true;
        }
        return false;
    }

    static public float GetOldSpeed()
    {
        return S.oldSpeed;
    }

    static public void SetOldSpeed(float oldSpeed)
    {
        S.oldSpeed = oldSpeed;
    }

    /// <summary>
    /// TEMP FOR OVERHEAT METER
    /// </summary>
    /// <returns></returns>
    static public Power GET_POWER_TEMP()
    {
        return S.powerLever;
    }


    
}
