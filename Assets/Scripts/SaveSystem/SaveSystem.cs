using System;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static readonly string SaveDirectory = Application.persistentDataPath;
    
    private const string Extension = ".json";

    public static void Save<T>(string fileName, T data) where T : class
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name cannot be null or empty.", nameof(fileName));

        try
        {
            Directory.CreateDirectory(SaveDirectory);

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(GetPath(fileName), json);
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save '{fileName}': {e}");
        }
    }

    public static T Load<T>(string fileName) where T : class
    {
        return TryLoad(fileName, out T data) ? data : default;
    }

    public static bool TryLoad<T>(string fileName, out T data) where T : class
    {
        data = default;

        if (string.IsNullOrWhiteSpace(fileName))
            return false;

        string path = GetPath(fileName);

        if (!File.Exists(path))
            return false;

        try
        {
            string json = File.ReadAllText(path);
            data = JsonUtility.FromJson<T>(json);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load '{fileName}': {e}");
            return false;
        }
    }

    public static bool Exists(string fileName)
    {
        return File.Exists(GetPath(fileName));
    }

    public static void Delete(string fileName)
    {
        string path = GetPath(fileName);

        if (File.Exists(path))
            File.Delete(path);
    }

    private static string GetPath(string fileName)
    {
        return Path.Combine(SaveDirectory, fileName + Extension);
    }
}