using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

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
    /// Slider speed
    float sliderSpeed = 0.2f;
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


    void Awake()
    {
        S = this;
        fuelMeter = GetComponentInChildren<Slider>();
        fuelMeter.maxValue = maxFuel;
        fuelMeter.value = currentFuel;
        fuelGoal = currentFuel;
        enabled = false;
        UseFuel(20); // this will be in ignition 
    }


    float decreaseSpeed = 0;
    void Update()
    {
        timeElapsed += Time.deltaTime;

        // Update our current fuel and meter in ship gradually at same time.
        currentFuel = Mathf.Lerp(currentFuel, fuelGoal, timeElapsed * sliderSpeed);
        fuelMeter.value = Mathf.Lerp(fuelMeter.value, fuelGoal, timeElapsed * sliderSpeed);

        if(decreaseInitiate)
        {
            // With decrease climb, must lerp from 0 to the deduction amount,
            // not the total speed we looking for. CHANGED TO SET NVM
            decreaseSpeed = Mathf.Lerp(Climb.GetClimb(), newSpeed, timeElapsed * sliderSpeed);
            Climb.SetClimb(decreaseSpeed); 
        }


        //Climb.IncreaseClimb(Mathf.Lerp(Climb.GetClimb(), 50, timeElapsed * sliderSpeed));


        // may need float approx == to nearest decimal place so not stuck at 0.999...
        // After fuel is done being added/reduced, disable this mono.
        if(currentFuel == fuelGoal && fuelMeter.value == fuelGoal)
        {
            enabled = false;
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
    static public void UseFuel(int fuel)
    {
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


    
}
