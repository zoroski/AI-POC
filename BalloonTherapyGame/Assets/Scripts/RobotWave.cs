using UnityEngine;

/// <summary>
/// Handles wave animation for the robot arm
/// Triggered by animator parameter, uses sine wave for smooth rotation
/// Optimized for 12 FPS mobile animation
/// </summary>
public class RobotWave : MonoBehaviour
{
    [Header("Wave Settings")]
    [SerializeField] private RectTransform armTransform;
    [SerializeField] private float waveSpeed = 3.0f;
    [SerializeField] private float waveAngle = 25.0f;
    [SerializeField] private float waveDuration = 1.5f;

    private bool isWaving = false;
    private float waveTimer = 0f;
    private Quaternion originalRotation;

    private void Awake()
    {
        if (armTransform != null)
        {
            originalRotation = armTransform.localRotation;
        }
    }

    private void Update()
    {
        if (!isWaving || armTransform == null) return;

        waveTimer += Time.deltaTime;

        // Sine wave rotation
        float angle = Mathf.Sin(waveTimer * waveSpeed) * waveAngle;
        armTransform.localRotation = originalRotation * Quaternion.Euler(0, 0, angle);

        // Auto-stop after duration
        if (waveTimer >= waveDuration)
        {
            StopWave();
        }
    }

    /// <summary>
    /// Start the wave animation
    /// Called by animator or external scripts
    /// </summary>
    public void StartWave()
    {
        isWaving = true;
        waveTimer = 0f;

        if (armTransform == null)
        {
            Debug.LogWarning("RobotWave: armTransform is not assigned!");
        }
    }

    /// <summary>
    /// Stop the wave animation and reset arm position
    /// </summary>
    public void StopWave()
    {
        isWaving = false;
        waveTimer = 0f;

        if (armTransform != null)
        {
            armTransform.localRotation = originalRotation;
        }
    }

    /// <summary>
    /// Check if currently waving
    /// </summary>
    public bool IsWaving => isWaving;

    private void OnDisable()
    {
        StopWave();
    }
}
