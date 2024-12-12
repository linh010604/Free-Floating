using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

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

    public void BuildDish()
    {
        dishObject.SetActive(true);
        hasDish = true;
        CheckWin();
    }

    public void BuildHousing()
    {
        housingObject.SetActive(true);
        hasHousing = true;
        CheckWin();
    }

    public void BuildThruster()
    {
        thrusterObject.SetActive(true);
        hasThruster = true;
        CheckWin();
    }

    private void CheckWin()
    {
        if(hasDish || hasHousing || hasThruster)
        {
            WinGame();
        }
    }

    private void WinGame()
    {
        Debug.Log("You win :)");
        winGameEvent.Invoke();
    }
}
