using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum RoomType
{
    Control,
    Drill,
    Craft
}

[Serializable]
public class Room
{
    public RoomType room;
    public float health;
    [Header("Room takes % less damage. 0.1 = 10%")]
    public float resistance;
    
    private GameObject roomOb;

    public void DeductHealth(float deduction)
    {
        health -= deduction - (deduction * resistance);

        if(health < 0)
        {

        }
    }

    void DestroyRoom()
    {
        roomOb.SetActive(false);
    }
    public void SetRoom()
    {

    }
}

public class BalloonHealth : MonoBehaviour
{
    /// Editor accessible list for setting rooms & their respective health.
    [SerializeField]
    List<Room> roomHealthList = new List<Room>();

    /// Hpw many seconds pass until next damage tick.
    [Header("Time between applying damage tick")]
    [SerializeField] 
    float timeBetweenDmg = 0f;
    /// Recording how much time has passed since last damage tick.
    float timeElapsed = 0f;

    [SerializeField] 
    private float[] damageAtLevelArr = new float[3];

    Dictionary<AltitudeLevel, float> LevelDamageDict = new Dictionary<AltitudeLevel, float>();

    void Awake()
    {   
        // Create dict that stores damage at each level.
        for(int i = 0; i < damageAtLevelArr.Length; i++)
        {
            AltitudeLevel level = (AltitudeLevel)i;
            LevelDamageDict[level] = damageAtLevelArr[i]; 
        }
        

    }

    /// <summary>
    /// Apply a health deduction to all rooms.
    /// </summary>
    /// <param name="deduction"></param>
    public void DeductAll(float deduction)
    {
        foreach(Room rm in roomHealthList)
        {
            rm.DeductHealth(deduction);
        }
    }

    // Update is called once per frame
    void Update()
    {
        timeElapsed += Time.deltaTime;

        if(timeElapsed > timeBetweenDmg)
        {
            DeductAll(LevelDamageDict[Altitude.GetAltLevel()]);
            timeElapsed = 0f;
        }


    }
}
