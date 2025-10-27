using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the functionality of a "go back" button in the UI.
/// </summary>
public class GoBackButton : MonoBehaviour
{
    /// <summary>
    /// Loads the main scene when the button is clicked.
    /// </summary>
    public void GoBack()
    {
        SceneManager.LoadScene("Overlook"); // Replace "MainScene" with the name of your main scene or scene you want to go back to
    }
}
