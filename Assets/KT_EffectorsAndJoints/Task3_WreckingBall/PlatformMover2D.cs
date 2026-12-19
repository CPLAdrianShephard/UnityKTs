using UnityEngine;

public class PlatformMover2D : MonoBehaviour
{
    public float MoveDistanceX = 3f;
    public float MoveDistanceY = 0f;
    public float Speed = 1.5f;
    private Vector3 startPosition;
    private void Start()
    {
        startPosition = transform.position;
    }
    private void FixedUpdate()
    {
        float wave = Mathf.Sin(Time.fixedTime * Speed);
        Vector3 targetPosition = startPosition + new Vector3(
            wave * MoveDistanceX,
            wave * MoveDistanceY,
            0f
        );
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.MovePosition(targetPosition);
        }
        else
        {
            transform.position = targetPosition;
        }
    }
}