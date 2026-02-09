using TMPro;
using UnityEngine;

public class ScorePanel : MonoBehaviour
{
    [SerializeField] private TMP_Text[] scoreFields;

    public void SetPanel(DataHolder dataSaved)
    {
        for (int i = 0; i < scoreFields.Length; i++)
        {
            scoreFields[i].text = dataSaved.PlayerHighScore[i].ToString("0000");
        }
    }
}
