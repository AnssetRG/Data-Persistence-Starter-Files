using TMPro;
using UnityEngine;

public class ScoreBlock : MonoBehaviour
{
    [SerializeField] private TMP_Text textName;
    [SerializeField] private TMP_Text textScore;

    public void UpdateBlock(ScoreData data)
    {
        textName.text = data.playerName;
        textScore.text = data.score.ToString("0000");
    }
}