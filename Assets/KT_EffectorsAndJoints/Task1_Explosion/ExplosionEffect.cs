using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    public Sprite ExplosionSprite;
    public float Duration = 0.35f;
    public float Force = 15f;
    public float Radius = 4f;
    public LayerMask AffectedLayers;
    private SpriteRenderer spriteRenderer;
    private float timer;
    private bool isExploding;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        spriteRenderer.sprite = ExplosionSprite;
        spriteRenderer.enabled = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isExploding)
        {
            TriggerExplosion();
        }

        if (isExploding)
        {
            timer += Time.deltaTime;
            float progress = timer / Duration;
            float scale = Mathf.Lerp(0.2f, Radius * 0.5f, progress);
            transform.localScale = new Vector3(scale, scale, 1f);

            if (timer >= Duration)
            {
                isExploding = false;
                spriteRenderer.enabled = false;
                transform.localScale = Vector3.one;
            }
        }
    }

    public void TriggerExplosion()
    {
        timer = 0f;
        isExploding = true;
        spriteRenderer.sprite = ExplosionSprite;
        spriteRenderer.enabled = true;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, Radius, AffectedLayers);
        for (int i = 0; i < hits.Length; i++)
        {
            Rigidbody2D rb = hits[i].attachedRigidbody;
            if (rb == null)
            {
                continue;
            }

            Vector2 direction = rb.position - (Vector2)transform.position;
            float distance = direction.magnitude;
            if (distance < 0.01f)
            {
                continue;
            }

            float falloff = 1f - Mathf.Clamp01(distance / Radius);
            Vector2 forceVector = direction.normalized * (Force * falloff);
            rb.AddForce(forceVector, ForceMode2D.Impulse);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, Radius);
    }
}