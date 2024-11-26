using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildPointCounter : MonoBehaviour
{
    [SerializeField] private int buildCounter = 0;
    [SerializeField] private List<GameObject> objectCreate;
    [SerializeField] private List<GameObject> objectDestroy;


    private void Update()
    {
        if (buildCounter == 2) 
        {
            foreach (GameObject obj in objectCreate)
            {
                obj.SetActive(true);
            }
            foreach (GameObject obj in objectDestroy)
            {
                obj.SetActive(false);
            }
        }
    }
    public void UpdateCounter()
    {
        buildCounter++;
    }


}
