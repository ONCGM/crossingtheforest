using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

/// <summary>
/// Class responsible for saving the game.
/// It is indeed from a library, however, I coded it myself a while back ^-^.
/// Overkill? Yes, most likely.
/// </summary>
public static class SaveSystem {
    /// <summary>
    /// Defines the paths that the system can serialize files to.
    /// </summary>
    public enum SavePath {
        PersistentPath,
        ApplicationPath,
        Documents
    }

    /// <summary>
    /// Defines the format in which to save files as.
    /// </summary>
    public enum SaveFormat {
        Binary,
        Json
    }

    /// <summary>
    /// The active save data. Use this to modify the values you need, then save it.
    /// </summary>
    public static SaveData LoadedData { get; set; }
    /// <summary>
    /// Information of the current loaded save date file.
    /// </summary>
    public static FileInfo LoadedDataInfo { get; private set; }

    /// <summary>
    /// The active directory.
    /// </summary>
    private static DirectoryInfo directory;

    /// <summary>
    /// The save settings to be used.
    /// </summary>
    private static SaveSystemSettings settings;

    /// <summary>
    /// Path to such settings.
    /// </summary>
    private static string saveSystemSettingsFilePath = "Scriptable Objects/SaveSystemSettings";

    /// <summary>
    /// Constant file extensions.
    /// </summary>
    private const string JsonFileExtension = ".json";

    static SaveSystem() {
        // Load settings.
        settings=Resources.Load<SaveSystemSettings>(saveSystemSettingsFilePath);

        // Find directory.
        directory=new DirectoryInfo(GetPathBasedOnSettings());

        // If it does not exist, create it.
        CreateDirectory();

        // Look for save files.
        SearchForSaveFiles();

        // Load the most recent into the active slot.
        LoadedData=LoadGameFile();
    }

    #region File and Directory checks
    /// <summary>
    /// Checks if the game folder exists.
    /// </summary>
    public static bool CheckForDirectory() {
        return directory.Exists;
    }

    /// <summary>
    /// Checks if the game folder exists, if it doesn't, it will create it.
    /// </summary>
    public static void CreateDirectory() {
        directory=new DirectoryInfo(GetPathBasedOnSettings());

        if(!directory.Exists) directory.Create();
    }

    /// <summary>
    /// Checks if any save files exist. Will return true if any files
    /// in any of the save location have one of the file extensions used by the system.
    /// This doesn't mean the file is readable, valid or even a save,
    /// it may just share the extension. 
    /// </summary>
    public static bool CheckForSaveFile() {
        return (from SavePath path in Enum.GetValues(typeof(SavePath))
                select new DirectoryInfo(GetPathToSaveLocation(path))
            into dir
                select dir.EnumerateFiles()
                            .Where(file => file.Extension==string.Concat(".", settings.fileExtension)||file.Extension==JsonFileExtension)
                            .OrderBy(file => file.LastAccessTime)).Any(fileQuery => fileQuery.Any(file => file.Exists));
    }

    /// <summary>
    /// Checks if a save file exists.
    /// </summary>
    public static bool CheckForSaveFile(string path) {
        return File.Exists(path);
    }

