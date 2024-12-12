using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using Wwise;

public class BurnerEffects : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event burnerStart;
    [SerializeField] private AK.Wwise.Event burnerStop;

    [SerializeField] private List<VisualEffect> burnerEffects = new List<VisualEffect>();

    private bool burnerOn;

    private void Awake()
    {
        foreach(VisualEffect burnEffect in burnerEffects)
        {
            burnEffect.Stop();
        }
    }

    private void Update()
    {
        bool fuel = Fuel.ConsumingFuel();
        if (fuel)
        {
            if (burnerOn == false)
            {
                StartBurner();
            }
        }
        else
        {
            if (burnerOn)
            {
                StopBurner();
            }
        }
    }

    private void StartBurner()
    {
        burnerOn = true;
        burnerStart.Post(this.gameObject);
        foreach(VisualEffect burnEffect in burnerEffects)
        {
            burnEffect.Play();
        }
    }

    private void StopBurner()
    {
        burnerOn = false;
        burnerStop.Post(this.gameObject);
        foreach (VisualEffect burnEffect in burnerEffects)
        {
            burnEffect.Stop();
        }
    }
}
