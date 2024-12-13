using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

public enum RoomType
{
    Control,
    Drill,
    Craft,
    Satellite
}

[Serializable]
public class Room
{
    [ReadOnly]
    public RoomType room;
    public float maxHealth;
    public float health;
    [Header("Room takes % less damage. 0.1 = 10%")]
    public float resistance;

    public BuildPoint roomBuildPt;
    public BuildPoint satelliteOnly;


    // Constructor for explicity setting room.
    public Room(RoomType setRoom)
    {
        room = setRoom;
    }

    public void DeductHealth(float deduction)
    {
        health -= deduction - (deduction * resistance);

        if(health < 0)
        {
            DestroyRoom();
        }
    }

    public void IncreaseHealth(float increase)
    {
        if(health + increase <= maxHealth)
        {
            health += increase;
        } else
        {
            health = maxHealth;
        }
    }

    void DestroyRoom()
    {
        roomBuildPt.buildDeleted.Invoke();
    }
    public void SetRoom(RoomType roomType)
    {
        room = roomType;
    }
}


public class BalloonHealth : MonoBehaviour
{
    /// Editor accessible list for setting the attributes associated with each room.
    /// Defaults to match the RoomType enum order.
    [SerializeField]
    Room[] roomHealthList = new Room[] {
        new Room((RoomType)0),
        new Room((RoomType)1),
        new Room((RoomType)2),
        new Room((RoomType)3),
     } ;

    /// Hpw many seconds pass until next damage tick.
    [Header("Time between applying damage tick")]
    [SerializeField] 
    float timeBetweenDmg = 0f;
    /// Recording how much time has passed since last damage tick.
    float timeElapsed = 0f;

    /// Array holding the damage at each altitude level.
    [Header("Damage at each altitude level")]
    [SerializeField] 
    float[] damageAtLevelArr = new float[4];

    /// Array holding each room. Indicies MUST correspond to RoomType enum.
    [SerializeField]
    GameObject[] rooms = new GameObject[4];

    Dictionary<AltitudeLevel, float> LevelDamageDict = new Dictionary<AltitudeLevel, float>();

    void Awake()
    {   
        // Create dict that stores damage at each level and sets room objects to their own
        // room class.
        for(int i = 0; i < damageAtLevelArr.Length; i++)
        {
            AltitudeLevel level = (AltitudeLevel)i;
            LevelDamageDict[level] = damageAtLevelArr[i]; 
            RoomType rm = (RoomType)i;
            roomHealthList[i].SetRoom(rm);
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

    /// <summary>
    /// Attached to "build point" unity event to initiate a repair on a
    /// given room type.
    /// </summary>
    /// <param name="roomTypeIndex">
    /// Index of room type to repair.
    /// </param>
    public void Repair(int roomTypeIndex)
    {
        RoomType roomType = (RoomType)roomTypeIndex;

        switch(roomType)
        {
            case RoomType.Control:
                roomHealthList[roomTypeIndex].IncreaseHealth(25);
                break;
            case RoomType.Drill:
                roomHealthList[roomTypeIndex].IncreaseHealth(25);
                break;
            case RoomType.Craft:
                roomHealthList[roomTypeIndex].IncreaseHealth(25);
                break;
            case RoomType.Satellite:
                roomHealthList[roomTypeIndex].IncreaseHealth(25);
                break;
            default:
                return;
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
