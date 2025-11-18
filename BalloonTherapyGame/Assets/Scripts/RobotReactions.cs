using UnityEngine;
using System.Collections;

public class RobotReactions : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private Animator robotAnimator;

    [Header("Reaction Thresholds")]
    [SerializeField] private float encourageThreshold = 0.3f;
    [SerializeField] private float excitedThreshold = 0.6f;
    [SerializeField] private float worriedThreshold = 0.85f;

    [Header("Audio")]
    [SerializeField] private AudioClip[] encouragingSounds;
    [SerializeField] private AudioClip[] excitedSounds;
    [SerializeField] private AudioClip[] worriedSounds;
    [SerializeField] private AudioClip celebrationSound;
    [SerializeField] private AudioSource audioSource;

    private string currentState = "Idle";
    private float lastReactionTime = 0f;
    private float reactionCooldown = 2f;

    private void Start()
    {
        if (robotAnimator == null)
            robotAnimator = GetComponent<Animator>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void ReactToInflation(float progress)
    {
        string newState = DetermineState(progress);

        if (newState != currentState && Time.time - lastReactionTime > reactionCooldown)
        {
            currentState = newState;
            PlayReaction(currentState);
            lastReactionTime = Time.time;
        }

        // Update animator parameters
        robotAnimator?.SetFloat("BalloonProgress", progress);
    }

    private string DetermineState(float progress)
    {
        if (progress >= worriedThreshold)
            return "Worried";
        else if (progress >= excitedThreshold)
            return "Excited";
        else if (progress >= encourageThreshold)
            return "Encouraging";
        else
            return "Idle";
    }

    private void PlayReaction(string state)
    {
        robotAnimator?.SetTrigger(state);

        AudioClip[] soundArray = null;

        switch (state)
        {
            case "Encouraging":
                soundArray = encouragingSounds;
                break;
            case "Excited":
                soundArray = excitedSounds;
                break;
            case "Worried":
                soundArray = worriedSounds;
                break;
        }

        if (soundArray != null && soundArray.Length > 0 && audioSource != null)
        {
            AudioClip clip = soundArray[Random.Range(0, soundArray.Length)];
            audioSource.PlayOneShot(clip);
        }
    }

    public void ReactToPop()
    {
        robotAnimator?.SetTrigger("Celebrate");

        if (celebrationSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(celebrationSound);
        }
    }

    public void ResetRobot()
    {
        currentState = "Idle";
        robotAnimator?.SetTrigger("Reset");
    }
}
