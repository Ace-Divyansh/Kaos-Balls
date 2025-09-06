using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scoreboard : MonoBehaviour
{
    public static int totalScore = 0;
    
    private void OnGUI()
    {
        GUI.Box(new Rect(0, 0, 0, 0), "Score = " + totalScore.ToString());
    }
      
}
