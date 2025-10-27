using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the camera switching functionality in the scene.
/// </summary>
public class CameraSwitcher : MonoBehaviour
{
    /// <summary>
    /// The main camera in the scene.
    /// </summary>
    public Camera mainCamera;

    /// <summary>
    /// The first alternative camera.
    /// </summary>
    public Camera camera1;

    /// <summary>
    /// The second alternative camera.
    /// </summary>
    public Camera camera2;
    // Add more camera references as needed

    /// <summary>
    /// Initializes the camera switcher and enables the main camera by default.
    /// </summary>
    private void Start()
    {
        // Enable the main camera by default
        EnableCamera(mainCamera);
    }

    /// <summary>
    /// Handles camera switching based on user input.
    //  Switches to camera 1 when the "1" key is pressed.
    //  Switches to camera 2 when the "2" key is pressed.
    /// </summary>
    private void Update()
    {
        // Example: Switch to camera1 when pressing the "1" key
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            EnableCamera(camera1);
        }

        // Example: Switch to camera2 when pressing the "2" key
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            EnableCamera(camera2);
        }

        // Add more conditions and key inputs to switch to other cameras
    }

    /// <summary>
    /// Enables the specified camera and disables all others.
    /// </summary>
    /// <param name="camera">The camera to enable.</param>
    private void EnableCamera(Camera camera)
    {
        // Disable all cameras
        mainCamera.enabled = false;
        camera1.enabled = false;
        camera2.enabled = false;
        // Disable other cameras here

        // Enable the specified camera
        camera.enabled = true;
    }
}
