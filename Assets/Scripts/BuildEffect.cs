using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class BuildEffect : MonoBehaviour
{
    [SerializeField] private VisualEffect buildEffect;
    [SerializeField] private float lifeTime;
    // Start is called before the first frame update
    public void StartEffect()
    {
        buildEffect.Play();
        Invoke("StopEffect", lifeTime);
    }

    private void StopEffect()
    {
        buildEffect.Stop();
    }
}
