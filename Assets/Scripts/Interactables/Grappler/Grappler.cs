using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Wwise;

public class Grappler : Interactable
{
    [SerializeField] private GameObject grapplerHook;
    private GrapplerHook grapplerHookScript;
    [SerializeField] private GameObject cursor;
    [SerializeField] private GameObject cursorTarget;
    private GameObject mainCamera;
    //[SerializeField] private float hookCooldown;
    public Transform hookOrigin;
    //[SerializeField] private float hookRange;
    //[SerializeField] private float hookSpeed;
    //41[SerializeField] private float hookResetDistance;
    [SerializeField] private bool hookFired;
    [SerializeField] private float cursorRange;
    [SerializeField] private Transform cursorOrigin;
    [Header("Camera")]
    [SerializeField] private float cameraTargetZoom = -15;

    [Header("Cursor")]
    [SerializeField] private float cursorMargin;

    [Header("Item Ejection Info")]
    [SerializeField] private Vector2 itemXForceMinMax;
    [SerializeField] private Vector2 itemYForceMinMax;
    [SerializeField] private Transform ejectionPoint;

    [Header("Line Renderer Info")]
    [SerializeField] private LineRenderer ropeRenderer;
    [SerializeField] private Transform ropeOrigin;
    [SerializeField] private Transform ropeTarget;

    [Header("Sound")]
    [SerializeField] private GameObject soundTarget;
    [SerializeField] private AK.Wwise.Event grapplerFire;
    [SerializeField] private AK.Wwise.Event grapplerRetract;
    [SerializeField] private AK.Wwise.Event grapplerFinish;
    [SerializeField] private AK.Wwise.Event grapplerImpactCrate;
    [SerializeField] private AK.Wwise.Event grapplerCrushCrate;
    [SerializeField] private AK.Wwise.Event grapplerImpactRock;

    private bool cameraLerp = false;

    private IEnumerator shootHookRoutine;

    protected override void Awake()
    {
        base.Awake();
        cursor.SetActive(false);
        grapplerHookScript = grapplerHook.GetComponent<GrapplerHook>();
        mainCamera = Camera.main.gameObject;
        grapplerHook.transform.position = hookOrigin.transform.position;
        HideRopeRenderer();
        UpdateRopeRenderer();
    }

    public override void PlayerStartInteraction()
    {
        base.PlayerStartInteraction();
        cursor.SetActive(true);
        cameraLerp = true;
        cursor.transform.position = hookOrigin.transform.position;
        CameraControl.CAMERA_CONTROL.StartCameraZoom(cameraTargetZoom);
    }

    public override void PlayerEndInteraction()
    {
        base.PlayerEndInteraction();
        cursor.SetActive(false);
        cameraLerp = false;
        CameraControl.CAMERA_CONTROL.ResetCameraZoom();
    }

