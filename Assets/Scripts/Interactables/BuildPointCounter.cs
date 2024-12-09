using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildPointCounter : MonoBehaviour
{
    [SerializeField] private int buildCounter = 0;
    [SerializeField] private List<GameObject> room;
    [SerializeField] private List<GameObject> buildPoint;

    private void ActivateRoom()
    {
        int index = buildCounter - 1;
        if (buildCounter == 3)
        {
            /// Creation of room
            room[index].SetActive(true);

            ///Deactivation of the 2 build points
            if (buildPoint[index].activeSelf)
            {
                buildPoint[index].SetActive(false);
            }
            else
            {
                buildPoint[index + 1].SetActive(false);
            }
            
        }
        else if (buildCounter == 2)
        {
            room[index].SetActive(true);

            buildPoint[index].SetActive(true);
            buildPoint[index+1].SetActive(true);
        }
        else if (buildCounter == 1)
        {
            room[index].SetActive(true);
            
            buildPoint[index + 1].SetActive(true);
        }
    }
    private void DeactivateRoom()
    {
        room[buildCounter].SetActive(false);
        buildPoint[buildCounter].SetActive(true);
        
    }
    public void AddCounter()
    {
        buildCounter++;
        ActivateRoom();
    }
    public void RemoveCounter()
    {
        buildCounter--;
        DeactivateRoom();
    }





}
