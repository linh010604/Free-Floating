using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Driller : Interactable
{
    [Header("Spawn Material")]
    [Tooltip("The material prefab")]
    public GameObject materialPrefab;
    [Tooltip("Spawning location")]
    public Transform spawnPoint;

    private bool isDrilling = false;
    private float drillingTime = 0f;
    [Tooltip("Drilling period")]
    public float spawnInterval = 5f;
    private string startText;

    private void Update()
    {

        // If sticking, update the timer
        if (isDrilling)
        {
            drillingTime += Time.deltaTime;

            // Check if it's time to spawn a small block
            if (drillingTime >= spawnInterval)
            {
                SpawnSmallBlock();
                drillingTime = 0f; // Reset the timer
                PlayerMovement.PLAYER_MOVEMENT.ForceStopInteract();
            }
        }
    }

    //called when the player starts interacting with this object
    public override void PlayerStartInteraction()
    {
        PlayerMovement.PLAYER_MOVEMENT.HidePromptText();
        startText = interactionPrompt;
        interactionPrompt = stopInteractionPrompt;
        PlayerMovement.PLAYER_MOVEMENT.ShowTextForEndInteract(stopInteractionPrompt);
        isDrilling = true;
        drillingTime = 0f; // Reset the timer
        Debug.Log("Player is now sticking to the block.");
        // Optional: Disable player movement
    }


    //called when the player stops interacting with this object
    public override void PlayerEndInteraction()
    {
        isDrilling = false;
        drillingTime = 0f; // Reset the timer
        interactionPrompt = startText;
        Debug.Log("Player has exited the stick status.");
        PlayerMovement.PLAYER_MOVEMENT.ShowPromptText();
    }

    void SpawnSmallBlock()
    {
        if (materialPrefab != null && spawnPoint != null)
        {
            Instantiate(materialPrefab, spawnPoint.position, Quaternion.identity);
            Debug.Log("New material spawned.");
        }
        else
        {
            Debug.LogWarning("materialPrefab or SpawnPoint is not set.");
        }
    }

}
