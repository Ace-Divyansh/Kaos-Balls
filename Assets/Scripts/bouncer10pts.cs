using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bouncer10pts : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.name == "Pinball(Clone)")
        {
            Debug.Log("Hit the bouncer");
            Scoreboard.totalScore += 10;
        }

    }
}
