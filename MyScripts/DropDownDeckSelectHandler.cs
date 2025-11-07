using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class DropdownDeckSelectHandler : MonoBehaviour
{
    public TMP_Dropdown dropdown; // Reference to the Dropdown component

    // Use this for initialization
    void Start()
    {
        // Clear existing options
        dropdown.ClearOptions();

        // Define the number of options
        int numberOfOptions = 5; // Change this to your desired number

        // Create a list of options
        List<string> options = new List<string>();
        for (int i = 1; i <= numberOfOptions; i++)
        {
            options.Add("Deck " + i);
        }

        // Add the options to the dropdown
        dropdown.AddOptions(options);

        // Add a listener for the dropdown's onValueChanged event
        dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
    }

    // Function to handle dropdown value change
    void OnDropdownValueChanged(int index)
    {
        Debug.Log("Selected: " + dropdown.options[index].text);
        LoadDeckBasedOnSelection(index);
    }

    // Your function to perform an action based on the selected option
    void LoadDeckBasedOnSelection(int index)
    {
        // Example: Different actions for different indices
        switch (index)
        {
            case 0:
                // Action for Option 1
                Debug.Log("Action for Option 1");
                break;
            case 1:
                // Action for Option 2
                Debug.Log("Action for Option 2");
                break;
            case 2:
                // Action for Option 3
                Debug.Log("Action for Option 3");
                break;
            case 3:
                // Action for Option 4
                Debug.Log("Action for Option 4");
                break;
            case 4:
                // Action for Option 5
                Debug.Log("Action for Option 5");
                break;
            default:
                Debug.Log("No action assigned");
                break;
        }
    }
}
