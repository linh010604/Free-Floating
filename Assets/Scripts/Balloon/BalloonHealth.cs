using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    public RoomType room;
    public float maxHealth;
    public float health;
    [Header("Room takes % less damage. 0.1 = 10%")]
    public float resistance;

    Slider slid;
    public BuildPoint roomBuildPt;
    public BuildPoint SATELITE_ONLY;

    RepairPoint repairPoint;


    // Constructor for explicity setting room.
    public Room(RoomType setRoom)
    {
        room = setRoom;
    }

    public void DeductHealth(float deduction)
    {
        if(health - (deduction - (deduction * resistance)) > 0)
        {
        health -= (deduction - (deduction * resistance));
        }

        else
        {
            DestroyRoom();
        }
    }

    public void IncreaseHealth(float increase)
    {
        // if room was prev destroyed
        if(health <= 0)
        {
            roomBuildPt.gameObject.SetActive(true);
        }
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
        // All rooms except that with build point as null, i.e. the control room,
        // call the destroy unity event on its respective build point.
        if(roomBuildPt != null)
        {
            repairPoint.gameObject.SetActive(false); // hide the repair point
            slid.transform.parent.parent.gameObject.SetActive(false); // hide the slider
            roomBuildPt.buildDeleted.Invoke();
            if(room == RoomType.Satellite)
            {
                //SATELITE_ONLY.buildDeleted.Invoke();
            }
        } else
        {
            // LOAD LOSE SCREEN
            SceneManager.LoadScene(4);
        }
        
    }
    public void FullHealth()
    {
        health = maxHealth;
        repairPoint.gameObject.SetActive(true);
        slid.transform.parent.parent.gameObject.SetActive(true); // show slider
    }
    public void SetRoom(RoomType roomType)
    {
        room = roomType;
    }
    public void SetRepairPt(RepairPoint rPoint)
    {
        repairPoint = rPoint;
    }
    public void SetSlider(Slider slider)
    {
        slid = slider;
        slid.maxValue = maxHealth;
    }

    public void UpdateSlider()
    {
        slid.value = health;
    }
    // this is a hack
    public bool IsDead()
    {
        if(health <= 0)
        {
            return true;
        }
        return false;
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
    [Header("HP restored with each repair")]
    [SerializeField]
    float repairIncrease = 5f;
    /// Recording how much time has passed since last damage tick.
    float timeElapsed = 0f;

    /// Array holding the damage at each altitude level.
    [Header("Damage at each altitude level")]
    [SerializeField] 
    float[] damageAtLevelArr = new float[3];

    /// Array holding each room. Indicies MUST correspond to RoomType enum.
    //[SerializeField]
    //GameObject[] rooms = new GameObject[4];

    Dictionary<AltitudeLevel, float> LevelDamageDict = new Dictionary<AltitudeLevel, float>();

    RepairPoint[] repairPoints = new RepairPoint[3];
    void Awake()
    {   

        // Create dict that stores damage at each level and sets room objects to their own
        // room class.
        for(int i = 0; i < roomHealthList.Length; i++)
        {
            // Set damage at each level
            if(i < 3)
            {
                AltitudeLevel level = (AltitudeLevel)i;   
                LevelDamageDict[level] = damageAtLevelArr[i]; 
            }

            //Setup the room object itself
            RoomType rm = (RoomType)i;
            roomHealthList[i].SetRoom(rm);
            // Get each rooms slider 
            Slider roomHPSlider = transform.GetChild(i).GetChild(0).GetChild(0).GetComponent<Slider>();
            roomHealthList[i].SetSlider(roomHPSlider);
            //Get each rooms repair point
            RepairPoint rp = transform.GetChild(4).GetChild(i).GetComponent<RepairPoint>();
            roomHealthList[i].SetRepairPt(rp);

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
            if(!rm.IsDead())
            {
            rm.DeductHealth(deduction);
            }
        }
    }

    /// <summary>
    /// DEAL DAMAGE ON MAX PRESSURE. CALLED BY OVERHEAT METER
    /// </summary>
    public void MaxPressureDamageToMain()
    {
        roomHealthList[((int)RoomType.Control)].DeductHealth(50);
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
                roomHealthList[roomTypeIndex].IncreaseHealth(repairIncrease);
                break;
            case RoomType.Drill:
                roomHealthList[roomTypeIndex].IncreaseHealth(repairIncrease);
                break;
            case RoomType.Craft:
                roomHealthList[roomTypeIndex].IncreaseHealth(repairIncrease);
                break;
            case RoomType.Satellite:
                roomHealthList[roomTypeIndex].IncreaseHealth(repairIncrease);
                break;
            default:
                return;
        }
    }

    public void FullRestore(int roomTypeIndex)
    {
        RoomType roomType = (RoomType)roomTypeIndex;

        switch(roomType)
        {
            case RoomType.Control:
                roomHealthList[roomTypeIndex].FullHealth();
                break;
            case RoomType.Drill:
                roomHealthList[roomTypeIndex].FullHealth();
                break;
            case RoomType.Craft:
                roomHealthList[roomTypeIndex].FullHealth();
                break;
            case RoomType.Satellite:
                roomHealthList[roomTypeIndex].FullHealth();
                break;
            default:
                return;
        }
    }

    void FixedUpdate()
    {
        foreach(Room rm in roomHealthList)
        {
            rm.UpdateSlider();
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
