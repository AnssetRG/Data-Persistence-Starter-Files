using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Ball : MonoBehaviour
{
    private Rigidbody m_Rigidbody;

    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
    }
    
    private void OnCollisionExit(Collision other)
    {
        var velocity = m_Rigidbody.linearVelocity;
        
        //after a collision we accelerate a bit
        velocity += velocity.normalized * 0.01f;
        
        //check if we are not going totally vertically as this would lead to being stuck, we add a little vertical force
        if (Vector3.Dot(velocity.normalized, Vector3.up) < 0.1f)
        {
            velocity += velocity.y > 0 ? Vector3.up * 0.5f : Vector3.down * 0.5f;
        }

        //max velocity
        if (velocity.magnitude > 3.0f)
        {
            velocity = velocity.normalized * 3.0f;
        }

        m_Rigidbody.linearVelocity = velocity;
    }
}

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button selectButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Button exitButton;


}

public class ScorePanel : MonoBehaviour
{
    [SerializeField] private DataHolder dataSaved;
    [SerializeField] private TMP_Text[] scoreFields;

    public void SetPanel()
    {
        for (int i = 0; i < scoreFields.Length; i++)
        {
            scoreFields[i].text = dataSaved.PlayerHighScore[i].ToString("0000");
        }
    }
}

public class HighScorePanel : MonoBehaviour
{
    [SerializeField] private DataHolder dataSaved;
    [SerializeField] private TMP_Text[] scoreFields;

    public void SetPanel()
    {
        for (int i = 0; i < scoreFields.Length; i++)
        {
            scoreFields[i].text = dataSaved.PlayerHighScore[i].ToString("0000");
        }
    }
}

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