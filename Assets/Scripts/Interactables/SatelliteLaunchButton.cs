using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SatelliteLaunchButton : Interactable
{
    public UnityEvent satelliteLaunchEvent;

    [SerializeField] private Color offColor;
    [SerializeField] private Color onColor;
    [SerializeField] private MeshRenderer buttonRenderer;
    private bool buttonOn = false;

    protected override void Awake()
    {
        base.Awake();
        buttonRenderer.material.color = offColor;
    }


    private void Update()
    {
        if (WinManager.WIN_MANAGER.CheckWin() && buttonOn == false)
        {
            buttonRenderer.material.color = onColor;
        }
    }

    public override void SimpleInteract()
    {
        base.SimpleInteract();
        satelliteLaunchEvent.Invoke();
    }

    public override bool CanInteractCheck()
    {
        if(WinManager.WIN_MANAGER.CheckWin() == false)
        {
            return false;
        }
        else
        {
            return base.CanInteractCheck();
        }
    }


}
