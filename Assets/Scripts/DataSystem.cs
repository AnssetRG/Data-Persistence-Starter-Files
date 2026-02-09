using System;
using System.IO;
using UnityEngine;

#region ScoreData
[System.Serializable]
public class PlayerScoreData
{
    public string playerName;
    public int[] scores = new int[6];

    public PlayerScoreData(string playerName)
    {
        this.playerName = playerName;
    }

    public PlayerScoreData(string playerName, int[] scores)
    {
        this.playerName = playerName;
        this.scores = scores;
    }
}
#endregion


#region HighScoreData
[System.Serializable]
public class ScoreData
{
    public string playerName;
    public int score;

    public override string ToString()
    {
        return $"({playerName} , {score})";
    }
}

[System.Serializable]
public class HighscoreData
{
    public ScoreData[] scores = new ScoreData[6];

    public HighscoreData()
    {
        
    }

    public HighscoreData(ScoreData[] scores)
    {
        this.scores = scores;
    }
}
#endregion

public static class DataSystem
{
    private static string GetPath(string fileName) =>
        Path.Combine(Application.persistentDataPath, fileName + ".data");

    public static bool SaveData<T>(T data, string fileName) where T : class
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(GetPath(fileName), json);
            Debug.Log($"Data saved to {GetPath(fileName)}");

            Debug.Log(GetPath(fileName));

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save data: {e.Message}");

            return false;
        }
    }

    public static T LoadData<T>(string fileName) where T : class
    {
        string path = GetPath(fileName);

        if (!File.Exists(path))
        {
            Debug.LogWarning("Save file not found. Returning null.");
            return null;
        }

        try
        {
            string json = File.ReadAllText(path);
            T data = JsonUtility.FromJson<T>(json);
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load/parse data: {e.Message}");
            return null;
        }
    }
}