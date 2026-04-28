using System;
using System.IO;
using UnityEngine;

public static class SaveManager
{
    private static readonly string SavePath = Path.Combine(Application.persistentDataPath, "save.dat");

    public static void Save<T>(T data)
    {
        string json = JsonUtility.ToJson(data);
        byte[] encrypted = AESHelper.Encrypt(json);
        File.WriteAllBytes(SavePath, encrypted);
    }

    public static T Load<T>() where T : new()
    {
        if (!File.Exists(SavePath))
            return new T();

        try
        {
            byte[] encrypted = File.ReadAllBytes(SavePath);
            string json = AESHelper.Decrypt(encrypted);
            return JsonUtility.FromJson<T>(json);
        }
        catch (Exception e)
        {
            Debug.LogError($"SaveManager: не удалось прочитать save.dat — {e.Message}");
            return new T();
        }
    }

    public static bool HasSave() => File.Exists(SavePath);

    public static void DeleteSave()
    {
        if (File.Exists(SavePath))
            File.Delete(SavePath);
    }
}
