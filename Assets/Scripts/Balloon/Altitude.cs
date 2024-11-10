using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Altitude : MonoBehaviour
{
    private static Altitude S;

    /// Current altitude of the balloon
    float currentAltitude;
    [Header("Adjust the max altitude able to be reached.")]
    public float maxAltitude;

    [Header("Adjust the min altitude able to be reached.")]
    public float minAltitude;

    /// Balloon transform.
    Transform balloonTrans;
    /// Balloon rigidbody. Used to make balloon fly.
    Rigidbody balloonRigid;
    /// Player rigidbody. Keep player moving with balloon.
    Rigidbody playerRigid;
    /// Dial text to display altitude
    TMP_Text dialText;


    // Start is called before the first frame update
    void Start()
    {
        S = this;
        balloonTrans = transform.parent.transform.parent;
        balloonRigid = balloonTrans.GetComponent<Rigidbody>();
        playerRigid = PlayerMovement.GetPlayerRigid();
        dialText = GetComponentInChildren<TMP_Text>();
        Debug.Log(dialText.gameObject.name);
        INCREASE_ALTITUDE(20f);
        
    }

    void Update()
    {
        int displayInt = (int)balloonTrans.position.y;
        dialText.text = displayInt.ToString();
    }

    public static void INCREASE_ALTITUDE(float increase)
    {
        S.balloonRigid.AddForce(Vector3.up * increase, ForceMode.Acceleration);
        //S.playerRigid.AddForce(Vector3.up * increase, ForceMode.Acceleration);
    }

    public static void DECREASE_ALTITUDE(float decrease)
    {
        Vector3 currVelocity  = S.balloonRigid.velocity;
        currVelocity.y -= decrease;
        S.balloonRigid.velocity = currVelocity;
    }
}
