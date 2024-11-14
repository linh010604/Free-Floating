using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ControlPanel : Interactable
{
    [Header("Components")]
    [SerializeField] private GameObject verticalHandle;
    [SerializeField] private GameObject horizontalHandle;
    [SerializeField] private GameObject fullPanel;

    [Header("Cursor")]
    [SerializeField] private GameObject cursor;
    [SerializeField] private Transform cursorDefaultPos;

    [Header("Positions")]
    [SerializeField] private List<Transform> vertPositions;
    [SerializeField] private List<Transform> horizPositions;

    private int vertPos = 2;
    private int horizPos = 2;

    private IEnumerator holdingHandleRoutine;

    protected override void Awake()
    {
        base.Awake();
        fullPanel.SetActive(false);
    }

    public override void PlayerStartInteraction()
    {
        base.PlayerStartInteraction();
        fullPanel.SetActive(true);
        Cursor.visible = true;
    }

    public override void PlayerEndInteraction()
    {
        base.PlayerEndInteraction();
        cursor.transform.position = cursorDefaultPos.position;
        fullPanel.SetActive(false);
        Cursor.visible = false;
    }

    public override void ReceiveCursorDeltaInformation(Vector2 playerInput)
    {
        base.ReceiveCursorDeltaInformation(playerInput);
    }

    public override void RecieveSelectHeldInformation(bool playerInput)
    {
        base.RecieveSelectHeldInformation(playerInput);
    }

    public override void RecieveSelectInformation(bool playerInput)
    {
        base.RecieveSelectInformation(playerInput);
        if (playerInput)
        {
            CheckInteractingHandle();
        }
    }

    private IEnumerator HoldingHandle(bool horizontal)
    {
        yield return null;
    }

    private void CheckInteractingHandle()
    {
        
    }
}
