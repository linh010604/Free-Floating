using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private float rotAmount = 1f;

    
    void Update() {
        transform.Rotate(0,0,1);
    }
}
