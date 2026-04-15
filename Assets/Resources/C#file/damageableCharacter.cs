using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class damageableCharacter : MonoBehaviour, IDamageable
{
    Rigidbody2D rb;
    Collider2D physicsCollider;

    public int health;
    bool targetable;
    public static damageableCharacter instan {  get; private set; }

    public int Health
    {
        get
        {
            return health;
        }

        set
        {
            health = value;
            
                gameObject.BroadcastMessage("OnDamage");
                
            
            
        }
    }


    public void OnHit(int damage, Vector2 knockback)
    {
        Health -= damage;
        rb.AddForce(knockback);
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        physicsCollider = GetComponent<Collider2D>();
        
    }
}
