using UnityEngine;

public class HighScorePanel : MonoBehaviour
{
    [SerializeField] private ScoreBlock[] scoreFields;

    public void SetPanel(DataHolder dataSaved)
    {
        for (int i = 0; i < scoreFields.Length; i++)
        {
            scoreFields[i].UpdateBlock(dataSaved.GlobalHighScore[i]);
        }
    }
}