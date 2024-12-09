using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ControlPanel : Interactable
{
    [Header("Components")]
    [SerializeField] private GameObject verticalHandle;
    [SerializeField] private GameObject fullPanel;

    [Header("Cursor")]
    [SerializeField] private GameObject cursor;
    [SerializeField] private Transform cursorDefaultPos;
    [SerializeField] private LayerMask handleLayer;
    [SerializeField] private float cursorMargin;

    [Header("HandleInteraction")]
    [SerializeField] private Transform vertDefaultPosition;
    [SerializeField] private AnimationCurve handleResponseCurve;
    [SerializeField] private float handlePullLength;
    [SerializeField] private float handleReturnTime;

    [Header("Extra")]
    [SerializeField] private float cameraZoomZ;

    private int vertPos = 2;
    private int horizPos = 2;

    private IEnumerator holdingHandleRoutine;
    private bool holdingHandle = false;


    protected override void Awake()
    {
        base.Awake();
        verticalHandle.transform.position = vertDefaultPosition.position;
        cursor.SetActive(false);
        //fullPanel.SetActive(false);
    }

    public override void PlayerStartInteraction()
    {
        base.PlayerStartInteraction();
        cursor.SetActive(true);
        CameraControl.CAMERA_CONTROL.StartCameraZoom(cameraZoomZ);
        //fullPanel.SetActive(true);
        //Cursor.visible = true;
    }

    public override void PlayerEndInteraction()
    {
        base.PlayerEndInteraction();
        cursor.transform.position = cursorDefaultPos.position;
        cursor.SetActive(false);
        CameraControl.CAMERA_CONTROL.ResetCameraZoom();
        //fullPanel.SetActive(false);
        //Cursor.visible = false;
        holdingHandle = false;
    }

    public override void ReceiveCursorDeltaInformation(Vector2 playerInput)
    {
        base.ReceiveCursorDeltaInformation(playerInput);
        MoveCursor(playerInput);
    }

    public override void RecieveSelectHeldInformation(bool playerInput)
    {
        base.RecieveSelectHeldInformation(playerInput);
        if(holdingHandle == true && playerInput == false)
        {
            holdingHandle = false;
            //Debug.Log("dropping handle");
        }
    }

    public override void RecieveSelectInformation(bool playerInput)
    {
        base.RecieveSelectInformation(playerInput);
        if (playerInput)
        {
            //Debug.Log("click recieved");
            if (CheckInteractingHandle())
            {
                if(holdingHandle == false)
                {
                    if(holdingHandleRoutine != null)
                    {
                        StopCoroutine(holdingHandleRoutine);
                    }
                    holdingHandleRoutine = HoldingHandle();
                    StartCoroutine(holdingHandleRoutine);
                    holdingHandle = true;
                }
            }
        }
    }

    private IEnumerator HoldingHandle()
    {
        bool holding = true;
        while (holding)
        {
            //Debug.Log("hold!");
            yield return null;
            Vector3 handleTargetPos = verticalHandle.transform.position;
            handleTargetPos.y = cursor.transform.position.y;

            if(handleTargetPos.y < vertDefaultPosition.position.y && handleTargetPos.y > (vertDefaultPosition.position + handlePullLength * Vector3.down).y)
            {
                verticalHandle.transform.position = handleTargetPos;
            }

            //break out of loop
            if(holdingHandle == false)
            {
                holding = false;
            }
        }

        bool decreasing = true;
        float initDist = Vector3.Distance(verticalHandle.transform.position, vertDefaultPosition.position);
        Vector3 initPos = verticalHandle.transform.position;
        float modDist = initDist / handlePullLength;
        float timeToDecrease = modDist * handleReturnTime;

        float timer = 0;
        while (decreasing)
        {
            timer = timer + Time.deltaTime;
            float t = timer / handleReturnTime;
            Vector3 handleTargetPos = Vector3.Lerp(initPos, vertDefaultPosition.transform.position, t);
            verticalHandle.transform.position = handleTargetPos;
            yield return null;
            //Debug.Log("decrease!");
        }
    }

    private bool CheckInteractingHandle()
    {
        Ray ray = new Ray(cursor.transform.position, cursor.transform.position - Camera.main.transform.position);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit, 10, handleLayer))
        {
            if (hit.collider.gameObject.CompareTag("Handle"))
            {
                //Debug.Log("clicked handle");
                return true;
            }
        }

        return false;
    }

    private void MoveCursor(Vector2 playerInput)
    {
        Vector3 delta = playerInput * cursorSpeed * Time.deltaTime;
        Vector3 newPos = cursor.transform.position + delta;

        Vector2 screenPoint = Camera.main.WorldToScreenPoint(newPos);

        if(screenPoint.y > Camera.main.pixelHeight - cursorMargin || screenPoint.y < 0 + cursorMargin)
        {
            newPos.y = cursor.transform.position.y;
        }

        if(screenPoint.x > Camera.main.pixelWidth - cursorMargin || screenPoint.x < 0 + cursorMargin)
        {
            newPos.x = cursor.transform.position.x;
        }

        cursor.transform.position = newPos;
    }
}
