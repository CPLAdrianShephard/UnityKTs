using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public int Health = 50;
    public int ContactDamage = 20;
    public float DamageCooldown = 1f;
    public bool IsDead { get; private set; }
    private Rigidbody2D rb;
    private float nextDamageTime;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Static;
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsDead)
        {
            return;
        }
        Health -= amount;
        if (Health <= 0)
        {
            Health = 0;
            Die();
        }
    }
    private void Die()
    {
        IsDead = true;

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.mass = 0.5f;
            rb.linearDamping = 1f;
        }
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            sprite.color = Color.gray;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (IsDead)
        {
            return;
        }

        if (Time.time < nextDamageTime)
        {
            return;
        }

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(ContactDamage);
            nextDamageTime = Time.time + DamageCooldown;
        }
    }
}