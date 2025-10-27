using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles switching between different scenes in the application.
/// </summary>
public class SceneSwitcher : MonoBehaviour
{
    /// <summary>
    /// Loads the "Overlook" scene.
    /// </summary>
    public void LoadOverlookScene()
    {
        SceneManager.LoadScene("Overlook");
    }

    /// <summary>
    /// Loads the "Camera1View" scene.
    /// </summary>
    public void LoadCamera1ViewScene()
    {
        SceneManager.LoadScene("Camera1View");
    }

    /// <summary>
    /// Loads the "Camera2View" scene.
    /// </summary>
    public void LoadCamera2ViewScene()
    {
        SceneManager.LoadScene("Camera2View");
    }

    /// <summary>
    /// Loads the "Camera3View" scene.
    /// </summary>
    public void LoadCamera3ViewScene()
    {
        SceneManager.LoadScene("Camera3View");
    }

    /// <summary>
    /// Loads the "Camera4View" scene.
    /// </summary>
    public void LoadCamera4ViewScene()
    {
        SceneManager.LoadScene("Camera4View");
    }
}
