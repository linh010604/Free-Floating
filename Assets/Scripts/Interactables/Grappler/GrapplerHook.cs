using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;

public class GrapplerHook : MonoBehaviour
{
    [HideInInspector] public bool hasCrate;
    public Grabbable heldCrate;

    [Required] [SerializeField] private Rigidbody myRigid;
    [Required] [SerializeField] private Grappler myGrappler;
    [SerializeField] private float hookRetractTime;
    [SerializeField] private Transform hookOrigin;
    [SerializeField] private float hookRange;
    [SerializeField] private float hookSpeed;
    [SerializeField] private GameObject hookCollider;
    [SerializeField] private Rigidbody shipRigid;
    [SerializeField] private float hookYAssist;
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
        transform.rotation = Quaternion.LookRotation(Vector3.left);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Grabbable"))
        {
            Debug.Log("caught crate");
            other.transform.parent = this.gameObject.transform;
            hasCrate = true;
            heldCrate = other.gameObject.GetComponent<Grabbable>();
            myGrappler.PlayGrapplerImpactSound(heldCrate.grabbableType);
            heldCrate.rb.isKinematic = true;
            if(heldCrate == null)
            {
                Debug.LogWarning("Caught a crate with no Crate script. Fix that pls");
            }
            StartRetractHook(transform.position);
            hookCollider.SetActive(false);

            //heldCrate.TurnOffRB();
        }
    }

    public void FireHook(Vector3 cursorPos)
    {
        Vector3 dir = cursorPos - myGrappler.cursorOrigin.position;
        dir.z = 0;
        dir.Normalize();
        dir = dir * hookSpeed;
        //dir.y = dir.y * dir.y;
        hasCrate = false;
        hookCollider.SetActive(true);
        transform.parent = null;
        myRigid.isKinematic = false;
        //myRigid.velocity = shipRigid.velocity;
        myRigid.AddForce(dir, ForceMode.Impulse);
        if(shootHookRoutine == null)
        {
            shootHookRoutine = HookShoot();
            StartCoroutine(HookShoot());
        }
    }

    public void StartRetractHook(Vector3 retractStartPos)
    {
        myRigid.isKinematic = true;
        if(shootHookRoutine != null)
        {
            StopCoroutine(shootHookRoutine);
            shootHookRoutine = null;
        }
        if(retractHookRoutine == null)
        {
            retractHookRoutine = HookRetract(retractStartPos);
            StartCoroutine(retractHookRoutine);
        }
    }

    public IEnumerator HookShoot()
    {
        Vector3 retractStartPos;
        bool shooting = true;
        while (shooting)
        {
            transform.rotation = Quaternion.LookRotation(myRigid.velocity);
            myGrappler.UpdateRopeRenderer();
            yield return null;
            if (Vector3.Distance(transform.position, hookOrigin.transform.position) > hookRange)
            {
                shooting = false;
            }
        }
        StartRetractHook(transform.position);
    }

    private IEnumerator HookRetract(Vector3 retractStartPos)
    {
        myGrappler.StartHookRetractSound();
        Vector3 startRetractPos = transform.position;
        bool returning = true;
        float timer = 0;
        while (returning)
        {
            timer = timer + Time.deltaTime;
            float t = timer / hookRetractTime;
            transform.position = Vector3.Lerp(startRetractPos, myGrappler.hookOrigin.transform.position, t);
            transform.LookAt(retractStartPos);
            myGrappler.UpdateRopeRenderer();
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
        transform.rotation = Quaternion.LookRotation(Vector3.left);
    }

    public void DestroyCrate()
    {
        if(heldCrate != null)
        {
            heldCrate.DestroySelf();
        }
    }

    /*
    public void UpdateRotation(Transform target)
    {
        transform.LookAt(target);
    }
    */
}