    public override void ReceiveCursorDeltaInformation(Vector2 playerInput)
    {
        base.ReceiveCursorDeltaInformation(playerInput);
        MoveCursor(playerInput);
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
            ShowRopeRenderer();
            grapplerFire.Post(this.gameObject);
        }
    }

    public void ResetHook()
    {
        //checks for and spawns items
        if(grapplerHookScript.heldCrate != null)
        {
            switch (grapplerHookScript.heldCrate.grabbableType)
            {
                case Grabbable.eGrabbableType.Crate:
                    grapplerCrushCrate.Post(this.gameObject);
                    foreach(KeyValuePair<InventoryManager.eItemType, int> key in grapplerHookScript.heldCrate.drops)
                    {
                        for(int i = 0; i < key.Value; i++)
                        {
                            EjectItem(key.Key);
                            Debug.Log("Item spawned");
                        }
                    }
                    break;
                case Grabbable.eGrabbableType.Asteroid:
                    PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.asteroid);
                    break;
            }

            grapplerHookScript.heldCrate.DestroySelf();
        }
        else
        {
            //do nothing
        }

        //finalizes the hook's position
        grapplerHook.transform.parent = this.gameObject.transform;
        grapplerHook.transform.position = hookOrigin.transform.position;
        grapplerHook.transform.rotation = hookOrigin.transform.rotation;
        grapplerFinish.Post(this.gameObject);
        HideRopeRenderer();
        hookFired = false;

        /*
        Altitude altitude = FindAnyObjectByType<Altitude>();
        float maxAltitude = altitude.GetMaxAltitude();
        float currentAltitude = altitude.GetCurrentAltitude();
        Debug.Log(currentAltitude);
        Debug.Log(maxAltitude);
        Debug.Log(maxAltitude*.66f);
        if (grapplerHookScript.hasCrate && (currentAltitude >= maxAltitude * .66f))
        {
            PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.coal);
            PlayerMovement.PLAYER_MOVEMENT.ForceStopInteract();
            Debug.Log("1");
        }
        else if (grapplerHookScript.hasCrate && (currentAltitude >= maxAltitude * .33f))
        {
            int randomValue = Random.Range(0, 2);
            if (randomValue == 0)
            {
                PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.coal);
                PlayerMovement.PLAYER_MOVEMENT.ForceStopInteract();
                Debug.Log("2");
            }
            else
            {
                PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.scrap);
                PlayerMovement.PLAYER_MOVEMENT.ForceStopInteract();
                Debug.Log("2");
            }
        }
        else if (grapplerHookScript.hasCrate)
        {
            int randomValue = Random.Range(0, 3);
            if (randomValue == 0)
            {
                PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.wood);
                PlayerMovement.PLAYER_MOVEMENT.ForceStopInteract();
                Debug.Log("2");
            }
            if (randomValue == 1)
            {
                PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.scrap);
                PlayerMovement.PLAYER_MOVEMENT.ForceStopInteract();
                Debug.Log("2");
            }
            else
            {
                PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(InventoryManager.eItemType.coal); 
                PlayerMovement.PLAYER_MOVEMENT.ForceStopInteract();
                Debug.Log("2");
            }
        }
        */
    }

    private void MoveCursor(Vector2 playerInput)
    {
        Vector3 delta = playerInput * cursorSpeed * Time.deltaTime;
        Vector3 newPos = cursor.transform.position + delta;

        Vector2 screenPoint = Camera.main.WorldToScreenPoint(newPos);

        if (screenPoint.y > Camera.main.pixelHeight - cursorMargin || screenPoint.y < 0 + cursorMargin)
        {
            newPos.y = cursor.transform.position.y;
        }

        if (screenPoint.x > Camera.main.pixelWidth - cursorMargin || screenPoint.x < 0 + cursorMargin)
        {
            newPos.x = cursor.transform.position.x;
        }

        cursor.transform.position = newPos;

        //grapplerHookScript.UpdateRotation(cursor.transform);
    }

    private void EjectItem(InventoryManager.eItemType itemType)
    {
        if(PlayerMovement.PLAYER_MOVEMENT.heldItem == null && PlayerMovement.PLAYER_MOVEMENT.activeInteractable == this)
        {
            PlayerMovement.PLAYER_MOVEMENT.ForceItemIntoHand(itemType);
        }
        else
        {
            Item item = InventoryManager.INVENTORY_MANAGER.CreateItem(itemType, ejectionPoint.position);
            Vector3 force = new Vector3(Random.Range(itemXForceMinMax.x, itemXForceMinMax.y), Random.Range(itemYForceMinMax.x, itemYForceMinMax.y), 0);
            item.itemRigid.AddForce(force, ForceMode.Impulse);
        }
    }

    public void UpdateRopeRenderer()
    {
        ropeRenderer.positionCount = 2;
        ropeRenderer.SetPosition(0, ropeOrigin.position);
        ropeRenderer.SetPosition(1, ropeTarget.position);
    }

    private void HideRopeRenderer()
    {
        ropeRenderer.gameObject.SetActive(false);
    }

    private void ShowRopeRenderer()
    {
        ropeRenderer.gameObject.SetActive(true);
    }

    public void StartHookRetractSound()
    {
        grapplerRetract.Post(this.gameObject);
    }

    public void PlayGrapplerImpactSound(Grabbable.eGrabbableType grabbableType)
    {
        switch (grabbableType)
        {
            case Grabbable.eGrabbableType.Crate:
                grapplerImpactCrate.Post(grapplerHook);
                break;
            case Grabbable.eGrabbableType.Asteroid:
                grapplerImpactRock.Post(grapplerHook);
                break;
        }
    }
}
