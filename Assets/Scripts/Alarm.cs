using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Wwise;

public class Alarm : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event startAlarmEvent;
    [SerializeField] private AK.Wwise.Event stopAlarmEvent;
    public GameObject rotator;
    [SerializeField] private float freq = 0.5f;
    public GameObject lightred;
    private bool flashing;

    public void StartAlarm()
    {
        StartFlash();
        rotator.SetActive(true);
    }

    public void StopAlarm()
    {
        StopFlash();
        rotator.SetActive(false);
    }


    public void StartFlash()
    {
        flashing = true;
        StartCoroutine("Flash");
    }

    public void StopFlash()
    {   
        lightred.SetActive(false);
        flashing = false;
    }

    IEnumerator Flash() {
        while (flashing) {
            if (lightred.activeSelf) {
                lightred.SetActive(false);
                stopAlarmEvent.Post(this.gameObject);
            } else {
                lightred.SetActive(true);
                startAlarmEvent.Post(this.gameObject);
            }
            
            yield return new WaitForSeconds(freq);
        }
    }
}
