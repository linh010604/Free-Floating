using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]


public class Crate : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] private float lowestDrag;
    [SerializeField] private float highestDrag;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.drag = Random.Range(lowestDrag, highestDrag);

    }
    void Update()
    {
        if (transform.position.y < Camera.main.transform.position.y - 10)
        {
            Destroy(gameObject);
        }
    }
}
