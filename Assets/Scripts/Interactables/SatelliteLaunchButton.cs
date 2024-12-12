using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SatelliteLaunchButton : Interactable
{
    public UnityEvent satelliteLaunchEvent;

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
