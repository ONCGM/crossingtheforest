using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static SaveSystem;

/// <summary>
/// This class holds the editor and runtime settings for the save system. Once the application is built, changes are permanent.
/// </summary>
[CreateAssetMenu(fileName = "SaveSystemSettings", menuName = "Scriptable Objects/Save System Settings")]
[Serializable]
public class SaveSystemSettings : ScriptableObject {
    /// <summary>
    /// Which path to save the files.
    /// </summary>
    public SavePath saveLocation = SavePath.PersistentPath;

    /// <summary>
    /// Which format to save in.
    /// </summary>
    public SaveFormat saveFormat = SaveFormat.Binary;

    /// <summary>
    /// What to name the saves folder.
    /// </summary>
    public string directoryName = "Save Data";

    /// <summary>
    /// Default name used when serializing a save file. The date at the time of serialization will be added after this name.
    /// </summary>
    public string saveFileDefaultName = "sa";

    /// <summary>
    /// The file extension to use when creating a binary file.
    /// </summary>
    public string fileExtension = "ve";
}
