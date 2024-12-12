using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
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


    [Button]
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

    [Button]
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

