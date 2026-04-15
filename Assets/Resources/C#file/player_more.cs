using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;

public class player_move : NetworkBehaviour
{
    Rigidbody2D rb;
    Vector2 moveInput;
    public float movespeed;
    Animator animator;
    SpriteRenderer spriteRenderer;
    

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkSpawn();
       
    }
    private void OnMove(InputValue value)
    {
        if (!IsOwner) return;

        moveInput = value.Get<Vector2>();

        if (moveInput == Vector2.zero)
        {
            animator.SetBool("is walk", false);

        }
        else
        {
            animator.SetBool("is walk", true);
            if (moveInput.x > 0)
            {
                spriteRenderer.flipX = false;
                gameObject.BroadcastMessage("IsFacingRight", true, SendMessageOptions.DontRequireReceiver);
            }
            if (moveInput.x < 0)
            {
                spriteRenderer.flipX = true;
                gameObject.BroadcastMessage("IsFacingRight", false, SendMessageOptions.DontRequireReceiver);
            }
            else
            {

            }
        }
    }

    private void FixedUpdate()
    {
        rb.AddForce(moveInput * movespeed);

    }

    void OnInteract()
    {
        animator.SetTrigger("interact");
    }

    void OnDamage()
    {
        animator.SetTrigger("isdmg");
    }

    

    [Rpc(SendTo.NotMe)]
    void SyncPosRpc(Vector3 pos)
    {
        transform.position = pos;
    }

    [Rpc(SendTo.NotMe )]
    void SyncDirRpc(bool lr)
    {
        spriteRenderer.flipX = lr;
    }



    private void Update()
    {
        if(IsLocalPlayer)
        {
            SyncPosRpc(transform.position);
            SyncDirRpc(spriteRenderer.flipX);
        }
    }
}
