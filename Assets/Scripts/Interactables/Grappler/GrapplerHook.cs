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
    [SerializeField] private Transform hookOrigin;
    [SerializeField] private float hookRange;
    [SerializeField] private float hookSpeed;
    [SerializeField] private GameObject hookCollider;
    private IEnumerator shootHookRoutine;
    private IEnumerator retractHookRoutine;

    private void Awake()
    {
        myRigid.isKinematic = true;
    }

    private void Start()
    {
        hasCrate = false;
        hookCollider.SetActive(false);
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

            heldCrate.TurnOffRB();
        }
    }

    public void CatchHook()
    {
        if(heldCrate != null)
        {
            Destroy(heldCrate.gameObject);
        }
    }

    public void FireHook(Vector3 cursorPos)
    {
        Vector3 dir = cursorPos - hookOrigin.position;
        dir.z = 0;
        dir.Normalize();
        dir = dir * hookSpeed;
        hasCrate = false;
        hookCollider.SetActive(true);

        myRigid.isKinematic = false;
        myRigid.AddForce(dir, ForceMode.Impulse);
        transform.parent = null;
        if(shootHookRoutine == null)
        {
            shootHookRoutine = HookShoot();
            StartCoroutine(HookShoot());
        }
    }

    public void StartRetractHook()
    {
        myRigid.isKinematic = true;
        if(retractHookRoutine == null)
        {
            retractHookRoutine = HookRetract();
            StartCoroutine(retractHookRoutine);
        }
    }

    public IEnumerator HookShoot()
    {
        bool shooting = true;
        //Quaternion rot = new Quaternion();
        //rot.SetLookRotation(myRigid.velocity);
        //transform.rotation = Quaternion.Euler(myRigid.velocity);

        while (shooting)
        {

            //transform.rotation = Quaternion.Euler(myRigid.velocity);

            yield return null;
            if (Vector3.Distance(transform.position, hookOrigin.transform.position) > hookRange)
            {
                shooting = false;
            }
        }
        StartRetractHook();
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
        retractHookRoutine = null;
        shootHookRoutine = null;
        hookCollider.SetActive(false);
    }

    public void DestroyCrate()
    {
        if(heldCrate != null)
        {
            Destroy(heldCrate.gameObject);
        }
    }

    public void UpdateRotation(Transform target)
    {
        transform.LookAt(target);
    }
}
