using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;

public class GrapplerHook : MonoBehaviour
{
    [HideInInspector] public bool hasCrate;
    private Crate heldCrate;

    [Required] [SerializeField] private Rigidbody myRigid;
    [Required] [SerializeField] private Grappler myGrappler;
    [SerializeField] private float hookRetractTime;

    private void Awake()
    {
        myRigid.isKinematic = true;
    }

    private void Start()
    {
        hasCrate = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Crate"))
        {
            Debug.Log("caught crate");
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

    public void FireHook(Vector3 force)
    {
        myRigid.isKinematic = false;
        myRigid.AddForce(force, ForceMode.Impulse);
        transform.parent = null;
    }

    public void StartRetractHook()
    {
        myRigid.isKinematic = true;
        StartCoroutine(HookRetract());
    }

    private IEnumerator HookRetract()
    {
        Vector3 startRetractPos = transform.position;
        bool returning = true;
        float timer = 0;
        while (returning)
        {
            timer = timer + Time.deltaTime;
            float t = timer / hookRetractTime;
            transform.position = Vector3.Lerp(startRetractPos, myGrappler.hookOrigin.transform.position, t);
            if(timer >= hookRetractTime)
            {
                returning = false;
            }
            yield return null;
        }
        FinishRetractHook();
    }

    private void FinishRetractHook()
    {
        myGrappler.ResetHook();
    }
}
