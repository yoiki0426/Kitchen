using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Des : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Invoke("ByeBye", 5);
    }

   void ByeBye()
    {
        Destroy(gameObject);
    }
}
