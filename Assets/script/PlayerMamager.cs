using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class PlayerMamager : MonoBehaviour
{
    public GameObject[] Player;
    public Material[] PLID;
    public int PlayerCount, difficulty;

    public bool Destory;
    public Text difficultyText, Moneytext;

    private void Start()
    {
        Destory = false;
        PlayerCount = 0;
        difficulty = 130;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (Destory)
        {
            Destory = false;
            Invoke("PlayerMoveScene", 2);
        }

        NewPlayer(0);
        NewPlayer(1);
        NewPlayer(2);
        NewPlayer(3);
    }

    public void PlayerMoveScene()
    {
        for (int i = 0; i < PlayerCount; i++)
        {
            SceneManager.MoveGameObjectToScene(Player[i], SceneManager.GetActiveScene());
        }
        SceneManager.MoveGameObjectToScene(gameObject, SceneManager.GetActiveScene());
    }

    void NewPlayer(int i)
    {
        if (Player[i] != null && PlayerCount == i)
        {
            MeshRenderer meshRenderer = Player[i].GetComponent<Move>().PLID.GetComponent<MeshRenderer>();
            meshRenderer.material = PLID[i];

            Player[i].GetComponent<Move>().PlayerID = i;

            PlayerCount += 1;
        }
    }

    public void DifficultyUP()
    {
        if (difficulty == 200)
        {
            difficulty = 250;
            difficultyText.text = "困難";
            Moneytext.text = "總金額要求 " + difficulty;
        }
        else if (difficulty == 130)
        {
            difficulty = 200;
            difficultyText.text = "普通";
            Moneytext.text = "總金額要求 " + difficulty;
        }
    }
    public void DifficultyDown()
    {
        if (difficulty == 250)
        {
            difficulty = 200;
            difficultyText.text = "普通";
            Moneytext.text = "總金額要求 " + difficulty;
        }
        else if (difficulty == 200)
        {
            difficulty = 130;
            difficultyText.text = "簡單";
            Moneytext.text = "總金額要求 " + difficulty;
        }
    }
}
