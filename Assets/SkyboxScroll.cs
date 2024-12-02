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
    float scrollSpeed = 0;
    // Update is called once per frame
    void Update()
    {
        //float speed = Input.GetAxisRaw(AxisInput.Horizontal) * 5.0f;
        transform.Rotate(scrollNegative * scrollSpeed, 0, 0);
        
    }

    static public void ReverseScroll()
    {
        S.scrollSpeed = 0.0035f;
        S.scrollNegative = 1f;
    }

    static public void NormalScroll()
    {
        S.scrollSpeed = 0.005f;
        S.scrollNegative = -1f;
    }

    static public void IncreaseScrolll(float increase)
    {
        S.scrollSpeed += increase;
    }

    static public void DecreaseScroll(float decrease)
    {
        S.scrollSpeed -= decrease;
    }

    static public void SetScroll(float scroll)
    {
        S.scrollSpeed = scroll / 1600f;
    }
}

