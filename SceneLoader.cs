using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Loads additional scenes into the current scene.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    /// <summary>
    /// An array of scene names to be loaded.
    /// </summary>
    public string[] scenesToLoad = { "Camera1View", "Camera2View", "Camera3View", "Camera4View" };

    /// <summary>
    /// Loads all the scenes specified in the scenesToLoad array.
    /// </summary>
    private void Start()
    {
        // Load additional scenes additively
        foreach (string sceneName in scenesToLoad)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
        }
    }
}
