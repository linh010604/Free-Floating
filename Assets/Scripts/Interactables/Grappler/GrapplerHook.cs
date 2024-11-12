using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrapplerHook : MonoBehaviour
{
    private float distance;
    [HideInInspector] public bool hasCrate;
    private Crate heldCrate;

    private void Start()
    {
        hasCrate = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Crate"))
        {
            other.transform.parent = this.gameObject.transform;
            hasCrate = true;
            heldCrate = other.gameObject.GetComponent<Crate>();
            if(heldCrate == null)
            {
                Debug.LogWarning("Caught a crate with no Crate script. Fix that pls");
            }
        }
    }

    public void CatchHook()
    {
        if(heldCrate != null)
        {
            Destroy(heldCrate.gameObject);
        }
    }
}
