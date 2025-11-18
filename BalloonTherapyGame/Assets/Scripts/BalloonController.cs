using UnityEngine;
using System.Collections;

public class BalloonController : MonoBehaviour
{
    [Header("Inflation Settings")]
    [SerializeField] private float minScale = 0.3f;
    [SerializeField] private float maxScale = 2.5f;
    [SerializeField] private float inflationSpeed = 0.5f;
    [SerializeField] private float deflationSpeed = 0.2f;

    [Header("Pop Settings")]
    [SerializeField] private float popScale = 2.2f;
    [SerializeField] private float wobbleIntensity = 10f;
    [SerializeField] private float wobbleSpeed = 15f;

    [Header("References")]
    [SerializeField] private Animator balloonAnimator;
    [SerializeField] private ParticleSystem popParticles;

    [Header("Audio")]
    [SerializeField] private AudioClip inflateSound;
    [SerializeField] private AudioClip popSound;
    [SerializeField] private AudioSource audioSource;

    private float currentScale;
    private bool isPopped = false;
    private bool isInflating = false;
    private Vector3 originalScale;
    private Coroutine wobbleCoroutine;

    public float InflationProgress => Mathf.InverseLerp(minScale, maxScale, currentScale);
    public bool IsPopped => isPopped;

    private void Start()
    {
        originalScale = transform.localScale;
        currentScale = minScale;
        transform.localScale = originalScale * currentScale;

        if (balloonAnimator == null)
            balloonAnimator = GetComponent<Animator>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void Inflate(float intensity)
    {
        if (isPopped) return;

        isInflating = true;
        currentScale += inflationSpeed * intensity * Time.deltaTime;
        currentScale = Mathf.Clamp(currentScale, minScale, maxScale);

        UpdateScale();

        // Play inflate sound
        if (!audioSource.isPlaying && inflateSound != null)
        {
            audioSource.clip = inflateSound;
            audioSource.loop = true;
            audioSource.Play();
        }

        // Check if should pop
        if (currentScale >= popScale)
        {
            Pop();
        }
        else if (currentScale >= popScale * 0.85f)
        {
            // Start wobbling when close to popping
            if (wobbleCoroutine == null)
            {
                wobbleCoroutine = StartCoroutine(WobbleBalloon());
            }

            balloonAnimator?.SetBool("NearPop", true);
        }
    }

    public void Deflate()
    {
        if (isPopped || !isInflating) return;

        isInflating = false;
        currentScale -= deflationSpeed * Time.deltaTime;
        currentScale = Mathf.Clamp(currentScale, minScale, maxScale);

        UpdateScale();

        // Stop inflate sound
        if (audioSource.isPlaying && audioSource.clip == inflateSound)
        {
            audioSource.Stop();
        }

        // Stop wobbling if deflating below threshold
        if (currentScale < popScale * 0.85f)
        {
            if (wobbleCoroutine != null)
            {
                StopCoroutine(wobbleCoroutine);
                wobbleCoroutine = null;
                transform.rotation = Quaternion.identity;
            }

            balloonAnimator?.SetBool("NearPop", false);
        }
    }

    private void UpdateScale()
    {
        transform.localScale = originalScale * currentScale;
    }

    private IEnumerator WobbleBalloon()
    {
        while (!isPopped)
        {
            float wobble = Mathf.Sin(Time.time * wobbleSpeed) * wobbleIntensity * (currentScale / maxScale);
            transform.rotation = Quaternion.Euler(0, 0, wobble);
            yield return null;
        }
    }

    public void Pop()
    {
        if (isPopped) return;

        isPopped = true;

        // Stop wobble
        if (wobbleCoroutine != null)
        {
            StopCoroutine(wobbleCoroutine);
        }

        // Play pop animation
        balloonAnimator?.SetTrigger("Pop");

        // Play pop sound
        if (popSound != null && audioSource != null)
        {
            audioSource.loop = false;
            audioSource.PlayOneShot(popSound);
        }

        // Spawn particles
        if (popParticles != null)
        {
            popParticles.transform.position = transform.position;
            popParticles.Play();
        }

        // Hide balloon
        StartCoroutine(HideBalloonAfterPop());
    }

    private IEnumerator HideBalloonAfterPop()
    {
        yield return new WaitForSeconds(0.2f);
        gameObject.SetActive(false);
    }

    public void ResetBalloon()
    {
        isPopped = false;
        isInflating = false;
        currentScale = minScale;
        transform.localScale = originalScale * currentScale;
        transform.rotation = Quaternion.identity;
        gameObject.SetActive(true);

        if (wobbleCoroutine != null)
        {
            StopCoroutine(wobbleCoroutine);
            wobbleCoroutine = null;
        }

        balloonAnimator?.SetBool("NearPop", false);

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}
