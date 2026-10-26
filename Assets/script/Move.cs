using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Move : MonoBehaviour
{
    public bool IsHand, FoodSwapn, FoodTouch, MakeFood, CustomerTouch, Stun, PLFight,fight;
    public float speed, RotateSpeed, horizontal, vertical, Walk;
    public GameObject TakeFood, TouchFood, Hand, Table, PVP, Customer, PLID;
    Vector3 PlayerMove;

    public int PlayerID;
    float turnSmoothVelocity;
    public Rigidbody rigidbody;
    Animator animator;

    bool NowRun;

    private AudioSource audioSource;
    AudioClip NowAudio;
    public GameObject musicCtrl;
    public MusicCtrl music;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
        animator = GetComponent<Animator>();

        speed = 7.8f;
        RotateSpeed = 6;
        IsHand = false;
        FoodSwapn = false;
        FoodTouch = false;
        MakeFood = false;
        Stun = false;
        PLFight = false;
        NowRun = false;

        audioSource = GetComponent<AudioSource>();
        music = musicCtrl.GetComponent<MusicCtrl>();
        GameObject PlayerManager = GameObject.Find("PlayerManager");
        PlayerManager.GetComponent<PlayerMamager>().Player[PlayerManager.GetComponent<PlayerMamager>().PlayerCount] = gameObject;
    }
    private void Update()
    {
        if (Stun)
        {
            gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePosition;
            Invoke("StunOff", 1);
        }
    }
    void OnRun()
    {
        if (!NowRun)
        {
            speed = 12;
            NowRun = true;
        }
        else
        {
            speed = 7.8f;
            NowRun = false;
        }

    }
    void OnMove(InputValue inputValue)
    {
        if (!Stun)
        {
            PlayerMove = new Vector3(inputValue.Get<Vector2>().x, 0f, inputValue.Get<Vector2>().y);
            animator.SetFloat("Walking", Mathf.Abs(inputValue.Get<Vector2>().x) + Mathf.Abs(inputValue.Get<Vector2>().y));
        }

    }
    void OnTake()
    {
        if (!Stun)
        {
            if (CustomerTouch && IsHand)
            {
                if (Customer.GetComponent<CustomerTable>().FoodID == TakeFood.GetComponent<Food>().FoodID)
                {
                    IsHand = false;
                    FoodTouch = false;
                    Debug.Log("∞e¿\¶®•\");
                    Destroy(Customer.GetComponent<CustomerTable>().Customer);
                    Destroy(TakeFood);
                    animator.SetBool("Take", IsHand);
                    Customer.GetComponent<CustomerTable>().CustomerCheck = true;
                    GameObject.Find("GameCtrl").GetComponent<GameCtrl>().customerIN = false;
                    GameObject.Find("GameCtrl").GetComponent<GameCtrl>().money[PlayerID] += 10;
                    Customer.GetComponent<CustomerTable>().CustomerWant.SetActive(false);

                    NowAudio = music.M_succece;
                    audioSource.PlayOneShot(NowAudio);
                }
                else
                {
                    IsHand = false;
                    FoodTouch = false;
                    Debug.Log("∞e¿\•¢±—");
                    Destroy(Customer.GetComponent<CustomerTable>().Customer);
                    Destroy(TakeFood);
                    animator.SetBool("Take", IsHand);
                    Customer.GetComponent<CustomerTable>().CustomerCheck = true;
                    GameObject.Find("GameCtrl").GetComponent<GameCtrl>().customerIN = false;
                    GameObject.Find("GameCtrl").GetComponent<GameCtrl>().money[PlayerID] -= 5;
                    Customer.GetComponent<CustomerTable>().CustomerWant.SetActive(false);

                    GameObject.Find("GameCtrl").GetComponent<GameCtrl>().currentHealth--;
                    GameObject.Find("GameCtrl").GetComponent<GameCtrl>().Hurt = true;

                    NowAudio = music.M_fail;
                    audioSource.PlayOneShot(NowAudio);
                }
            }
            else if (MakeFood && IsHand)
            {
                if (!Table.GetComponent<Table>().TableIn)
                {
                    Table.GetComponent<Table>().ID1 = TakeFood.GetComponent<Food>().ID1;
                    Table.GetComponent<Table>().ID2 = TakeFood.GetComponent<Food>().ID2;
                    Table.GetComponent<Table>().ID3 = TakeFood.GetComponent<Food>().ID3;

                    Table.GetComponent<Table>().MakeIt = true;
                    Table.GetComponent<Table>().TableIn = true;
                    IsHand = false;
                    animator.SetBool("Take", IsHand);
                    Destroy(TakeFood);
                }
                else
                {
                    if (Table.GetComponent<Table>().ID2 == 0)
                    {
                        Table.GetComponent<Table>().ID2 = TakeFood.GetComponent<Food>().ID1;
                        Table.GetComponent<Table>().ID3 = TakeFood.GetComponent<Food>().ID2;

                        Table.GetComponent<Table>().MakeIt = true;
                        Destroy(TakeFood);
                        Destroy(Table.GetComponent<Table>().Food);
                        IsHand = false;
                        animator.SetBool("Take", IsHand);
                    }
                    else
                    {
                        if (Table.GetComponent<Table>().ID3 == 0)
                        {
                            Table.GetComponent<Table>().ID3 = TakeFood.GetComponent<Food>().ID1;

                            Table.GetComponent<Table>().MakeIt = true;
                            Destroy(TakeFood);
                            Destroy(Table.GetComponent<Table>().Food);
                            IsHand = false;
                            animator.SetBool("Take", IsHand);
                        }
                    }
                }
               
            }
            else if (MakeFood && !IsHand)
            {
                if (Table.GetComponent<Table>().TableIn)
                {
                    TakeFood = Table.GetComponent<Table>().Food;
                    TakeFood.GetComponent<Collider>().isTrigger = true;
                    TakeFood.transform.parent = gameObject.transform;
                    TakeFood.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                    TakeFood.transform.position = Hand.transform.position;
                    IsHand = true;
                    animator.SetBool("Take", IsHand);
                    Table.GetComponent<Table>().TableIn = false;

                    NowAudio = music.M_TakeFood;
                    audioSource.PlayOneShot(NowAudio);
                }
            }
            else if (!FoodSwapn && IsHand)
            {
                TakeFood.transform.parent = null;
                TakeFood.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
                TakeFood.GetComponent<Collider>().isTrigger = false;
                TakeFood = null;
                IsHand = false;
                animator.SetBool("Take", IsHand);
            }
            else if (FoodSwapn && !IsHand)
            {
                TakeFood = Instantiate(TouchFood, Hand.transform.position, Quaternion.identity);
                TakeFood.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                TakeFood.GetComponent<Collider>().isTrigger = true;
                TakeFood.transform.parent = gameObject.transform;
                IsHand = true;
                animator.SetBool("Take", IsHand);

                NowAudio = music.M_TakeFood;
                audioSource.PlayOneShot(NowAudio);
            }
            else if (FoodTouch && !IsHand && !FoodSwapn)
            {
                TakeFood = TouchFood;
                TakeFood.transform.parent = gameObject.transform;
                TakeFood.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                TakeFood.GetComponent<Collider>().isTrigger = true;
                TakeFood.transform.position = Hand.transform.position;
                IsHand = true;
                animator.SetBool("Take", IsHand);

              

                NowAudio = music.M_TakeFood;
                audioSource.PlayOneShot(NowAudio);
            }
        }
    }

    private void FixedUpdate()
    {
        if (PlayerMove.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(PlayerMove.x, PlayerMove.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, 0.1f);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            rigidbody.MovePosition(rigidbody.position + PlayerMove * speed * Time.fixedDeltaTime);
        }
    }

    void OnFight()
    {
        fight = false;
        animator.SetBool("Fight", fight);
        fight = true;
        animator.SetBool("Fight", fight);
        if (PLFight)
        {
            PVP.GetComponent<Move>().Stun = true;
            NowAudio = music.M_fight;
            audioSource.PlayOneShot(NowAudio);
        }
        else
        {
            NowAudio = music.M_fightfail;
            audioSource.PlayOneShot(NowAudio);
        }
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Ingredients")
        {
            TouchFood = other.GetComponent<FoodTag>().Food;
            FoodSwapn = true;
        }
        if (other.tag == "Food")
        {
            FoodTouch = true;
            TouchFood = other.gameObject;
        }
        if (other.tag == "Table")
        {
            MakeFood = true;
            Table = other.gameObject;
        }
        if (other.tag == "Customer")
        {
            CustomerTouch = true;
            Customer = other.gameObject;
        }
        if (other.tag == "Player")
        {
            PLFight = true;
            PVP = other.gameObject;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Ingredients")
            FoodSwapn = false;
        if (other.tag == "Food")
        {
            FoodTouch = false;
        }
        if (other.tag == "Table")
        {
            MakeFood = false;
        }
        if (other.tag == "Customer")
        {
            CustomerTouch = false;
        }
        if (other.tag == "Player")
        {
            PLFight = false;
        }
    }

    void StunOff()
    {
        gameObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
        Stun = false;
    }
    void FightOff()
    {
        fight = false;
        animator.SetBool("Fight", fight);
    }
}
