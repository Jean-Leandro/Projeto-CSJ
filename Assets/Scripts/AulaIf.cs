using UnityEngine;
using System.Collections.Generic;

public class AulaIf : MonoBehaviour
{
    public bool isAlive;
    void Start()
    {
       /* if (isAlive == true)
        {
            Debug.Log("Vivo");
        } else
        {
            Debug.Log("Morto");
        } */ 
    }

    
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Joystick1Button0))
        {
            Debug.Log("Botão A");
        }

        if (Input.GetKeyDown(KeyCode.Joystick1Button1))
        {
            Debug.Log("Botão B");
        }
    }
}
