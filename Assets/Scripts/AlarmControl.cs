using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Wwise;

public class AlarmControl : MonoBehaviour
{
    public static AlarmControl ALARM_CONTROL;

    [SerializeField] private List<Alarm> alarms = new List<Alarm>();

    private void Awake()
    {
        if(ALARM_CONTROL == null)
        {
            ALARM_CONTROL = this;
        }
        else
        {
            Debug.LogWarning("Ignoring this extra alarm control");
        }
    }

    public void StartAlarm()
    {
        foreach(Alarm alarm in alarms)
        {
            if (alarm.gameObject.activeSelf)
            {
                alarm.StartAlarm();
            }
        }
    }

    public void StopAlarm()
    {
        foreach(Alarm alarm in alarms)
        {
            if (alarm.gameObject.activeSelf)
            {
                alarm.StopAlarm();
            }
        }
    }
}

