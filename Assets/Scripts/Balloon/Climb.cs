using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Climb : MonoBehaviour
{
    private static Climb S;

    /// Balloon rigidbody. Used to make balloon fly.
    Rigidbody balloonRigid;
    /// Player rigidbody. Keep player moving with balloon. Not in use atm.
    Rigidbody playerRigid;

    /// Current climb speed
    [Header("Current speed of balloon climb")]
    [SerializeField] float currentSpeed;

    [Header("Max climb speed")]
    [SerializeField] float maxSpeed = 10f;

    [Header("Min climb speed")]
    [SerializeField] float minSpeed = 5f;

    [Header("Fall speed")]
    [SerializeField] float fallSpeed = -5f;

    /// Starting climb for resets
    float startClimb;

    /// <summary>
    /// Text displaying balloon speed.
    /// </summary>
    TMP_Text speedTxt;

    /// Slider displaying balloon speed
    Slider speedSlid;
    

    // Start is called before the first frame update
    void Start()
    {
        S = this;
        startClimb = currentSpeed;
        balloonRigid = transform.parent.transform.parent.GetComponent<Rigidbody>();
        playerRigid = PlayerMovement.GetPlayerRigid();
        speedTxt = GetComponentInChildren<TMP_Text>();
        speedSlid = GetComponentInChildren<Slider>();
        speedSlid.maxValue = maxSpeed / 2; // BC MAX SPEED AT HALF PRESSURE METER
        
        //IncreaseClimb(currentSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        if(currentSpeed <= 0)
        {
            //speedTxt.text = "0";
            speedSlid.value = 0;
        } else
        {
           // speedTxt.text = currentSpeed.ToString("F1");
            speedSlid.value = currentSpeed;
        }


        
    }

    /// <summary>
    /// Increase the climb speed of balloon.
    /// </summary>
    /// <param name="increase">
    /// Increase amount to be added to current speed.
    /// </param>
    public static void IncreaseClimb(float increase)
    {
        if(Altitude.IN_ALTITUDE_BOUNDS() && (S.currentSpeed + increase) <= S.maxSpeed)
        {
            S.currentSpeed += increase;
            S.balloonRigid.AddForce(Vector3.up * S.currentSpeed, ForceMode.Acceleration);
            //S.playerRigid.AddForce(Vector3.up * increase, ForceMode.Acceleration);
        }
    }

    /// <summary>
    /// Decrease the climb speed of balloon.
    /// </summary>
    /// <param name="decrease">
    /// Decrease amount to be subtracted from current speed.
    /// </param>
    public static void DecreaseClimb(float decrease)
    {
        if(Altitude.IN_ALTITUDE_BOUNDS() && (S.currentSpeed - decrease) >= S.minSpeed)
        {
            S.currentSpeed -= decrease;
            S.balloonRigid.AddForce(Vector3.down * S.currentSpeed, ForceMode.Acceleration);
        }
    }

    /// <summary>
    /// Get current climb speed of balloon.
    /// </summary>
    /// <returns>
    /// Current climb speed.
    /// </returns>
    public static float GetClimb()
    {
        return S.currentSpeed;
    }

    public static float GetMaxClimb()
    {
        return S.maxSpeed;
    }

    public static float GetMinClimb()
    {
        return S.minSpeed;
    }



    public static void SetClimb(float speed)
    {
        S.currentSpeed = speed;
        float velocity = speed / 25f; // Convert speed to velocity.
        //Debug.Log("NEW VEL IS" + velocity);

        Vector3 balloonVelocity = S.balloonRigid.velocity;
        balloonVelocity.y = velocity;
        S.balloonRigid.velocity = balloonVelocity;
    }


    /// <summary>
    /// Get the climb speed the balloon begins with.
    /// </summary>
    /// <returns>
    /// Starting climb
    /// </returns>
    public static float GetStartClimb()
    {
        return S.startClimb;
    }

    public static float GetFallSpeed()
    {
        return S.fallSpeed;
    }




}
