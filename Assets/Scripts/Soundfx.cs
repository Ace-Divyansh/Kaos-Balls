using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Soundfx : MonoBehaviour
{
    public AudioSource playsound;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            playsound.Play();
        }
    }
}
