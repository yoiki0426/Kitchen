using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CustomerTable : MonoBehaviour
{
    public int FoodID, childCount;
    public GameObject Customer;

    public GameObject CustomerWant;
    public Image Dish;
    public Image Food1;
    public Image Food2;
    public bool CustomerCheck;
    GameObject destroy;
    void Start()
    {
        CustomerCheck = false;
    }

    // Update is called once per frame
    void Update()
    {
       
        childCount = transform.childCount;
        if (CustomerCheck)
        { 
            CustomerCheck = false;
             Debug.Log("CustomerCheck");
           
            if (transform.childCount >= 4)
                for (int i = transform.childCount; i >= 4; i--)
                    Destroy(transform.GetChild(i - 1).gameObject);
        }
    }
}
