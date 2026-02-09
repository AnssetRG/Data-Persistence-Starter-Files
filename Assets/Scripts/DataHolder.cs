using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Data Holder", menuName = "Scriptable Objects/Generic/Data Holder", order = 0)]
public class DataHolder : ScriptableObject
{
    [SerializeField] private string currentName;
    [SerializeField] private ScoreData[] globalHighScore = new ScoreData[6];
    [SerializeField] private int[] playerHighScore = new int[6];

    public string CurrentName => currentName;
    public ScoreData[] GlobalHighScore => globalHighScore;
    public int[] PlayerHighScore => playerHighScore;

    private const string GLOBAL_NAME = "GlobalScore";

    public event Action OnPlayerNameLoaded;

    public void SetUp()
    {
        HighscoreData globalData = DataSystem.LoadData<HighscoreData>(GLOBAL_NAME);

        if (globalData == null)
        {
            globalData = new HighscoreData();

            DataSystem.SaveData(globalData, GLOBAL_NAME);
        }

        globalData.scores.CopyTo(globalHighScore, 0);
    }

    public void SetUp(string currentPlayer)
    {
        PlayerScoreData playerData = DataSystem.LoadData<PlayerScoreData>(currentPlayer);

        if (playerData == null)
        {
            playerData = new PlayerScoreData(currentPlayer);

            DataSystem.SaveData(playerData, currentPlayer);
        }

        playerData.scores.CopyTo(playerHighScore, 0);

        currentName = currentPlayer;

        OnPlayerNameLoaded?.Invoke();
    }

    public void UpdateScore(int newScore)
    {
        if (newScore < playerHighScore[playerHighScore.Length - 1])
        {
            Debug.Log("NO UPDATES on Player Score");

            return;
        }

        UpdatePlayerScore(newScore);

        SavePlayerScore();

        if (newScore < globalHighScore[globalHighScore.Length - 1].score)
        {
            Debug.Log("NO UPDATES on Global Score");

            return;
        }

        UpdateHighScore(newScore);

        SaveHighScore();
    }

    private void UpdatePlayerScore(int newScore)
    {
        for (int i = 0; i < playerHighScore.Length; i++)
        {
            if (newScore > playerHighScore[i])
            {
                for (int j = playerHighScore.Length - 1; j > i; j--)
                {
                    playerHighScore[j] = playerHighScore[j - 1];
                }

                playerHighScore[i] = newScore;

                return;
            }
        }
    }

    private void UpdateHighScore(int newScore)
    {
        for (int i = 0; i < globalHighScore.Length; i++)
        {
            if (newScore > globalHighScore[i].score)
            {
                for (int j = globalHighScore.Length - 1; j > i; j--)
                {
                    globalHighScore[j].playerName = globalHighScore[j - 1].playerName;
                    globalHighScore[j].score = globalHighScore[j - 1].score;
                }

                globalHighScore[i].playerName = currentName;
                globalHighScore[i].score = newScore;

                return;
            }
        }
    }

    private void SavePlayerScore()
    {
        PlayerScoreData playerData = new PlayerScoreData(currentName, playerHighScore);

        DataSystem.SaveData(playerData, currentName);
    }

    private void SaveHighScore()
    {
        HighscoreData globalData = new HighscoreData(globalHighScore);

        DataSystem.SaveData(globalData, GLOBAL_NAME);
    }
}