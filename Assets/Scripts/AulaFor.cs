using UnityEngine;
using System.Collections.Generic;

public class AulaFor : MonoBehaviour
{
    public int[] arrayInt = {1,2,3,4,5};   
    void Start()
    {
        // for(valorInicial; condiçãoFinal; valorIncremento)
        //for (int i = 0; i < 3; i++)
        //{
        //    Debug.Log(i);
        //}

        foreach (int valor in arrayInt)
        {
            Debug.Log(valor);
        }
    }

 
    void Update()
    {
        
    }
}
