using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public Text score;

    void Awake()
    {
        instance = this;
    }

    void FixedUpdate()
    {
        score.text = Scoreboard.totalScore.ToString();
    }
}
