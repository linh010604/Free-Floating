using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TestInteractable : Interactable
{
    [SerializeField] private MeshRenderer myRenderer;
    [SerializeField] private Color activeColor;
    [SerializeField] private Color inactiveColor;
    [SerializeField] private GameObject doodad;

    /// <summary>
    /// Event associated with this interactable
    /// </summary>
    [Header("Add functions that occur when this interactable is used")]
    [SerializeField] private UnityEvent interactionEvent; //added by Jay

    private Vector3 doodadDefaultPos;

    protected override void Awake()
    {
        base.Awake();
        doodadDefaultPos = doodad.transform.position;
        myRenderer.material.color = inactiveColor;
        MeshRenderer doodadRenderer = doodad.GetComponent<MeshRenderer>();
        doodadRenderer.material.color = activeColor;
        doodad.SetActive(false);
    }

    public override void PlayerStartInteraction()
    {
        myRenderer.material.color = activeColor;
        doodad.SetActive(true);
        interactionEvent.Invoke(); // added by jay
    }

    public override void PlayerEndInteraction()
    {
        myRenderer.material.color = inactiveColor;
        ResetDoodadPosition();
        doodad.SetActive(false);
    }

    public override void ReceiveCursorDeltaInformation(Vector2 playerInput)
    {
        Vector3 delta = playerInput * cursorSpeed * Time.deltaTime;
        

        ChangeDoodadPosition(delta);
    }

    private void ChangeDoodadPosition(Vector3 delta)
    {
        doodad.transform.position = doodad.transform.position + delta;
    }

    private void ResetDoodadPosition()
    {
        doodad.transform.position = doodadDefaultPos;
    }
}
