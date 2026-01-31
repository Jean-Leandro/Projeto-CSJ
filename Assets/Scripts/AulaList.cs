using UnityEngine;
using System.Collections.Generic;

public class AulaList : MonoBehaviour
{
    public  List<int> idade = new List<int>();
    //public List<float> numeros = new List<float>();


    void Start()
    {
        idade.Add(1);
        idade.Add(2);
        idade.Add(3);

        foreach (int item in idade)
        {
            Debug.Log(item);

        }
    }

    
    void Update()
    {
        
    }
}
