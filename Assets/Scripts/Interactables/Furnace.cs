using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
using UnityEngine.Events;

public class Furnace : Interactable
{
    //[SerializeField] private GameObject coalPrefab;

    public UnityEvent addFuel;
    [Header("Animations")]
    [SerializeField] private Animator furnaceAnim;
    [SerializeField] private Transform playerTrans;
    [SerializeField] private float openDistance;
    private bool open = false;

    private void Update()
    {
        if(Vector3.Distance(this.transform.position, playerTrans.position) < openDistance && open == false)
        {
            furnaceAnim.SetBool("Open", true);
            open = true;
        }

        if(Vector3.Distance(this.transform.position, playerTrans.position) >= openDistance && open == true)
        {
            furnaceAnim.SetBool("Open", false);
            open = false;
        }
    }

    public override void SimpleInteract()
    {
        base.SimpleInteract();
        PlayerMovement.PLAYER_MOVEMENT.heldItem.DestroyItem();
        AddFuel();
    }

    [Button]
    private void AddFuel()
    {
        addFuel.Invoke();
    }
}
