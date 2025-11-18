using UnityEngine;

/// <summary>
/// Main controller for robot animations
/// Manages animator parameters and provides public API for external scripts
/// Connects to microphone input and game events
/// </summary>
[RequireComponent(typeof(Animator))]
public class RobotAnimatorController : MonoBehaviour
{
    [Header("Component References")]
    [SerializeField] private Animator animator;

    [Header("Script References")]
    [SerializeField] private RobotIdle idleScript;
    [SerializeField] private RobotWave waveScript;
    [SerializeField] private RobotListening listeningScript;

    [Header("Audio Threshold")]
    [SerializeField] private float listeningThreshold = 0.1f;

    // Animator parameter names (as constants to avoid typos)
    private const string PARAM_IS_LISTENING = "isListening";
    private const string PARAM_WAVE_TRIGGER = "waveTrigger";

    // Animator parameter hashes (for performance)
    private int hashIsListening;
    private int hashWaveTrigger;

    private bool currentListeningState = false;

    private void Awake()
    {
        // Get component if not assigned
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        // Auto-find scripts if not assigned
        if (idleScript == null)
        {
            idleScript = GetComponent<RobotIdle>();
        }

        if (waveScript == null)
        {
            waveScript = GetComponent<RobotWave>();
        }

        if (listeningScript == null)
        {
            listeningScript = GetComponent<RobotListening>();
        }

        // Cache animator parameter hashes
        hashIsListening = Animator.StringToHash(PARAM_IS_LISTENING);
        hashWaveTrigger = Animator.StringToHash(PARAM_WAVE_TRIGGER);
    }

    /// <summary>
    /// Set the listening state based on microphone input
    /// Call this from your microphone input script
    /// </summary>
    /// <param name="isListening">True if child is vocalizing</param>
    public void SetListening(bool isListening)
    {
        if (currentListeningState == isListening)
            return; // No change

        currentListeningState = isListening;

        // Update animator
        if (animator != null)
        {
            animator.SetBool(hashIsListening, isListening);
        }

        // Update listening script
        if (listeningScript != null)
        {
            listeningScript.SetListening(isListening);
        }

        // Pause/resume idle animations
        if (idleScript != null)
        {
            if (isListening)
            {
                idleScript.PauseIdle();
            }
            else
            {
                idleScript.ResumeIdle();
            }
        }
    }

    /// <summary>
    /// Set listening state based on volume level
    /// Convenience method for direct microphone input
    /// </summary>
    /// <param name="volume">Current microphone volume (0-1)</param>
    public void SetListeningFromVolume(float volume)
    {
        bool shouldListen = volume >= listeningThreshold;
        SetListening(shouldListen);
    }

    /// <summary>
    /// Trigger the wave animation
    /// Call this from reward scripts or button clicks
    /// </summary>
    public void TriggerWave()
    {
        if (animator != null)
        {
            animator.SetTrigger(hashWaveTrigger);
        }

        if (waveScript != null)
        {
            waveScript.StartWave();
        }

        // Pause idle during wave
        if (idleScript != null)
        {
            idleScript.PauseIdle();

            // Resume after wave duration
            Invoke(nameof(ResumeIdleAfterWave), waveScript != null ? 1.5f : 1.5f);
        }
    }

    private void ResumeIdleAfterWave()
    {
        if (idleScript != null && !currentListeningState)
        {
            idleScript.ResumeIdle();
        }
    }

    /// <summary>
    /// Get current listening state
    /// </summary>
    public bool IsListening => currentListeningState;

    /// <summary>
    /// Reset robot to idle state
    /// </summary>
    public void ResetToIdle()
    {
        SetListening(false);

        if (animator != null)
        {
            animator.SetBool(hashIsListening, false);
        }

        if (idleScript != null)
        {
            idleScript.ResumeIdle();
        }
    }

    private void OnValidate()
    {
        // Auto-assign in editor
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }
}
