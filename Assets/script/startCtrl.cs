using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class startCtrl : MonoBehaviour
{
  public void ToLobby()
    {
        SceneManager.LoadScene(1);
    }
}
