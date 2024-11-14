using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grappler : Interactable
{
    [SerializeField] private GameObject grapplerHook;
    private GrapplerHook grapplerHookScript;
    [SerializeField] private GameObject cursor;
    [SerializeField] private GameObject cursorTarget;
    private GameObject mainCamera;
    //[SerializeField] private float hookCooldown;
    public Transform hookOrigin;
    [SerializeField] private float hookRange;
    [SerializeField] private float hookSpeed;
    [SerializeField] private float hookResetDistance;
    [SerializeField] private bool hookFired;
    [SerializeField] private float cursorRange;
    [SerializeField] private Transform cursorOrigin;
    [Header("Camera")]
    [SerializeField] private float baseFOV;
    [SerializeField] private float increasedFOV;
    [SerializeField] private float lerpSpeedFOV;
    private bool cameraLerp = false;

    private IEnumerator shootHookRoutine;

    protected override void Awake()
    {
        base.Awake();
        cursor.SetActive(false);
        grapplerHookScript = grapplerHook.GetComponent<GrapplerHook>();
        mainCamera = Camera.main.gameObject;
        grapplerHook.transform.position = hookOrigin.transform.position;
    }
    private void Update()
    {
        LerpCameraFOV();
    }
    public override void PlayerStartInteraction()
    {
        base.PlayerStartInteraction();
        cursor.SetActive(true);
        cameraLerp = true;
        cursor.transform.position = hookOrigin.transform.position;
    }

    public override void PlayerEndInteraction()
    {
        base.PlayerEndInteraction();
        cursor.SetActive(false);
        cameraLerp = false;
    }

    public override void ReceiveCursorDeltaInformation(Vector2 playerInput)
    {
        Vector3 delta = playerInput * cursorSpeed * Time.deltaTime;


        cursor.transform.position = cursor.transform.position + delta;
        /*
        if(Vector3.Distance(targetPos, cursorOrigin.transform.position) >= cursorRange)
        {
            targetPos = (cursorOrigin.transform.position - targetPos).normalized * cursorRange;
        }
        */
        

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
        if(hookFired == false)
        {
            hookFired = true;
            grapplerHookScript.FireHook(cursor.transform.position);
        }
    }

    /*
    private IEnumerator ShootHookRoutine()
    {
        Vector3 dir = cursor.transform.position - hookOrigin.position;
        dir.z = 0;
        dir.Normalize();
        dir = dir * hookSpeed;
        grapplerHookScript.FireHook(dir);

        //grapplerHook.transform.parent = null;
        grapplerHook.transform.forward = dir;

        grapplerHookScript.StartRetractHook();
    }
    */

    public void ResetHook()
    {
        grapplerHookScript.CatchHook();
        grapplerHook.transform.parent = this.gameObject.transform;
        grapplerHook.transform.position = hookOrigin.transform.position;
        grapplerHook.transform.rotation = hookOrigin.transform.rotation;
        hookFired = false;
        if (grapplerHookScript.hasCrate)
        {
            PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.wood);
            PlayerMovement.PLAYER_MOVEMENT.ForceStopInteract();
        }
    }

    private void LerpCameraFOV()
    {
        float targetFOV = cameraLerp ? increasedFOV: baseFOV;
        Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, targetFOV, lerpSpeedFOV * Time.deltaTime);
    }
}
