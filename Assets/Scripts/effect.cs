using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class effect : MonoBehaviour
{
    [SerializeField] ParticleSystem collectParticle = null;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            Collect();
        }
    }

    public void Collect()
    {
        collectParticle.Play();
    }
}
