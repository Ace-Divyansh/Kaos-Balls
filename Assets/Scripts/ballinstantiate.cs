using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ballinstantiate : MonoBehaviour
{
    public int ufoSpeed;
    public float Timer = 2;
    public Rigidbody projectile;
    Rigidbody projectileClone;

    void Start()
    {
        Destroy(gameObject,40f);
    }
    

    void FixedUpdate()
    {
        Timer -= Time.deltaTime;
        if (Timer <= 0f)
        {
            projectileClone = Instantiate(projectile) as Rigidbody;
            Timer = 3f;
        }
       
    }
}
