using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Table : MonoBehaviour
{
    public int ID1;
    public int ID2;
    public int ID3;

    public GameObject FoodSpwan, Food, Fail;
    Recipe[] recipe;
    public bool MakeIt, TableIn;



    private void Start()
    {
        TableIn = false;
        MakeIt = false;
        recipe = Resources.LoadAll<Recipe>("Recipe"); //把在Resources裡的Recipe資料夾的內容全部輸入
    }

    private void Update()
    {
        if (MakeIt)
        {
            MakeIt = false;
            bool MakeFood = false;


            foreach (Recipe recipe in recipe)
            {
                if ((recipe.input01 == ID1 && recipe.input02 == ID2 && recipe.input03 == ID3) ||
                    (recipe.input01 == ID1 && recipe.input02 == ID3 && recipe.input03 == ID2) ||
                    (recipe.input01 == ID2 && recipe.input02 == ID1 && recipe.input03 == ID3) ||
                    (recipe.input01 == ID2 && recipe.input02 == ID3 && recipe.input03 == ID1) ||
                    (recipe.input01 == ID3 && recipe.input02 == ID1 && recipe.input03 == ID2) ||
                    (recipe.input01 == ID3 && recipe.input02 == ID2 && recipe.input03 == ID1)) //搜尋合成表，如果有可合成的物品
                {
                    Food = recipe.result;
                    MakeFood = true;
                    Debug.Log("2");
                    break;
                }
            }
            if (MakeFood)
            {
                Food = Instantiate(Food, FoodSpwan.transform.position, Quaternion.identity);
                Food.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ;
            }
            else
            {
                Food = Instantiate(Fail, FoodSpwan.transform.position, Quaternion.identity);
                Food.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ;
            }
        }
    }
}
