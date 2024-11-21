using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Class which manages the game
/// </summary>
public class GameManager : MonoBehaviour
{
    // The script that manages all others
    public static GameManager instance = null;

    [Tooltip("The player gameobject")]
    public GameObject player = null;

    // The highest altitudeobtained by this player
    [Header("HighAltitude")]
    [Tooltip("The highest altitude acheived on this device")]
    public float highAltitude = 0;

    [Header("Player Prefs Settings")]
    public bool resetPlayerPrefsSettings = false;

    // The highest altitudeobtained by this player
    [Header("Altitude")]
    [Tooltip("The current altitude of the balloon")]
    public Altitude altitude;

    /// <summary>
    /// Description:
    /// When this component is first added or activated, setup the global reference
    /// Inputs: N/A
    /// Outputs: N/A
    /// </summary>
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        // if player not set, then see if we can find it in the seen based on the PlayerController
        if (player == null)
        {
            PlayerMovement PlayerController = FindObjectOfType<PlayerMovement>();
            if (PlayerController != null)
            {
                player = PlayerController.gameObject;
            }
        }

    }

    /// <summary>
    /// Description:
    /// Less urgent startup behaviors, like loading highscores
    /// Inputs: N/A
    /// Outputs: N/A
    /// </summary>
    private void Start()
    {

        if (PlayerPrefs.HasKey("highaltitude"))
        {
            highAltitude = PlayerPrefs.GetInt("highaltitude");
        }

        // Make sure the player's rigidbody does not use gravity
        if (player != null && player.GetComponent<Rigidbody>() != null)
        {
            player.GetComponent<Rigidbody>().useGravity = false;
        }
    }

    /// <summary>
    /// Description:
    /// Standard Unity function called once per frame
    /// Inputs:
    /// none
    /// Retuns:
    /// void
    /// </summary>
    private void Update()
    {
        UpdateUIElements();
    }

    /// <summary>
    /// Description:
    /// Standard Unity function that gets called when the application (or playmode) ends
    /// Input:
    /// none
    /// Return:
    /// void (no return)
    /// </summary>
    private void OnApplicationQuit()
    {
        SaveHighScore();
    }

    /// <summary>
    /// Description:
    /// Sends out a message to UI elements to update
    /// Input: N/A
    /// Returns: N/A
    /// </summary>
    public static void UpdateUIElements()
    {
        if (instance != null && UIManager.instance != null)
        {
            UIManager.instance.UpdateUI();
        }
    }


    [Header("Game Over Settings:")]
    [Tooltip("The index in the UI manager of the game over page")]
    public int gameOverPageIndex = 0;
    [Tooltip("The game over effect to create when the game is lost")]
    public GameObject gameOverEffect;

    // Whether or not the game is over
    [HideInInspector]
    public bool gameIsOver = false;

    /// <summary>
    /// Description:
    /// Displays game over screen
    /// Inputs:
    /// none
    /// Returns:
    /// void (no return)
    /// </summary>
    public void GameOver()
    {
        gameIsOver = true;
        if (gameOverEffect != null)
        {
            Instantiate(gameOverEffect, transform.position, transform.rotation, null);
        }
        if (UIManager.instance != null)
        {
            // pause the game without brining up the pause screen
            Time.timeScale = 0;
            CursorManager.instance.ChangeCursorMode(CursorManager.CursorState.Menu);
            UIManager.instance.allowPause = false;
            UIManager.instance.GoToPage(gameOverPageIndex);
        }
    }

    /// <summary>
    /// Description:
    /// Saves the player's highscore
    /// Input: N/A
    /// Returns: N/A
    /// </summary>
    public static void SaveHighScore()
    {
        if (instance.altitude && instance.altitude.currentAltitude > instance.highAltitude)
        {
            PlayerPrefs.SetFloat("highaltitude", instance.highAltitude);
            instance.highAltitude = instance.altitude.currentAltitude;
        }
        UpdateUIElements();
    }

    /// <summary>
    /// Description:
    /// Resets the high score in player preferences
    /// Inputs: N/A
    /// Returns: N/A
    /// </summary>
    public static void ResetHighScore()
    {
        PlayerPrefs.SetInt("highaltitude", 0);
        if (instance != null)
        {
            instance.highAltitude = 0;
        }
        UpdateUIElements();
    }


}
