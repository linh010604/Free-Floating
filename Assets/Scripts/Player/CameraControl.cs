using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public static CameraControl CAMERA_CONTROL;

    [SerializeField] private List<Camera> mainCameras;
    [SerializeField] private GameObject mainCameraHolder;

    [SerializeField] private float cameraZoomTime = 1;
    private float defaultCameraZ;


    //dynamic
    private IEnumerator mainCameraZoomRoutine;

    private void Awake()
    {
        CAMERA_CONTROL = this;
        defaultCameraZ = mainCameraHolder.transform.localPosition.z;
    }

    public void StartCameraZoom(float targetZ)
    {
        if(mainCameraZoomRoutine != null)
        {
            StopCoroutine(mainCameraZoomRoutine);
            mainCameraZoomRoutine = MainCameraZoomRoutine(targetZ);
            StartCoroutine(mainCameraZoomRoutine);
        }
        else
        {
            mainCameraZoomRoutine = MainCameraZoomRoutine(targetZ);
            StartCoroutine(mainCameraZoomRoutine);
        }
    }

    public void ResetCameraZoom()
    {
        StartCameraZoom(defaultCameraZ);
    }

    private IEnumerator MainCameraZoomRoutine(float targetZ)
    {
        Vector3 startPos = mainCameraHolder.transform.localPosition;
        Vector3 targetPos = new Vector3(mainCameraHolder.transform.localPosition.x, mainCameraHolder.transform.localPosition.y, targetZ);
        Debug.Log(startPos);
        Debug.Log(targetPos);

        bool zooming = true;
        float timer = 0;
        while (zooming)
        {
            timer = timer + Time.deltaTime;
            float lerpVal = timer / cameraZoomTime;
            //Debug.Log(lerpVal);
            Vector3 pos = Vector3.Lerp(startPos, targetPos, lerpVal);
            Debug.Log(pos);
            mainCameraHolder.transform.localPosition = pos;

            if(timer >= cameraZoomTime)
            {
                zooming = false;
                mainCameraHolder.transform.localPosition = targetPos;
            }

            yield return null;
        }
    }
}