    /// <summary>
    /// Checks if a save file exists in the specified path,
    /// sing the save files directory in the search.
    /// </summary>
    /// <param name="path"> What path to search for the file? </param>
    /// <param name="name"> What is the name of the file to check for? </param>
    /// <returns></returns>
    public static bool CheckForSaveFile(SavePath path, string name) {
        switch(path) {
            case SavePath.PersistentPath:
                return CheckForSaveFile(Path.Combine(Application.persistentDataPath, settings.directoryName, name));
            case SavePath.ApplicationPath:
                return CheckForSaveFile(Path.Combine(Application.dataPath, settings.directoryName, name));
            case SavePath.Documents:
                return CheckForSaveFile(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    Application.productName, settings.directoryName, name));
            default:
                Debug.LogWarning("Couldn't find the specified file.");
                return false;
        }
    }

    /// <summary>
    /// Deletes the currently loaded file.
    /// </summary>
    public static void DeleteLoadedFile() {
        try {
            DeleteFile(LoadedDataInfo.FullName);
            LoadedData=null;
            LoadedDataInfo=null;
        } catch(Exception e) {
            Debug.LogError($"Something went wrong: {e}");
        }
    }

    /// <summary>
    /// Deletes the specified file.
    /// </summary>
    public static void DeleteFile(string path) {
        try {
            File.Delete(path);
        } catch(Exception e) {
            Debug.LogError($"Something went wrong: {e}");
        }
    }

    #endregion

    #region File loading

    /// <summary>
    /// Searches for any save file in the known directories.
    /// </summary>
    public static void SearchForSaveFiles() {
        // If the selected directory does not exist, create it.
        CreateDirectory();

        // Query files by extension.
        IEnumerable<FileInfo> fileQueryBinary = directory
                                            .EnumerateFiles()
                                            .Where(file => file.Extension==GetFileExtension())
                                            .OrderByDescending(file => file.LastWriteTime);
        IEnumerable<FileInfo> fileQueryJson = directory
                                            .EnumerateFiles()
                                            .Where(file => file.Extension==JsonFileExtension)
                                            .OrderByDescending(file => file.LastWriteTime);

        // Check if the files are readable, and if so, separate manual saves from auto saves.
        foreach(var file in fileQueryBinary) {
            if(ReferenceEquals(DeserializeBinaryGameFile(file.Open(FileMode.Open)), null)) continue;

            LoadedDataInfo=file;
            LoadedData=DeserializeBinaryGameFile(file.Open(FileMode.Open));
        }

        // Check if the files are readable, and if so, separate manual saves from auto saves.
        foreach(var file in fileQueryJson) {
            if(ReferenceEquals(DeserializeJsonGameFile(File.ReadAllText(file.FullName)), null)) continue;

            LoadedDataInfo=file;
            LoadedData=DeserializeJsonGameFile(File.ReadAllText(file.FullName));
        }
    }


    #endregion

    #region Serialization

    /// <summary>
    /// Saves the loaded data using the set methods in the save settings. (See Save System window to change the settings). 
    /// This method will overwrite the save file in which the loaded data was read from.
    /// <para>
    /// If loaded data is a null it will ignore the request,
    /// to create a new save use one of the overloads and pass a 'new SaveData()' as a parameter.
    /// </para>
    /// </summary>
    public static void SerializeToFile() {
        // Check if the file is valid.
        if(LoadedData==null) {
            Debug.LogWarning("The loaded file was a null or wasn't loaded. The file was not serialized");
            return;
        }

        // Tries to save the file based on the settings.
        try {
            switch(Application.isEditor) {
                case false:
                    OverwriteBinaryFile(LoadedData, LoadedDataInfo??new FileInfo(Path.Combine(directory.FullName,
                                                                                                $"{settings.saveFileDefaultName}{GetFileExtension()}")));
                    break;
                case true:
                    OverwriteJsonFile(LoadedData, LoadedDataInfo??new FileInfo(Path.Combine(directory.FullName,
                                                                                                $"{settings.saveFileDefaultName}{JsonFileExtension}")));
                    break;
            }
        } catch(Exception e) {
            Debug.LogError(e);
        }
    }

    /// <summary>
    /// Saves the loaded data using the set methods in the save settings. (See Save System window to change the settings). 
    /// This method will overwrite the save file in which the loaded data was read from.
    /// <para>
    /// If loaded data is a null it will ignore the request,
    /// to create a new save use one of the overloads and pass a 'new SaveData()' as a parameter.
    /// </para>
    /// </summary>
    public static void SerializeToFile(string fileName, bool appendDateAsSuffix = false) {
        CreateDirectory();
        // Checks if the file is valid.
        if(LoadedData==null) {
            Debug.LogWarning("The loaded file was a null or wasn't loaded. The file was not serialized");
            return;
        }

        // Tries to save it based on settings.
        try {
            switch(Application.isEditor) {
                case false:
                    OverwriteBinaryFile(LoadedData, new FileInfo(Path.Combine(directory.FullName,
                                                                                $"{fileName}{(appendDateAsSuffix ? GetCurrentDateFormatted() : string.Empty)}{GetFileExtension()}")));
                    break;
                case true:
                    OverwriteJsonFile(LoadedData, new FileInfo(Path.Combine(directory.FullName,
                                                                                $"{fileName}{(appendDateAsSuffix ? GetCurrentDateFormatted() : string.Empty)}{JsonFileExtension}")));
                    break;
            }
        } catch(Exception e) {
            Debug.LogError(e);
        }
    }

    /// <summary>
    /// Saves the loaded data using the set methods in the save settings. (See Save System window to change the settings). 
    /// This method will overwrite the save file in which the loaded data was read from.
    /// <para>
    /// If loaded data is a null it will ignore the request,
    /// to create a new save use one of the overloads and pass a 'new SaveData()' as a parameter.
    /// </para>
    /// </summary>
    public static void SerializeToFile(string fileName, SaveFormat format, SavePath path, bool appendDateAsSuffix = true) {
        // Checks if the file is valid.
        if(LoadedData==null) {
            Debug.LogWarning("The loaded file was a null or wasn't loaded. The file was not serialized");
            return;
        }

        // Tries to save it based on parameters.
        try {
            switch(format) {
                case SaveFormat.Binary:
                    SerializeBinaryFile(LoadedData, GetPathToSaveLocation(path), appendDateAsSuffix, false, fileName);
                    break;
                case SaveFormat.Json:
                    SerializeJsonFile(LoadedData, GetPathToSaveLocation(path), appendDateAsSuffix, false, fileName);
                    break;
                default:
                    Debug.LogWarning("Something went wrong. Probably the save settings were null or they weren't loaded.");
                    break;
            }
        } catch(Exception e) {
            Debug.LogError(e);
        }
    }

    /// <summary>
    /// Save the specified data, if it receives a null it will ignore the request.
    /// </summary>
    public static void SerializeToFile(SaveData data, SaveFormat format, SavePath path, bool appendDateAsSuffix = true) {
        // Tries to save the file.
        try {
            switch(format) {
                case SaveFormat.Binary:
                    SerializeBinaryFile(data, GetPathToSaveLocation(path), appendDateAsSuffix, false);
                    break;
                case SaveFormat.Json:
                    SerializeJsonFile(data, GetPathToSaveLocation(path), appendDateAsSuffix, false);
                    break;
                default:
                    Debug.LogWarning("Something went wrong. Please try again. Possible issues: Settings not loaded, null or missing reference.");
                    break;
            }
        } catch(Exception e) {
            Debug.LogError(e);
        }
    }

    /// <summary>
    /// Save the specified data, if it receives a null it will ignore the request.
    /// </summary>
    public static void SerializeToFile(string name, SaveData data, SaveFormat format, string path, bool appendDateAsSuffix = true) {
        // Check if the path is valid.
        if(!Uri.IsWellFormedUriString(path, UriKind.RelativeOrAbsolute)) {
            Debug.LogWarning("The path was a invalid. The file was not serialized");
            return;
        }

        // Tries to save the file.
        try {
            switch(format) {
                case SaveFormat.Binary:
                    SerializeBinaryFile(data, path, appendDateAsSuffix, false, name);
                    break;
                case SaveFormat.Json:
                    SerializeJsonFile(data, path, appendDateAsSuffix, false, name);
                    break;
                default:
                    Debug.LogWarning("Something went wrong. Probably the save settings were null or they weren't loaded.");
                    break;
            }
        } catch(Exception e) {
            Debug.LogError(e);
        }
    }

    #region Binary

    /// <summary>
    /// Creates a new file in the binary format in the specified path using the default settings in the save system.
    /// </summary>
    private static void SerializeBinaryFile(SaveData data, string path, bool appendDateAsSuffix, bool isAutoSave, string fileName = "") {
        // Checks for the directory.
        CreateDirectory();
        // Creates a formatter.
        var formatter = new BinaryFormatter();
        FileStream stream;

        // Save it based on the parameters.
        stream=new FileStream(Path.Combine(path, string.Concat(string.IsNullOrEmpty(fileName) ? settings.saveFileDefaultName : fileName,
                                                                        appendDateAsSuffix ? GetCurrentDateFormatted() : string.Empty,
                                                                        GetFileExtension())), FileMode.Create);

        // Serializes the data and closes the stream.
        formatter.Serialize(stream, data);
        stream.Seek(0, SeekOrigin.Begin);
        stream.Close();

        SearchForSaveFiles();
    }

    /// <summary>
    /// Overwrites the save data on the specified file as a binary file.
    /// </summary>
    /// <param name="data"> The save data to be serialized. </param>
    /// <param name="info"> The information of the file to be overwritten. </param>
    private static void OverwriteBinaryFile(SaveData data, FileSystemInfo info) {
        // Checks for the directory.
        CreateDirectory();

        // Creates the formatter.
        var formatter = new BinaryFormatter();
        var stream = new FileStream(string.Concat(info.FullName, info.Extension), FileMode.Create);

        // Serializes the file and closes the stream.
        formatter.Serialize(stream, data);
        stream.Seek(0, SeekOrigin.Begin);
        stream.Close();

        SearchForSaveFiles();
    }

    #endregion

    #region JSON

    /// <summary>
    /// Creates a new file in the JSON format in the specified path using the default settings in the save system.
    /// </summary>
    private static void SerializeJsonFile(SaveData data, string path, bool appendDateAsSuffix, bool isAutoSave, string fileName = "") {
        // Checks for the directory.
        CreateDirectory();

        // Converts the data to .Json.
        string jsonConversion = JsonUtility.ToJson(data, true);

        // Writes the data.
        File.WriteAllText(Path.Combine(path, string.Concat(string.IsNullOrEmpty(fileName) ? settings.saveFileDefaultName : fileName,
                                                            appendDateAsSuffix ? GetCurrentDateFormatted() : string.Empty,
                                                            JsonFileExtension)), jsonConversion);

        SearchForSaveFiles();
    }

    /// <summary>
    /// Overwrites the save data on the specified file as a JSON file.
    /// </summary>
    /// <param name="data"> The save data to be serialized. </param>
    /// <param name="info"> The information of the file to be overwritten. </param>
    private static void OverwriteJsonFile(SaveData data, FileSystemInfo info) {
        // Checks for the directory.
        CreateDirectory();

        // Converts the date to .Json.
        string jsonConversion = JsonUtility.ToJson(data, true);

        // Writes the data.
        File.WriteAllText(info.FullName, jsonConversion);


        SearchForSaveFiles();
    }

    #endregion

    #endregion

    #region Deserialization

    /// <summary>
    /// Checks if there is a file to load, if it does not find one, it wil create a new one.
    /// <para>
    /// If it can't create a new one, it will return a null.
    /// </para>
    /// </summary>
    public static SaveData LoadGameFile() {
        // Loads the most recent.
        var saveFile = LoadedDataInfo;

        // Checks if it is valid.
        if(ReferenceEquals(saveFile, null)) {
            Debug.Log("No save was found. Creating a new save file template.");
            LoadedData=new SaveData();
            SerializeToFile(settings.saveFileDefaultName);
            return LoadedData;
        }

        // Deserializes the data.
        SaveData data;

        switch(settings.saveFormat) {
            case SaveFormat.Binary:
                data=DeserializeBinaryGameFile(new FileStream(saveFile.FullName, FileMode.Open));
                break;
            case SaveFormat.Json:
                data=DeserializeJsonGameFile(File.ReadAllText(saveFile.FullName));
                break;
            default:
                data=null;
                break;
        }

        // Checks if it is null.
        if(!ReferenceEquals(data, null)) return data;

        // Return a new save data if it is a null.
        Debug.LogWarning("File found but couldn't be read as SaveData. Creating a new save file template.");
        LoadedData=new SaveData();
        SerializeToFile(settings.saveFileDefaultName);
        return LoadedData;
    }

    #region Binary

    /// <summary>
    /// Deserializes the specified binary file as save data.
    /// </summary>
    /// <param name="file"> The file to be deserialized. </param>
    private static SaveData DeserializeBinaryGameFile(FileStream file) {
        try {
            BinaryFormatter bf = new BinaryFormatter();
            SaveData data = bf.Deserialize(file) as SaveData;
            file.Seek(0, SeekOrigin.Begin);
            file.Close();
            return data;
        } catch(Exception e) {
            Debug.LogError($"Something went wrong: {e}");
            return null;
        }
    }

    #endregion

    #region JSON

    /// <summary>
    /// Deserializes the specified JSON string as save data.
    /// </summary>
    /// <param name="data"> The string to be deserialized. </param>
    private static SaveData DeserializeJsonGameFile(string data) {
        try {
            SaveData saveData = JsonUtility.FromJson<SaveData>(data);
            return saveData;
        } catch(Exception e) {
            Debug.LogError($"Something went wrong: {e}");
            return null;
        }

    }

    #endregion

    #endregion

    #region Miscellaneous

    /// <summary>
    /// Gets the current time and formats it into a savable format.
    /// </summary>
    private static string GetCurrentDateFormatted() => $" {DateTime.Now:HH-mm-ss_MM-dd-yyyy}";

    /// <summary>
    /// Adds the dot on the file extension if the user hasn't done so.
    /// </summary>
    private static string GetFileExtension() {
        return settings.fileExtension.IndexOf(".", StringComparison.InvariantCultureIgnoreCase)==0
            ? settings.fileExtension
            : string.Concat(".", settings.fileExtension);
    }

    /// <summary>
    /// Returns the path towards the save location selected in the settings.
    /// If for some reason it can't do so, it will return the Application.persistentDataPath instead.
    /// </summary>
    private static string GetPathBasedOnSettings() {
        switch(settings.saveLocation) {
            case SavePath.PersistentPath:
                return Path.Combine(Application.persistentDataPath, settings.directoryName);
            case SavePath.ApplicationPath:
                return Path.Combine(Application.dataPath, settings.directoryName);
            case SavePath.Documents:
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    Application.productName, settings.directoryName);
            default:
                Debug.LogWarning("Couldn't get the desired path to save location, using Application.persistentDataPath instead.");
                return Path.Combine(Application.persistentDataPath, directory.Name);
        }
    }

    /// <summary>
    /// Returns the path towards the save location selected in the settings.
    /// If for some reason it can't do so, it will return the Application.persistentDataPath instead.
    /// </summary>
    private static string GetPathToSaveLocation(SavePath location) {
        switch(location) {
            case SavePath.PersistentPath:
                return Path.Combine(Application.persistentDataPath, settings.directoryName);
            case SavePath.ApplicationPath:
                return Path.Combine(Application.dataPath, settings.directoryName);
            case SavePath.Documents:
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    Application.productName, settings.directoryName);
            default:
                Debug.LogWarning("Couldn't get the desired path to save location, using Application.persistentDataPath instead.");
                return Path.Combine(Application.persistentDataPath, directory.Name);
        }
    }

    #endregion

}