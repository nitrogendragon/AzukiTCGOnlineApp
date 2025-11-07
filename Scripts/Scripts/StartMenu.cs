using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using Unity.VisualScripting;
using System;

public class StartMenu : MonoBehaviour
{
    public GameObject optionsMenu;
    public GameObject StartButton;
    public GameObject SettingsButton;
    
    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void DeckBuilder()
    {
        SceneManager.LoadScene("DeckBuilderScene");
    }

    public void OpenSettings()
    {
        optionsMenu.SetActive(true); // Show the pop-up menu
        StartButton.SetActive(false); // Deactivate buttons
        SettingsButton.SetActive(false);
    }

    public void CloseSettings()
    {
        optionsMenu.SetActive(false);
        StartButton.SetActive(true); // Reactivate start menu buttons
        SettingsButton.SetActive(true);
    }
    void Update()
    {

        if (optionsMenu.activeSelf)
        {
            // Check for mouse button down
            //if (Mouse.current.leftButton.wasPressedThisFrame)
            if (Input.GetMouseButtonDown(0))
            {
                // Check if the click is outside the options menu
                if (!IsPointerOverUIObject())
                {
                    CloseSettings(); // Hide the menu if clicked outside
                }
            }
        }
    }

    private bool IsPointerOverUIObject()
    {
        // Create a pointer event data
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        // Create a list to store the results
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        // Check if the options menu is in the results
        foreach (var result in results)
        {
            if (result.gameObject == optionsMenu || result.gameObject.transform.IsChildOf(optionsMenu.transform))
            {
                return true; // Click is over the options menu
            }
        }
        return false; // Click is outside the options menu
    }

    public void ExitGame()
    {
        Application.Quit();
    }

}
