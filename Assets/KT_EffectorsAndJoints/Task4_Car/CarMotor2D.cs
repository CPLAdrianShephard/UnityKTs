using UnityEngine;

public class CarMotor2D : MonoBehaviour
{
    public WheelJoint2D FrontWheel;
    public WheelJoint2D RearWheel;
    public float MotorSpeed = -800f;
    public float MaxMotorTorque = 10000f;
    private void FixedUpdate()
    {
        float moveInput = 0f;
        if (Input.GetKey(KeyCode.A))
        {
            moveInput += 1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            moveInput -= 1f;
        }
        bool hasInput = Mathf.Abs(moveInput) > 0.01f;
        ApplyMotor(FrontWheel, moveInput, hasInput);
        ApplyMotor(RearWheel, moveInput, hasInput);
    }
    private void ApplyMotor(WheelJoint2D wheel, float direction, bool enabledMotor)
    {
        if (wheel == null)
        {
            return;
        }
        JointMotor2D motor = wheel.motor;
        motor.maxMotorTorque = MaxMotorTorque;
        motor.motorSpeed = enabledMotor ? direction * Mathf.Abs(MotorSpeed) : 0f;
        wheel.motor = motor;
        wheel.useMotor = enabledMotor;
    }
}