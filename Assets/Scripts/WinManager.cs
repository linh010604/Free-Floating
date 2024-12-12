using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Wwise;

public class WinManager : MonoBehaviour
{
    public static WinManager WIN_MANAGER;
    // Start is called before the first frame update
    private bool hasDish;
    private bool hasHousing;
    private bool hasThruster;

    [SerializeField] private GameObject dishObject;
    [SerializeField] private GameObject housingObject;
    [SerializeField] private GameObject thrusterObject;

    public UnityEvent winGameEvent;

    [Header("Ambient")]
    [SerializeField] private AK.Wwise.Event windStartEvent;
    void Awake()
    {
        if(WIN_MANAGER == null)
        {
            WIN_MANAGER = this;
        }
        else
        {
            Debug.LogWarning("There are two winmanagers. Ignoring this one!");
        }

        dishObject.SetActive(false);
        housingObject.SetActive(false);
        thrusterObject.SetActive(false);
    }

    private void Start()
    {
        windStartEvent.Post(this.gameObject);
    }

    public void BuildDish()
    {
        dishObject.SetActive(true);
        hasDish = true;
    }

    public void BuildHousing()
    {
        housingObject.SetActive(true);
        hasHousing = true;
    }

    public void BuildThruster()
    {
        thrusterObject.SetActive(true);
        hasThruster = true;
    }

    public bool CheckWin()
    {
        if(hasDish || hasHousing || hasThruster)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void WinGame()
    {
        Debug.Log("You win :)");
        winGameEvent.Invoke();
    }
}
