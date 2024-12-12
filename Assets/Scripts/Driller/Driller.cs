using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Wwise;
using UnityEngine.VFX;

public class Driller : Interactable
{
    [Header("Spawn Material")]
    [Tooltip("The material prefab")]
    public GameObject materialPrefab;

    private bool isDrilling = false;
    private float drillingTime = 0f;
    [Tooltip("Drilling period")]
    public float spawnInterval = 5f;
    public Image countdownImage;
    private string startText;

    //Ethan's Changes
    private IEnumerator drillingRoutine;
    [SerializeField] private Vector2 drillTimeMinMax;
    [SerializeField] private float itemInterval;
    [SerializeField] private float coalChance;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject showAsteroid;

    [Header("Sound")]
    [SerializeField] private AK.Wwise.Event startDrill;
    [SerializeField] private AK.Wwise.Event stopDrill;

    [Header("VFX")]
    [SerializeField] private VisualEffect drillSparks;

    /*
    private void Update()
    {

        // If sticking, update the timer
        if (isDrilling)
        {
            drillingTime += Time.deltaTime;
            if (countdownImage != null)
            {
                countdownImage.fillAmount = drillingTime / spawnInterval;
            }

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
        PlayerMovement.PLAYER_MOVEMENT.heldItem.DestroyItem();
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
        if (countdownImage != null)
        {
            countdownImage.fillAmount = 0; // Reset fill amount
        }
        interactionPrompt = startText;
        Debug.Log("Player has exited the stick status.");
        PlayerMovement.PLAYER_MOVEMENT.ShowPromptText();
    }
    */

    private void Awake()
    {
        showAsteroid.SetActive(false);
        drillSparks.Stop();
    }

    public override void SimpleInteract()
    {
        base.SimpleInteract();
        StartDrilling();
    }

    public override bool CanInteractCheck()
    {
        if(drillingRoutine != null)
        {
            return false;
        }
        else
        {
            return base.CanInteractCheck();
        }
    }

    /*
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
    */

    private void StartDrilling()
    {
        if (drillingRoutine == null)
        {
            float drillTime = Random.Range(drillTimeMinMax.x, drillTimeMinMax.y);
            drillingRoutine = DrillObjectRoutine(drillTime);
            StartCoroutine(drillingRoutine);
            showAsteroid.SetActive(true);
            startDrill.Post(this.gameObject);
            drillSparks.Play();
            PlayerMovement.PLAYER_MOVEMENT.RemovePlayerHeldItem();
        }
        else
        {
            Debug.LogWarning("Player managed to start drilling an asteroid while it was already going. Ooops.");
        }
    }

    private void StopDrilling()
    {
        showAsteroid.SetActive(false);
        stopDrill.Post(this.gameObject);
        drillSparks.Stop();
    }

    private IEnumerator DrillObjectRoutine(float timeToDrill)
    {
        float timer = 0;
        float itemTimer = 0;
        bool drilling = true;
        while (drilling)
        {
            yield return null;
            timer = timer + Time.deltaTime;
            itemTimer = itemTimer + Time.deltaTime;

            if(itemTimer >= itemInterval)
            {
                itemTimer = 0;
                SpawnItem();
            }
            if(timer >= timeToDrill)
            {
                drilling = false;
                SpawnItem();
            }
        }
        drillingRoutine = null;
        StopDrilling();
    }

    private void SpawnItem()
    {
        bool metal = Random.Range(0f, 1f) >= coalChance ? true : false;
        if (metal)
        {
            InventoryManager.INVENTORY_MANAGER.CreateItem(InventoryManager.eItemType.metal, spawnPoint.position);
        }
        else
        {
            InventoryManager.INVENTORY_MANAGER.CreateItem(InventoryManager.eItemType.coal, spawnPoint.position);
        }
    }
}
