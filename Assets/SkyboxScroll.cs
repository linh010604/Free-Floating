using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkyboxScroll : MonoBehaviour
{

    
    // Update is called once per frame
    void Update()
    {
        //float speed = Input.GetAxisRaw(AxisInput.Horizontal) * 5.0f;
        transform.Rotate(-0.01f, 0, 0);
        
    }
}

