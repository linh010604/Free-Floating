using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Wwise;

public class Alarm : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event startAlarmEvent;
    [SerializeField] private AK.Wwise.Event stopAlarmEvent;

    public void StartAlarm()
    {
        startAlarmEvent.Post(this.gameObject);
    }

    public void StopAlarm()
    {
        stopAlarmEvent.Post(this.gameObject);
    }
}
