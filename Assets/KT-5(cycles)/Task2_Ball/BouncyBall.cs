using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Renderer))]
public class BouncyBall : MonoBehaviour
{
    [SerializeField] private float SpeedThreshold = 5f;
    [SerializeField] private float BounceImpulse = 12f;
    [SerializeField] private Color LowSpeedColor = Color.lawnGreen;
    private Rigidbody BallRigidbody;
    private Renderer BallRenderer;
    private Color DefaultColor;
    private bool IsBelowThreshold;

    private readonly List<float> BelowThresholdDeltaTimes = new List<float>();

    private void Awake()
    {
        BallRigidbody = GetComponent<Rigidbody>();
        BallRenderer = GetComponent<Renderer>();
        DefaultColor = BallRenderer.material.color;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f) //мяч подпригивает при контакте с поверхностью
        {
            BallRigidbody.linearVelocity = new Vector3(
                BallRigidbody.linearVelocity.x,
                0f,
                BallRigidbody.linearVelocity.z
            );
            BallRigidbody.AddForce(Vector3.up * BounceImpulse, ForceMode.Impulse);
        }
    }

    private void FixedUpdate()
    {
        float currentSpeed = BallRigidbody.linearVelocity.magnitude;

        if (currentSpeed < SpeedThreshold)
        {
            if (!IsBelowThreshold) //когда мяч ниже порога(threshold - это он), он менят цвет
            {
                IsBelowThreshold = true;
                BelowThresholdDeltaTimes.Clear();
                BallRenderer.material.color = LowSpeedColor;
            }

            BelowThresholdDeltaTimes.Add(Time.fixedDeltaTime);
        }
        else if (IsBelowThreshold)
        {
            IsBelowThreshold = false; //если не ниже порого, цвет прежний
            BallRenderer.material.color = DefaultColor;

            float totalBelowTime = CalculateTimeWithDoWhile();
            Debug.Log($"Time below speed threshold: {totalBelowTime:F3} sec");
        }
    }
    private float CalculateTimeWithDoWhile() //время, когда он ниже порога
    {
        float accumulatedTime = 0f;
        int index = 0;

        if (BelowThresholdDeltaTimes.Count == 0)
        {
            return accumulatedTime;
        }

        do
        {
            accumulatedTime += BelowThresholdDeltaTimes[index];
            index++;
        }
        while (index < BelowThresholdDeltaTimes.Count);

        return accumulatedTime;
    }
}