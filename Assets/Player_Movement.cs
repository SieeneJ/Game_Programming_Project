using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    private Animator animator;

    private float moveSpeed = 5f;

    private Rigidbody2D rb;

    private float x;
    private float y;

    private Vector2 input;
    private bool isWalking = false;
    private bool isFacingRight = true;
    private bool isHurt = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();  
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();
        Animate();
    }

    void FixedUpdate()
    {
        if (isHurt)
        {
            return; 
        }
        rb.velocity = input * moveSpeed;
    }

    private void GetInput()
    {

        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");

        input = new Vector2(x, y);
        input.Normalize();
    }

    void Animate()
    {
        if(input.magnitude == 1)
        {
            isWalking = true;
        }
        else
        {
            isWalking = false;
        }

        if(isWalking)
        {
            animator.SetFloat("X", x);
            animator.SetFloat("Y", y);
        }

        animator.SetBool("isWalking", isWalking);

        if (x < 0 && isFacingRight)
        {
            Flip();
        }
        else if (x > 0 && !isFacingRight)
        {
            Flip();
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 currentScale = transform.localScale;
        currentScale.x *= -1;
        transform.localScale = currentScale;
    }

    private IEnumerator Knockback(float knockbackDuration, float knockbackPower, Transform obj)
    {
        float timer = 0;
        isHurt = true;
        animator.SetBool("isHurt", isHurt);
        
        while(timer < knockbackDuration)
        {
            //iterate timer
            timer += Time.deltaTime;
            Vector2 direction = (transform.position - obj.position).normalized;
            rb.AddForce(direction * knockbackPower);

            yield return 0;
        }
        isHurt = false;
        animator.SetBool("isHurt", isHurt);

    }

    private void OnTriggerEnter2D(Collider2D collision)
{
    // Periksa apakah yang menabrak kita adalah musuh (atau peluru, dll)
    if (collision.gameObject.CompareTag("Enemy"))
    {
        Debug.Log("Player is Hurt");
        StartCoroutine(Knockback(0.2f, 15f, collision.transform));
    }
}
}
