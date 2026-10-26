using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : MonoBehaviour
{
    public int FoodID;

    public int ID1;
    public int ID2;
    public int ID3;

    public int count;
    public bool CountDown;
    float timer;

    private void Start()
    {
        count = 5;
    }

  /*  private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1 )
        {
            timer = 0;
            if(CountDown)
            {
                count--;
                if (count == 0)
                    Destroy(gameObject);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag=="Ground")
    }*/

}
