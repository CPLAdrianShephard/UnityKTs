using UnityEngine;

public class FloatingLog : MonoBehaviour
{
    [SerializeField] private float TiltAngle = 12f;
    [SerializeField] private float WaveSpeed = 2f;
    [SerializeField] private float PauseBetweenWaves = 0.25f;
    private int LastCornerIndex = -1;
    private int CurrentCornerIndex = 0;
    private float StartTiltX = 0f;
    private float StartTiltZ = 0f;
    private float TargetTiltX = 0f;
    private float TargetTiltZ = 0f;
    private float CurrentTiltX = 0f;
    private float CurrentTiltZ = 0f;
    private float PhaseTimer = 0f;
    private float PauseTimer = 0f;
    private bool IsWaiting = false;
    private void Start()
    {
        PickNextCornerAndTargets();
    }

    private void Update()
    {
        if (IsWaiting)
        {
            PauseTimer += Time.deltaTime * WaveSpeed;

            if (PauseTimer >= PauseBetweenWaves)
            {
                IsWaiting = false;
                PauseTimer = 0f;
                PickNextCornerAndTargets();
            }

            ApplyRotation();
            return;
        }

        PhaseTimer += Time.deltaTime * WaveSpeed;

        float normalizedPhase = Mathf.Clamp01(PhaseTimer);
        float waveFactor = Mathf.Sin(normalizedPhase * Mathf.PI);

        CurrentTiltX = StartTiltX + (TargetTiltX - StartTiltX) * waveFactor;
        CurrentTiltZ = StartTiltZ + (TargetTiltZ - StartTiltZ) * waveFactor;

        ApplyRotation();

        if (PhaseTimer >= 1f)
        {
            PhaseTimer = 0f;
            CurrentTiltX = StartTiltX;
            CurrentTiltZ = StartTiltZ;
            ApplyRotation();
            IsWaiting = true;
        }
    }

    private void PickNextCornerAndTargets()
    {
        int nextIndex = Random.Range(0, 4);

        while (nextIndex == LastCornerIndex)
        {
            nextIndex = Random.Range(0, 4);
        }

        LastCornerIndex = nextIndex;
        CurrentCornerIndex = nextIndex;

        StartTiltX = CurrentTiltX;
        StartTiltZ = CurrentTiltZ;
        switch (CurrentCornerIndex)
        {
            case 0:
                TargetTiltZ = TiltAngle;
                TargetTiltX = -TiltAngle;
                break;
            case 1:
                TargetTiltZ = -TiltAngle;
                TargetTiltX = -TiltAngle;
                break;
            case 2:
                TargetTiltZ = TiltAngle;
                TargetTiltX = TiltAngle;
                break;
            case 3:
                TargetTiltZ = -TiltAngle;
                TargetTiltX = TiltAngle;
                break;
            default:
                TargetTiltZ = 0f;
                TargetTiltX = 0f;
                break;
        }
    }

    private void ApplyRotation()
    {
        Vector3 currentEuler = transform.localEulerAngles;
        transform.localEulerAngles = new Vector3(CurrentTiltX, currentEuler.y, CurrentTiltZ);
    }
}