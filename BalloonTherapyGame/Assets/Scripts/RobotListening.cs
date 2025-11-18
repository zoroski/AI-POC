using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles listening state visual effects for the robot
/// Pulses glow and color when child is vocalizing
/// Controlled by Animator bool parameter "isListening"
/// </summary>
public class RobotListening : MonoBehaviour
{
    [Header("Visual Effects")]
    [SerializeField] private Image bodyImage;
    [SerializeField] private Image glowImage;

    [Header("Pulse Settings")]
    [SerializeField] private float pulseSpeed = 2.0f;
    [SerializeField] private float glowMinAlpha = 0.2f;
    [SerializeField] private float glowMaxAlpha = 0.8f;

    [Header("Color Settings")]
    [SerializeField] private float colorShiftAmount = 0.3f;
    [SerializeField] private Color listeningTint = new Color(0.5f, 0.8f, 1.0f, 1.0f); // Cyan tint

    private bool isListening = false;
    private Color originalBodyColor;
    private Color originalGlowColor;
    private float pulseTimer = 0f;

    // Color lerp for smooth transitions
    private Color currentBodyColor;
    private Color targetBodyColor;
    private float colorLerpSpeed = 2.0f;

    private void Awake()
    {
        if (bodyImage != null)
        {
            originalBodyColor = bodyImage.color;
            currentBodyColor = originalBodyColor;
            targetBodyColor = originalBodyColor;
        }

        if (glowImage != null)
        {
            originalGlowColor = glowImage.color;
            // Start with glow invisible
            Color startColor = originalGlowColor;
            startColor.a = 0f;
            glowImage.color = startColor;
        }
    }

    private void Update()
    {
        if (isListening)
        {
            UpdateListeningEffects();
        }
        else
        {
            UpdateIdleEffects();
        }

        // Smooth color transitions
        if (bodyImage != null)
        {
            currentBodyColor = Color.Lerp(currentBodyColor, targetBodyColor, Time.deltaTime * colorLerpSpeed);
            bodyImage.color = currentBodyColor;
        }
    }

    private void UpdateListeningEffects()
    {
        pulseTimer += Time.deltaTime;

        // Pulsing glow
        if (glowImage != null)
        {
            float pulseValue = Mathf.Abs(Mathf.Sin(pulseTimer * pulseSpeed));
            float alpha = Mathf.Lerp(glowMinAlpha, glowMaxAlpha, pulseValue);

            Color glowColor = originalGlowColor;
            glowColor.a = alpha;
            glowImage.color = glowColor;
        }

        // Body color shift
        targetBodyColor = Color.Lerp(originalBodyColor, listeningTint, colorShiftAmount);
    }

    private void UpdateIdleEffects()
    {
        // Fade out glow
        if (glowImage != null)
        {
            Color currentGlow = glowImage.color;
            currentGlow.a = Mathf.Lerp(currentGlow.a, 0f, Time.deltaTime * colorLerpSpeed);
            glowImage.color = currentGlow;
        }

        // Return to original body color
        targetBodyColor = originalBodyColor;
    }

    /// <summary>
    /// Set listening state (called by animator or external scripts)
    /// </summary>
    public void SetListening(bool listening)
    {
        isListening = listening;

        if (listening)
        {
            pulseTimer = 0f;
        }
    }

    /// <summary>
    /// Get current listening state
    /// </summary>
    public bool IsListening => isListening;

    private void OnDisable()
    {
        // Reset to original state
        if (bodyImage != null)
        {
            bodyImage.color = originalBodyColor;
        }

        if (glowImage != null)
        {
            Color resetGlow = originalGlowColor;
            resetGlow.a = 0f;
            glowImage.color = resetGlow;
        }
    }
}
