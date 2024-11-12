using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grappler : Interactable
{
    [SerializeField] private GameObject grapplerHook;
    private GrapplerHook grapplerHookScript;
    [SerializeField] private GameObject cursor;
    //[SerializeField] private float hookCooldown;
    [SerializeField] private Transform hookOrigin;
    [SerializeField] private float hookRange;
    [SerializeField] private float hookSpeed;
    [SerializeField] private float hookResetDistance;

    private IEnumerator shootHookRoutine;

    protected override void Awake()
    {
        base.Awake();
        grapplerHookScript = grapplerHook.GetComponent<GrapplerHook>();
        grapplerHook.transform.position = hookOrigin.transform.position;
    }

    public override void PlayerStartInteraction()
    {
        base.PlayerStartInteraction();
        cursor.SetActive(true);
    }

    public override void PlayerEndInteraction()
    {
        base.PlayerEndInteraction();
        cursor.SetActive(false);
    }

    public override void ReceiveCursorDeltaInformation(Vector2 playerInput)
    {
        Vector3 delta = playerInput * cursorSpeed * Time.deltaTime;


        cursor.transform.position = cursor.transform.position + delta;
    }

    public override void RecieveSelectInformation(bool playerInput)
    {
        base.RecieveSelectInformation(playerInput);
        if (playerInput)
        {
            ShootHook();
        }
    }

    private void ShootHook()
    {
        if(shootHookRoutine == null)
        {
            Debug.Log("shootingHook");
            shootHookRoutine = ShootHookRoutine();
            StartCoroutine(shootHookRoutine);
        }
    }

    private IEnumerator ShootHookRoutine()
    {
        Vector3 dir = cursor.transform.position - hookOrigin.position;
        dir.z = 0;
        dir.Normalize();

        grapplerHook.transform.parent = null;
        grapplerHook.transform.forward = dir;

        bool shooting = true;
        while (shooting)
        {
            yield return null;
            grapplerHook.transform.position = grapplerHook.transform.position + dir * hookSpeed * Time.deltaTime;
            if(Vector3.Distance(grapplerHook.transform.position, hookOrigin.transform.position) > hookRange)
            {
                shooting = false;
            }
        }

        bool returning = true;
        while (returning)
        {
            yield return null;
            dir = hookOrigin.transform.position - grapplerHook.transform.position;
            dir.Normalize();
            grapplerHook.transform.position = grapplerHook.transform.position + dir * hookSpeed * Time.deltaTime;
            if(Vector3.Distance(grapplerHook.transform.position, hookOrigin.transform.position) < hookResetDistance)
            {
                returning = false;
            }
        }
        ResetHook();
    }

    private void ResetHook()
    {
        grapplerHookScript.CatchHook();
        grapplerHook.transform.parent = this.gameObject.transform;
        grapplerHook.transform.position = hookOrigin.transform.position;
        grapplerHook.transform.rotation = hookOrigin.transform.rotation;
        shootHookRoutine = null;
    }
}
