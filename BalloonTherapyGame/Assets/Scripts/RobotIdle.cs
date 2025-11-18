using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles idle animation for the robot: bobbing, breathing, and blinking
/// Optimized for mobile with minimal Update calls
/// </summary>
public class RobotIdle : MonoBehaviour
{
    [Header("Bobbing Settings")]
    [SerializeField] private float bobSpeed = 1.0f;
    [SerializeField] private float bobAmount = 10.0f;

    [Header("Breathing Settings")]
    [SerializeField] private float breatheSpeed = 0.5f;
    [SerializeField] private float breatheAmount = 0.05f;

    [Header("Blinking Settings")]
    [SerializeField] private float minBlinkInterval = 3.0f;
    [SerializeField] private float maxBlinkInterval = 5.0f;
    [SerializeField] private float blinkDuration = 0.15f;

    [Header("References")]
    [SerializeField] private Image bodyImage;

    private RectTransform rectTransform;
    private Vector2 originalPosition;
    private Vector3 originalScale;
    private float nextBlinkTime;
    private bool isBlinking = false;
    private float blinkTimer = 0f;
    private Color originalColor;

    // Cached for performance
    private bool isIdleActive = true;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;
        originalScale = transform.localScale;

        if (bodyImage != null)
        {
            originalColor = bodyImage.color;
        }

        ScheduleNextBlink();
    }

    private void OnEnable()
    {
        isIdleActive = true;
        ScheduleNextBlink();
    }

    private void OnDisable()
    {
        isIdleActive = false;
        ResetToOriginal();
    }

    private void Update()
    {
        if (!isIdleActive) return;

        // Bobbing motion (up and down)
        float bobOffset = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        rectTransform.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y + bobOffset);

        // Breathing (scale)
        float breatheScale = 1.0f + (Mathf.Sin(Time.time * breatheSpeed) * breatheAmount);
        transform.localScale = originalScale * breatheScale;

        // Blinking
        HandleBlinking();
    }

    private void HandleBlinking()
    {
        if (bodyImage == null) return;

        if (!isBlinking && Time.time >= nextBlinkTime)
        {
            // Start blink
            isBlinking = true;
            blinkTimer = 0f;
        }

        if (isBlinking)
        {
            blinkTimer += Time.deltaTime;

            // Blink is a quick alpha fade
            float blinkProgress = blinkTimer / blinkDuration;

            if (blinkProgress < 0.5f)
            {
                // Closing eyes (fade to darker)
                float alpha = Mathf.Lerp(1f, 0.6f, blinkProgress * 2f);
                bodyImage.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            }
            else
            {
                // Opening eyes (fade back to normal)
                float alpha = Mathf.Lerp(0.6f, 1f, (blinkProgress - 0.5f) * 2f);
                bodyImage.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            }

            if (blinkTimer >= blinkDuration)
            {
                // Blink complete
                isBlinking = false;
                bodyImage.color = originalColor;
                ScheduleNextBlink();
            }
        }
    }

    private void ScheduleNextBlink()
    {
        nextBlinkTime = Time.time + Random.Range(minBlinkInterval, maxBlinkInterval);
    }

    private void ResetToOriginal()
    {
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = originalPosition;
        }

        if (transform != null)
        {
            transform.localScale = originalScale;
        }

        if (bodyImage != null)
        {
            bodyImage.color = originalColor;
        }
    }

    /// <summary>
    /// Pause idle animations (called when other animations are active)
    /// </summary>
    public void PauseIdle()
    {
        isIdleActive = false;
    }

    /// <summary>
    /// Resume idle animations
    /// </summary>
    public void ResumeIdle()
    {
        isIdleActive = true;
    }
}
