using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float JumpForce;
    private float moveInput;

    private Rigidbody2D rb;

    private bool facingRight = true; // Ротация в зависимости от движения (право - лево)

    private bool isGrounded; // Проверка приземления
    public Transform feetPos; // Позиция ног
    public float CheckRadius; // Радиус ( насколько близко игрок должен находиться к земле)
    public LayerMask whatisGround; // Что мы считаем за землю (указываем слой земли)

    private Animator anim; //Анимации


    private void Start()
    {
        anim = GetComponent<Animator>();//Анимации
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        moveInput = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);
        if (facingRight == false && moveInput > 0) // Смотрим влево && клавиша нажата в лево
        {
            Flip();
        }
        else if (facingRight == true && moveInput < 0) //Наоборот
        {
            Flip();
        }
        if(moveInput == 0) // Анимации
        {
            anim.SetBool("isRunning", false);
        }
        else
        {
            anim.SetBool("isRunning", true);
        }


    }

    private void Update()
    {
        isGrounded = Physics2D.OverlapCircle(feetPos.position, CheckRadius, whatisGround); // Переменные необходимые для работы
        if (isGrounded == true && Input.GetKeyDown(KeyCode.Space)) // Устанавливаем по нажатию какой клавиши будет работать прыжок
        {
            rb.velocity = Vector2.up * JumpForce; // Прыжок
            anim.SetTrigger("takeOF");//Анимации
            
        }
        if(isGrounded == true) // Анимации
        {
            anim.SetBool("isJumping", false);
        }
        else
        {
            anim.SetBool("isJumping", true);
        }
    }

    void Flip() // Функция(метод) ротации
    {
        facingRight = !facingRight;
        Vector3 Scaler = transform.localScale; // Берем изначальное положение игрока
        Scaler.x *= -1; //Умножаем по иксу на минус 1 
        transform.localScale = Scaler; // Применение наших изменений

        if (moveInput < 0) // Фикс поворота с анимками
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else if (moveInput > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
    }
}
