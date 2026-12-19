using UnityEngine;

public class BulletController : MonoBehaviour
{
    public int Damage = 25;
    public float LifeTime = 3f;
    private void Start()
    {
        Destroy(gameObject, LifeTime);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        EnemyController enemy = collision.gameObject.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.TakeDamage(Damage);
        }
        Destroy(gameObject);
    }
}