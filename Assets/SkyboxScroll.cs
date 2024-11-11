using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class SkyboxScroll : MonoBehaviour
{
    static private SkyboxScroll S;

    void Start()
    {
        S = this;
    }
    
    float scrollNegative = -1f;
    // Update is called once per frame
    void Update()
    {
        //float speed = Input.GetAxisRaw(AxisInput.Horizontal) * 5.0f;
        transform.Rotate(scrollNegative * 0.005f, 0, 0);
        
    }

    static public void ReverseScroll()
    {
        S.scrollNegative = 1f;
    }

    static public void NormalScroll()
    {
        S.scrollNegative = -1f;
    }
}

