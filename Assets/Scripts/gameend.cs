using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameend : MonoBehaviour
{

    void OnCollisionEnter(Collision ball)
    {
        if (ball.gameObject.CompareTag("Ball"))
        {
            Destroy(ball.gameObject);
        }
    }

    void Update()
    {
        GameObject ball = GameObject.FindGameObjectWithTag("Ball");
        if (ball == null)
        {
            SceneManager.LoadScene("gameoverscreen");
        }
    }

   
}
