using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class bouncer5pts : MonoBehaviour
{
    public Text score;
    void FixedUpdate()
    {
        score.text = Scoreboard.totalScore.ToString();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            Debug.Log("Hit the bouncer");
            Scoreboard.totalScore += 5;
        }

    }
}
