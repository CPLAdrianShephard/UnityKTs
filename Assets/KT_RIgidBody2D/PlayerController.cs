using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float MoveSpeed = 6f;
    public float JumpForce = 10f;
    public int MaxHealth = 100;
    public int CurrentHealth;
    public Transform FirePoint;
    public GameObject BulletPrefab;
    public float BulletForce = 14f;
    public Transform GroundCheck;
    public float GroundCheckRadius = 0.2f;
    public LayerMask GroundLayer;
    public TMP_Text HealthText;
    private Rigidbody2D rb;
    private float moveInput;
    private bool isGrounded;
    private int facingDirection = 1;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        CurrentHealth = MaxHealth;
        UpdateHealthUi();
    }

    private void Update()
    {
        moveInput = Input.GetAxis("Horizontal");

        if (moveInput > 0.01f)
        {
            facingDirection = 1;
        }
        else if (moveInput < -0.01f)
        {
            facingDirection = -1;
        }

        isGrounded = Physics2D.OverlapCircle(GroundCheck.position, GroundCheckRadius, GroundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
        }

        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }
    private void FixedUpdate()
    {
        float targetVelocityX = moveInput * MoveSpeed;
        rb.linearVelocity = new Vector2(targetVelocityX, rb.linearVelocity.y);
    }
    private void Shoot()
    {
        if (BulletPrefab == null || FirePoint == null)
        {
            return;
        }

        GameObject bullet = Instantiate(BulletPrefab, FirePoint.position, Quaternion.identity);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

        if (bulletRb != null)
        {
            Vector2 shootDirection = new Vector2(facingDirection, 0f);
            bulletRb.AddForce(shootDirection * BulletForce, ForceMode2D.Impulse);
        }
    }
    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth < 0)
        {
            CurrentHealth = 0;
        }
        UpdateHealthUi();
        if (CurrentHealth <= 0)
        {
            RestartLevel();
        }
    }

    private void UpdateHealthUi()
    {
        if (HealthText != null)
        {
            HealthText.text = "HP: " + CurrentHealth;
        }
    }
    private void RestartLevel()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }
    private void OnDrawGizmosSelected()
    {
        if (GroundCheck == null)
        {
            return;
        }
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(GroundCheck.position, GroundCheckRadius);
    }
}