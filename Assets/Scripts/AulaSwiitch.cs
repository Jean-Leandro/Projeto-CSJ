using UnityEngine;
using System.Collections.Generic;

public class AulaSwicth : MonoBehaviour
{

    public int diaSemana;
   
    void Start()
    {
        switch (diaSemana)
        {
            case 1:
                Debug.Log("Segunda-Feira");
                break;

            case 2:
                Debug.Log("Terça-Feira");
                break;
            case 3:
                Debug.Log("Quarta-Feira");
                break;
            case 4:
                Debug.Log("Quinta-Feira");
                break;
            case 5:
                Debug.Log("Sexta-Feira");
                break;
            case 6:
                Debug.Log("Sábado");
                break;
            case 7:
                Debug.Log("Domingo");
                break;

            default:
                Debug.Log("Dia não encontrado.");
                break;
        }
    }

  
    void Update()
    {
        
    }
}
