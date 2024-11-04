using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Engine : MonoBehaviour
{
    [Tooltip("The amount of fuel remaining in the engine")]
    [Range(0,100)]
    public float fuelLevel = 50f;
    [Tooltip("The amount of fuel burned every second")]
    public float burnRate = 0.5f;
    [Tooltip("The strength of the engine")]
    [Range(0,10)]
    public int strength = 3;


    void AddFuel(float amount)
    {
        fuelLevel += amount;
    }

    private void FixedUpdate()
    {
        fuelLevel = Mathf.Clamp(fuelLevel - burnRate/50f, 0f, 100f);
    }


}
