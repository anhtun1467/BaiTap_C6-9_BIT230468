using System;
using System.IO;
using UnityEngine;

public static class SessionSaveFile
{
    public static string SavePath => Path.Combine(Application.persistentDataPath, "dreamjumb-session.json");

    public static SessionSaveData Read(out string error)
    {
        error = null;
        if (!File.Exists(SavePath)) return null;

        try
        {
            string json = File.ReadAllText(SavePath);
            var data = JsonUtility.FromJson<SessionSaveData>(json);
            if (data != null && data.IsValid()) return data;
            error = "File lưu sai định dạng hoặc khác phiên bản.";
        }
        catch (Exception exception) when (IsStorageError(exception) || exception is ArgumentException)
        {
            error = exception.Message;
        }
        return null;
    }

    // Replace only after the new JSON is written so a failed write can be retried.
    public static bool Write(SessionSaveData data, out string error)
    {
        string pending = SavePath + ".tmp";
        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(pending, JsonUtility.ToJson(data, true));
            if (File.Exists(SavePath)) File.Replace(pending, SavePath, null);
            else File.Move(pending, SavePath);
            error = null;
            return true;
        }
        catch (Exception exception) when (IsStorageError(exception))
        {
            error = exception.Message;
            return false;
        }
    }

    public static bool Delete(out string error)
    {
        try
        {
            File.Delete(SavePath);
            error = null;
            return true;
        }
        catch (Exception exception) when (IsStorageError(exception))
        {
            error = exception.Message;
            return false;
        }
    }

    static bool IsStorageError(Exception exception)
        => exception is IOException || exception is UnauthorizedAccessException || exception is NotSupportedException;
}
