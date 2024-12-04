using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;


/// <summary>
/// Gonna need a deativate when lever not being pulled etc
/// </summary>
public class GearSystem : MonoBehaviour
{
    [SerializeField]
    float sourceRotSpeed = 0;
    [SerializeField] 
    List<Transform> circles = new List<Transform>();

    /// <summary>
    /// Gear singly linked list
    /// </summary>
    SLLgears gearSLL;

    void Awake()
    {
        gearSLL = new SLLgears(sourceRotSpeed);
        foreach(Transform transform in circles)
        {
            gearSLL.AddGear(transform.GetComponentInChildren<SpriteRenderer>());
        }

        //gearSLL.EnableGears(true);
    }

    /// <summary>
    /// Activate/deactivate all gears in the SLL.
    /// </summary>
    /// <param name="enable">
    /// True to activate all gears, false to deactivate.
    /// </param>
    public void EnableSystem(bool enable)
    {
        if(enable)
        {
            gearSLL.EnableGears(true);
        } else
        {
            gearSLL.EnableGears(false);
        }
    }


    private class GearNode : MonoBehaviour
    {
        public float circumference;
        /// <summary>
        /// Determined by this gears circ and the one before it.
        /// </summary>
        public float ratio; 
        public float speed;
        public Transform rot;
        public GearNode nextGear;

        public void Init(SpriteRenderer data, float prevCirc = 0.1f, float prevSpeed = 0, GearNode next = null)
        {
            enabled = false;
            circumference = Mathf.Max(data.bounds.size.x, data.bounds.size.y) * Mathf.PI;
            float prevAdd = 0;
            float currAdd = 0;
            // Increase ratios. ex make 10:1 into 12:1 1:10 to 1:12 for more noticeable speed differences.
            if(prevCirc > circumference)
            {
                prevAdd += 2;
            }
            else if(prevCirc < circumference)
            {
                currAdd =+ 2;
            }
            
            ratio = (prevCirc + prevAdd) / (circumference + currAdd);

            prevSpeed *= -1; // reverese rotation
            speed = prevSpeed * ratio;
            Debug.Log(circumference + " ratio:" + ratio );
            rot = data.transform.parent;
            nextGear = next;
        }

        public void Activate()
        {
            enabled = true;
        }

        public void Deactivate()
        {
            enabled = false;
        }

        void Update()
        {
            rot.Rotate(0, Time.deltaTime * (speed), 0);
        }
    }

    /// <summary>
    /// Singly linked list of gear nodes.
    /// </summary>
    private class SLLgears
    {
        GearNode head;
        GearNode tail;
        float sourceSpeed;
        int length;

        public SLLgears(float source)
        {
            head = null;
            tail = null;
            length = 0;
            sourceSpeed = source;
        }


        /// <summary>
        /// Adds a gear to the end of the SLL.
        /// Head is a special case where its speed is manually set as the
        /// source speed in inspector.
        /// </summary>
        /// <param name="data">
        /// Sprite renderer of circle used to calculate circumference.
        /// </param>
        public void AddGear(SpriteRenderer data)
        {
            
            if(head == null)
            {
                GearNode sourceGear = data.AddComponent<GearNode>();
                sourceGear.Init(data);
                sourceGear.speed = sourceSpeed;
                head = sourceGear;
                tail = head;
                length += 1;
                return;
            }
            
            GearNode newGear = data.AddComponent<GearNode>();
            newGear.Init(data, tail.circumference, tail.speed);
            tail.nextGear = newGear;
            tail = newGear;
            length += 1;
            Debug.Log(length);
        }
        
        /// <summary>
        /// Visit each gear node and active its update function
        /// to begin rotation.
        /// </summary>
        public void EnableGears(bool enable)
        {
            GearNode currGear = head;
            while(currGear != null)
            {
                if(enable)
                {
                    currGear.Activate();
                } else
                {
                    currGear.Deactivate();
                }
                currGear = currGear.nextGear;
            }
        }

    }

}
