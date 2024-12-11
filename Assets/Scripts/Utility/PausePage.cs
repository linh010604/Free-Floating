using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PausePage : UIPage
{
    public RectTransform pausePanel; // Assign your panel here in the Inspector
    public float slideSpeed = 500000000f;  // Speed of sliding animation
    private Vector2 offScreenPosition;
    private Vector2 onScreenPosition;

    void Start()
    {
        // Set the positions for off-screen and on-screen
        onScreenPosition = pausePanel.position;
        offScreenPosition = new Vector2(pausePanel.position.x, Screen.height+300);

        // Initialize the panel off-screen
        pausePanel.position = offScreenPosition;
    }

    public override void TogglePauseMenu(bool isPaused)
    {
        
        // Slide the panel on-screen or off-screen
        if (isPaused)
        {
            pausePanel.position = onScreenPosition;
            StartCoroutine(UnPausePanel(pausePanel, offScreenPosition));
        }
        else
        {
            pausePanel.position = offScreenPosition;
            StartCoroutine(PausePanel(pausePanel, onScreenPosition));
        }
    }

    System.Collections.IEnumerator PausePanel(RectTransform panel, Vector2 targetPosition)
    {
        while (panel.position.y > targetPosition.y)
        {
            
            panel.position = new Vector2(panel.position.x, panel.position.y - (offScreenPosition.y - onScreenPosition.y) / slideSpeed);
            yield return null;
        }
        //yield return null;
        panel.position = targetPosition; // Ensure final position
    }

    System.Collections.IEnumerator UnPausePanel(RectTransform panel, Vector2 targetPosition)
    {
        while (panel.position.y < targetPosition.y)
        {
            panel.position = new Vector2(panel.position.x, panel.position.y + (offScreenPosition.y - onScreenPosition.y) / slideSpeed );
            yield return null;
        }

        panel.position = targetPosition; // Ensure final position
    }
}
