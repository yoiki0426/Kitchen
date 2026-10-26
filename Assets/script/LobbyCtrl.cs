using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LobbyCtrl : MonoBehaviour
{

    public void OnStart()
    {
        PlayerMamager PlayerMamager = GameObject.Find("PlayerManager").GetComponent<PlayerMamager>();
        if (PlayerMamager.Player[0] != null)
        {
            PlayerMamager.Destory = true;
            SceneManager.LoadScene(2);
        }
    }



}
