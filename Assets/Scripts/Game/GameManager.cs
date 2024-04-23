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
    /// The loaded game save data. 
    /// Reference to the SaveSystem loaded data.
    /// </summary>
    public static SaveData GameSave {  get; private set; }

    /// <summary>
    /// The instance of the GameManager singleton.
    /// </summary>
    // public static GameManager instance;

    // Setup singleton and delete if its already in scene.
    private void Start() {
        /*
        if (instance != null && instance != this) {
#if UNITY_EDITOR
            // Debug if on Editor
            Debug.Log($"A singleton ({gameObject.name}) has been queue for removal.");
#endif

            Destroy(gameObject);
        } else instance = this;

        // Make permanent on all scenes and trigger save loading.
        DontDestroyOnLoad(gameObject);       */ 
        SaveSystem.LoadGameFile();

        // Store loaded save on the manager singleton.
        GameSave = SaveSystem.LoadedData;
    }

    /// <summary>
    /// Unlocks a player level and saves it to the local machine.
    /// </summary>
    /// <param name="levelToUnlock"> What level was unlocked. </param>
    public static void UnlockLevelAndSave(int levelToUnlock) {
        GameSave.levelsUnlocked = levelToUnlock;
        SaveSystem.LoadedData = GameSave;
        SaveGameFile();
    }

    /// <summary>
    /// Triggers the SaveSystem to save the game progress.
    /// </summary>
    public static void SaveGameFile() {
        // Sync game save from manager to save system.
        SaveSystem.LoadedData = GameSave;
        // Save using settings on SaveSystem ScriptableObject.
        SaveSystem.SerializeToFile();
    }
}
