using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestInteractable : Interactable
{
    [SerializeField] private MeshRenderer myRenderer;
    [SerializeField] private Color activeColor;
    [SerializeField] private Color inactiveColor;
    [SerializeField] private GameObject doodad;

    private void Awake()
    {
        myRenderer.material.color = inactiveColor;
        MeshRenderer doodadRenderer = doodad.GetComponent<MeshRenderer>();
        doodadRenderer.material.color = activeColor;
        doodad.SetActive(false);
    }

    public override void PlayerStartInteraction()
    {
        myRenderer.material.color = activeColor;
        doodad.SetActive(true);
    }

    public override void PlayerEndInteraction()
    {
        myRenderer.material.color = inactiveColor;
        doodad.SetActive(false);
    }

    public override void ReceiveMousePosInformation(Vector2 playerInput)
    {
        Vector3 pos = PlayerMovement.PLAYER_MOVEMENT.mainCamera.ScreenToWorldPoint(playerInput, 0);
        SetDoodadPosition(pos);
    }

    private void SetDoodadPosition(Vector3 position)
    {
        doodad.transform.position = position;
    }
}
