using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

/// <summary>
/// Altitude levels associated with respective y position.
/// </summary>
public enum AltitudeLevel
{
    Level1,
    Level2,
    Level3
}

public class Altitude : MonoBehaviour
{
    private static Altitude S;

    /// Current altitude of the balloon
    public float currentAltitude;

    [Header("Adjust the max altitude able to be reached.")]
    [SerializeField] float maxAltitude;

    [Header("Adjust the min altitude able to be reached.")]
    [SerializeField] float minAltitude;

    [Header("Adjust the altitude at which an Alarm sounds.")]
    [SerializeField] float alarmAltitude;

    [Header("Level 1 altitude")]
    [SerializeField] float level1Alt = 0;
    [Header("Level 2 altitude")] 
    [SerializeField] float level2Alt = 0;
    [Header("Level 3 altitude")]
    [SerializeField] float level3Alt = 0;

    [ShowNonSerializedField]
    AltitudeLevel currentLevel = AltitudeLevel.Level1;
    private bool startedAlarm = false;

    /// Balloon transform.
    Transform balloonTrans;
    /// Dial text to display altitude
    TMP_Text dialText;
    

    // Start is called before the first frame update
    void Awake()
    {
        S = this;
        balloonTrans = transform.parent.transform.parent;
        currentAltitude = balloonTrans.position.y;
        dialText = GetComponentInChildren<TMP_Text>();
        
    }

    void FixedUpdate()
    {
        currentAltitude = balloonTrans.position.y;
        int displayInt = (int)currentAltitude;
        dialText.text = displayInt.ToString();

        WatchLevel(currentAltitude);


        if (currentAltitude <= alarmAltitude && !startedAlarm) {
            startedAlarm = true;
            AlarmControl.ALARM_CONTROL.StartAlarm();
        } else if (currentAltitude > alarmAltitude) {
            startedAlarm = false;
            AlarmControl.ALARM_CONTROL.StopAlarm();
        }
    }

    void Update()
    {
        //Back and forth rotation for fun.
        float angle = Mathf.Sin(Time.time * 0.3f) * 5f;
        balloonTrans.localRotation = Quaternion.Euler(balloonTrans.localRotation.eulerAngles.x, balloonTrans.eulerAngles.y, angle );
    }

    /// <summary>
    /// Ensure max altitude is not exceeded.
    /// </summary>
    /// <returns>
    /// True if not exceeded, false if it is.
    /// </returns>
    public static bool MAX_ALTITUDE_CHECK()
    {
        if(S.maxAltitude > S.currentAltitude)
        {
            return true;
        } else
        {
            return false;
        }
    }

    /// <summary>
    /// Ensure min altitude is not exceeded.
    /// </summary>
    /// <returns>
    /// True if not exceeded, false if it is.
    /// </returns>
    public static bool MIN_ALTITUDE_CHECK()
    {
        if(S.minAltitude < S.currentAltitude)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// Ensure min and max altitude is not exceeded.
    /// </summary>
    /// <returns>
    /// True if not exceeded, false if it is.
    /// </returns>
    public static bool IN_ALTITUDE_BOUNDS()
    {
       
        if(S.minAltitude < S.currentAltitude && S.maxAltitude > S.currentAltitude)
        {
            return true;
        }
        else
        {
            Debug.Log("GIEWIEWG" + S.minAltitude + S.maxAltitude);
            return false;
        }

    }

    /// <summary>
    /// Updates the altitude level based on the current altitude y.
    /// </summary>
    /// <param name="altitude">
    /// Current altitude y pos
    /// </param>
    void WatchLevel(float altitude)
    {
        if(currentAltitude > level3Alt)
        {
            currentLevel = AltitudeLevel.Level3;
        }
        else if(currentAltitude > level2Alt)
        {
            currentLevel = AltitudeLevel.Level2;
        } else
        {
            currentLevel = AltitudeLevel.Level1;
        }
    }

    /// <summary>
    /// Gets the current altitude level the ship is at.
    /// </summary>
    /// <returns>
    /// Current altitude level.
    /// </returns>
    static public AltitudeLevel GetAltLevel()
    {
        return S.currentLevel;
    }

    public float GetCurrentAltitude()
    {
        return currentAltitude;
    }
    public float GetMaxAltitude()
    {
        return maxAltitude;
    }

    static public float GetTopAltLevel()
    {
        return S.level3Alt;
    }
}
