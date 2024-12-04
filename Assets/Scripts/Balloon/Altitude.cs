using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class Altitude : MonoBehaviour
{
    private static Altitude S;

    /// Current altitude of the balloon
    public float currentAltitude;

    [Header("Adjust the max altitude able to be reached.")]
    [SerializeField] float maxAltitude;

    [Header("Adjust the min altitude able to be reached.")]
    [SerializeField] float minAltitude;

    /// Balloon transform.
    Transform balloonTrans;
    /// Balloon rigidbody. Used to make balloon fly.
    Rigidbody balloonRigid;
    /// Player rigidbody. Keep player moving with balloon.
    Rigidbody playerRigid;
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

    void Update()
    {
        currentAltitude = balloonTrans.position.y;
        int displayInt = (int)currentAltitude;
        dialText.text = displayInt.ToString();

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

    public float GetCurrentAltitude()
    {
        return currentAltitude;
    }
    public float GetMaxAltitude()
    {
        return maxAltitude;
    }
}
