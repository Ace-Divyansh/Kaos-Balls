using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ApplicatioQuit : MonoBehaviour
{

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit!");
    }

}
