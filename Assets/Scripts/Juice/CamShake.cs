using UnityEngine;
using System.Collections;

/// <summary>
/// Credit: https://gist.github.com/ftvs/5822103
/// </summary>
public class CamShake : MonoBehaviour
{

static private CamShake S;
// Transform of the camera to shake. Grabs the gameObject's transform
// if null.
public Transform camTransform;

// How long the object should shake for.
public float shakeDuration = 1f;

// Amplitude of the shake. A larger value shakes the camera harder.
public float shakeAmount = 0.7f;
public float decreaseFactor = 1.0f;

public bool shaketrue = false;

Vector3 originalPos;
float originalShakeDuration; 


void Awake()
{
    S = this;
    if (camTransform == null)
    {
        camTransform = GetComponent(typeof(Transform)) as Transform;
    }
}

void OnEnable()
{
    originalPos = camTransform.localPosition;
    originalShakeDuration = shakeDuration; 
}

void Update()
{
    if (shaketrue)
    {
        if (shakeDuration > 0)
        {
            camTransform.localPosition = Vector3.Lerp(camTransform.localPosition,originalPos + Random.insideUnitSphere * shakeAmount,Time.deltaTime * 3);

            shakeDuration -= Time.deltaTime * decreaseFactor;
        }
        else
        {
            shakeDuration = originalShakeDuration; 
            camTransform.localPosition = originalPos;
            shaketrue = false;
            enabled = false;
        }
    }
}

    public static void shakecamera()
    {
        S.enabled = true;
        S.shaketrue = true;
    }
}