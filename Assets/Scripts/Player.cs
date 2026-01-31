using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{


    //VARIAVEL - Objeto na memória capaz de armazenar dados de diversos tipos

    //string nomePlayer = "Justine";
    private Rigidbody2D rig;

    public float speed;
    public float runSpeed;
    private float initialSpeed;
    private bool _isRunning;
    private bool _isRolling;
    private Vector2 _direction;

    public Vector2 Direction
    {
        get { return _direction; }
        set { _direction = value; }
    }
    
    public bool isRunning
    {
        get { return _isRunning; }
        set { _isRunning = value; }
    }
    
    public bool isRolling
    {
        get { return _isRolling; }
        set { _isRolling = value; }
    }

    private void Start()
    {
        rig = GetComponent<Rigidbody2D>();
        initialSpeed = speed;
    }

    private void Update()
    {
        onImput();
        onRun();
        onRolling();
    }

    private void FixedUpdate()
    {
        OnMove();   
    }

    #region Movement

    void onImput()
    {
        _direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    void OnMove()
    {
        rig.MovePosition(rig.position + _direction * speed * Time.fixedDeltaTime);
    }

    void onRun()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.JoystickButton0))  // Botão A
        {
            speed = runSpeed;
            _isRunning = true;
        }

        if (Input.GetKeyUp(KeyCode.LeftShift) || Input.GetKeyUp(KeyCode.JoystickButton0))
        {
            speed = initialSpeed;
            _isRunning = false;
        }
    }

    void onRolling()
    {
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.JoystickButton1))

        {
            isRolling = true;
        }
        
        if (Input.GetMouseButtonUp(1) || Input.GetKeyUp(KeyCode.Joystick1Button1))
        {
            isRolling = false;
        }
    }


    #endregion
}
