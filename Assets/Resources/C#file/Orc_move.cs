using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orc_move : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    Detestionzone detestionzone;
    Animator animator;

    // Start is called before the first frame update

    public float speed;
    public float knockbackForce;
    public int attactPower;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        detestionzone = GetComponent<Detestionzone>();
        animator = GetComponent<Animator>();


    }
    private void FixedUpdate()
    {   



        if (detestionzone.detectdObjs != null)
        {
            Vector2 direction = (detestionzone.detectdObjs.transform.position - transform.position);
            if (direction.magnitude <= detestionzone.viewRadius)
            {
                rb.AddForce(direction.normalized * speed);
                if (direction.x > 0)
                {
                    spriteRenderer.flipX = false;
                }
                if (direction.x < 0)
                {
                    spriteRenderer.flipX = true;
                }
                else
                {

                }
                onwalk();

            }
            else
            {
                onWalkStop();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Collider2D collider = collision.collider;
        IDamageable damageable = collider.GetComponent<IDamageable>();
        if (damageable != null && collider.tag == "Player")
        {
            Vector2 direction = collider.transform.position - transform.position;
            Vector2 force = direction * knockbackForce;

            damageable.OnHit(attactPower, force);
        }
    }


    public void onwalk()
    {
        animator.SetBool("iswalk", true);

    }

    public void onWalkStop()
    {
        animator.SetBool("iswalk", false);
    }
}
