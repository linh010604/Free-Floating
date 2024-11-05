using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank : MonoBehaviour
{
    private float scaleMax;
    private Engine engine;

    void Awake() {
        scaleMax = transform.localScale.x;
        engine = GetComponentInParent<Engine>();
    }

    // Update is called once per frame
    void Update()
    {   
        // Alters the localScale according to the engine's fuel level
        float newScale = scaleMax * (engine.fuelLevel * 0.01f);
        transform.localScale = new Vector3(newScale, transform.localScale.y, transform.localScale.z);
        // Moves the position of the object as well so that only the top face is scaled
        transform.localPosition = new Vector3((scaleMax - newScale) * 0.5f, transform.localPosition.y, transform.localPosition.z);
    }
}
