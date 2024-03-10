using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Singleton pattern class that is responsible for managing 
/// the game data and communication of it throughout the scenes.
/// 
/// Also saves the game and holds public game-level 
/// events and actions for broadcasting (if needed).
/// </summary>
public class GameManager : MonoBehaviour { 
    /// <summary>
    /// The instance of the GameManager singleton.
    /// </summary>
    public static GameManager instance;

    // Setup singleton and delete if its already in scene.
    private void Awake() {
        if (instance != null && instance != this) {
#if UNITY_EDITOR
            // Debug if on Editor
            Debug.Log($"A singleton ({gameObject.name}) has been queue for removal.");
#endif

            Destroy(gameObject);
        } else instance = this;

        DontDestroyOnLoad(gameObject);

        SaveSystem.LoadGameFile();
    }
}
