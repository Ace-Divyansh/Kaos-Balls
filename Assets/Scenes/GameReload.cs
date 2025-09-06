using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameReload : MonoBehaviour
{
   public void ReloadScene()
    {
        SceneManager.LoadScene("pinball");
    }
}
