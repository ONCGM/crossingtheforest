using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Holds the game save data that is saved as a json
/// during editor and binary on runtime to the local machine.
/// </summary>
[System.Serializable]
public class SaveData {
    /// <summary>
    /// How many levels the player has completed in the game.
    /// Used to unlock the levels in the selection screen.
    /// </summary>
    public int levelsCompleted = 1;
}
