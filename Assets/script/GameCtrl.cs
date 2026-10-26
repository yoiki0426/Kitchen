using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameCtrl : MonoBehaviour
{
    [Header("生成客人相關")]
    public GameObject[] customerTable;
    public GameObject customerType;
    public bool customerIN;
    GameObject CustomerSpwan;
    bool SpwanStart, GameStart;
    Recipe[] recipe;
    int RecipeID;

    [Header("計時相關")]
    public int min, sec, startCount;
    float timer = 0f;
    public Text Nowtime;
    public Image CountDown;
    public Sprite Count2, Count1, CountGo;

    [Header("血條相關")]
    public int currentHealth = 10;
    public RectTransform HealthBar;
    public Text NowHeart;
    public bool Hurt = false;

    [Header("結算相關")]
    public int difficulty;
    public GameObject EndMenu;
    public GameObject[] PlayerMoney;
    public int[] money;
    public Text[] GameMoney;
    public Text[] EndMoney;
    bool GameEnd;
    int totalMoney;

    public Sprite success;
    public Sprite fail;
    public Image End;

    private void Awake()
    {
        if (GameObject.Find("PlayerManager") == null)
        {
            SceneManager.LoadScene(0);
        }
    }
    void Start()
    {
        Invoke("GameStaRt", 4);

        customerIN = false;
        GameStart = true;
        SpwanStart = false;
        GameEnd = false;
        recipe = Resources.LoadAll<Recipe>("Recipe");
        min = 2;
        sec = 0;
        startCount = 4;
        difficulty = GameObject.Find("PlayerManager").GetComponent<PlayerMamager>().difficulty;

        for (int i = 0; i < GameObject.Find("PlayerManager").GetComponent<PlayerMamager>().PlayerCount; i++)
        {
            PlayerMoney[i].SetActive(true);
        }
    }


    void Update()
    {
        #region 生成設定
        if (!GameStart)
        {
            if (!customerIN)
            {
                customerIN = true;
                Invoke("ResetCustomer", 0.5f);

            }
            if (SpwanStart)
            {
                SpwanStart = false;
                float time = Random.Range(10, 25);
                RecipeID = Random.Range(2, 8);
                Invoke("CustomerSpwanStart", time / 10);
            }
        }


        #endregion

        #region 計時與結算
        timer += Time.deltaTime;

        if (sec == 0 && !GameEnd)
        {
            if (min > 0)
            {
                sec = 60;
                min--;
            }
            else
            {

                GameEnd = true;
                for (int i = 0; i < GameObject.Find("PlayerManager").GetComponent<PlayerMamager>().PlayerCount; i++)
                {
                    EndMoney[i].text = money[i].ToString();
                    totalMoney += money[i];
                }
                if (totalMoney >= difficulty)
                    End.sprite = success;
                else
                    End.sprite = fail;
                EndMenu.SetActive(true);
            }
        }
        if (timer >= 1 && !GameEnd)
        {
            if (!GameStart)
            {
                sec--;
                if (sec >= 10)
                    Nowtime.text = min.ToString() + " : " + sec.ToString();
                else
                    Nowtime.text = min.ToString() + " : 0" + sec.ToString();
                timer = 0;
            }
            else
            {
                startCount--;
                switch (startCount)
                {
                    case 3:
                        CountDown.sprite = Count2;
                        timer = 0;
                        break;
                    case 2:
                        CountDown.sprite = Count1;
                        timer = 0;
                        break;
                    case 1:
                        CountDown.sprite = CountGo;
                        timer = 0.1f;
                        break;
                    case 0:
                        Destroy(CountDown.gameObject);
                        break;
                }
                
            }
        }
        #endregion

        #region 金錢
        for (int i = 0; i < GameObject.Find("PlayerManager").GetComponent<PlayerMamager>().PlayerCount; i++)
        {
            GameMoney[i].text = money[i].ToString();
        }
        #endregion

        #region 血量設定
        if (Hurt)
        {
            Hurt = false;
            HealthBar.sizeDelta = new Vector2(currentHealth * 10, HealthBar.sizeDelta.y);
            NowHeart.text = currentHealth.ToString();

            if (currentHealth == 0)
            {
                for (int i = 0; i < GameObject.Find("PlayerManager").GetComponent<PlayerMamager>().PlayerCount; i++)
                {
                    EndMoney[i].text = money[i].ToString();
                }
                End.sprite = fail;
                EndMenu.SetActive(true);
            }
        }
        #endregion
    }

    void CustomerSpwanStart()
    {
        foreach (Recipe recipe in recipe)
        {
            if (recipe.ID == RecipeID)
            {
                CustomerTable customerTable = CustomerSpwan.GetComponent<CustomerTable>();
                customerTable.FoodID = recipe.ID;
                customerTable.Dish.GetComponent<Image>().sprite = recipe.Out;
                customerTable.Food1.GetComponent<Image>().sprite = recipe.sprite_1;
                customerTable.Food2.GetComponent<Image>().sprite = recipe.sprite_2;
                customerTable.CustomerWant.SetActive(true);

                break;
            }
        }
        GameObject costomer = Instantiate(customerType, CustomerSpwan.transform.GetChild(2).position, transform.rotation, CustomerSpwan.transform);
        costomer.transform.Rotate(0, 180, 0);
        CustomerSpwan.GetComponent<CustomerTable>().Customer = costomer;

        for (int i = 0; i < customerTable.Length; i++)
        {
            if (customerTable[i].transform.childCount < 4)
            {
                customerIN = false;
                break;
            }
        }
    }
    private void ResetCustomer()
    {
        for (int i = 0; i < customerTable.Length; i++)
        {
            if (customerTable[i].transform.childCount < 4)
            {
                CustomerSpwan = customerTable[i];
                SpwanStart = true;

                // Debug.Log("SpwanStart");
                break;
            }
        }
    }

    public void ToLobby()
    {
        SceneManager.LoadScene(1);
    }
    void GameStaRt()
    {
        GameStart = false;
    }
}
