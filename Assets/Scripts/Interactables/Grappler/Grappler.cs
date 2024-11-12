using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grappler : Interactable
{
    [SerializeField] private GameObject grapplerHook;
    [SerializeField] private GameObject cursor;
    [SerializeField] private float hookCooldown;
    [SerializeField] private Transform hookOrigin;
    [SerializeField] private float hookRange;
    [SerializeField] private float hookSpeed;

    private IEnumerator shootHookRoutine;

    public override void PlayerStartInteraction()
    {
        base.PlayerStartInteraction();
    }

    public override void PlayerEndInteraction()
    {
        base.PlayerEndInteraction();
    }

    public override void ReceiveCursorDeltaInformation(Vector2 playerInput)
    {
        Vector3 delta = playerInput * cursorSpeed * Time.deltaTime;


        cursor.transform.position = cursor.transform.position + delta;
    }

    public override void RecieveSelectInformation(bool playerInput)
    {
        base.RecieveSelectInformation(playerInput);
    }

    private void ShootHook()
    {
        if(shootHookRoutine == null)
        {
            shootHookRoutine = ShootHookRoutine();
            StartCoroutine(shootHookRoutine);
        }
    }

    private IEnumerator ShootHookRoutine()
    {
        Vector3 dir = cursor.transform.position - hookOrigin.position;
        dir.z = 0;
        dir.Normalize();

        grapplerHook.transform.forward = dir;

        bool shooting = true;
        while (shooting)
        {
            grapplerHook.transform.position = grapplerHook.transform.position + dir * hookSpeed;
            yield return null;
        }
    }
}
