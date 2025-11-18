using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class BalloonGameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MicrophoneInput microphoneInput;
    [SerializeField] private BalloonController balloonController;
    [SerializeField] private RobotReactions robotReactions;
    [SerializeField] private ConfettiSpawner confettiSpawner;

    [Header("UI References")]
    [SerializeField] private Slider volumeBar;
    [SerializeField] private Image microphoneIndicator;
    [SerializeField] private TextMeshProUGUI encouragementText;
    [SerializeField] private Button restartButton;

    [Header("Encouragement Messages")]
    [SerializeField] private string[] startMessages = { "Blow into the microphone!", "Make some noise!", "Let's inflate the balloon!" };
    [SerializeField] private string[] encouragingMessages = { "Keep going!", "You're doing great!", "Blow harder!" };
    [SerializeField] private string[] almostThereMessages = { "Almost there!", "Just a bit more!", "So close!" };
    [SerializeField] private string[] popMessages = { "POP! Amazing!", "Great job!", "You did it!" };

    [Header("Settings")]
    [SerializeField] private float micIndicatorPulseSpeed = 2f;
    [SerializeField] private Color speakingColor = Color.green;
    [SerializeField] private Color silentColor = Color.gray;

    private GameState currentState = GameState.Ready;
    private float messageTimer = 0f;
    private float messageDuration = 3f;

    private enum GameState
    {
        Ready,
        Playing,
        Popped,
        Celebrating
    }

    private void Start()
    {
        // Set target frame rate for mobile
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        #if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
        }
        #endif

        InitializeGame();
        restartButton.onClick.AddListener(RestartGame);
        ShowMessage(startMessages[Random.Range(0, startMessages.Length)]);
    }

    private void InitializeGame()
    {
        if (microphoneInput == null)
            microphoneInput = FindObjectOfType<MicrophoneInput>();

        if (balloonController == null)
            balloonController = FindObjectOfType<BalloonController>();

        if (robotReactions == null)
            robotReactions = FindObjectOfType<RobotReactions>();

        if (confettiSpawner == null)
            confettiSpawner = FindObjectOfType<ConfettiSpawner>();

        currentState = GameState.Ready;
        restartButton.gameObject.SetActive(false);
    }

    private void Update()
    {
        UpdateMicrophoneIndicator();
        UpdateVolumeBar();

        switch (currentState)
        {
            case GameState.Ready:
            case GameState.Playing:
                HandlePlaying();
                break;
            case GameState.Popped:
                // Wait for celebration to finish
                break;
        }

        UpdateEncouragementText();
    }

    private void HandlePlaying()
    {
        if (!microphoneInput.IsMicrophoneActive)
            return;

        if (balloonController.IsPopped)
        {
            OnBalloonPopped();
            return;
        }

        if (microphoneInput.IsSpeaking)
        {
            currentState = GameState.Playing;
            float volume = microphoneInput.CurrentVolume;
            balloonController.Inflate(volume);
            robotReactions.ReactToInflation(balloonController.InflationProgress);

            // Show encouraging messages
            if (messageTimer <= 0f)
            {
                ShowEncouragementBasedOnProgress();
                messageTimer = messageDuration;
            }
        }
        else
        {
            balloonController.Deflate();
        }
    }

    private void ShowEncouragementBasedOnProgress()
    {
        float progress = balloonController.InflationProgress;

        if (progress >= 0.8f)
        {
            ShowMessage(almostThereMessages[Random.Range(0, almostThereMessages.Length)]);
        }
        else if (progress >= 0.3f)
        {
            ShowMessage(encouragingMessages[Random.Range(0, encouragingMessages.Length)]);
        }
    }

    private void OnBalloonPopped()
    {
        if (currentState == GameState.Popped)
            return;

        currentState = GameState.Popped;

        // Show celebration
        ShowMessage(popMessages[Random.Range(0, popMessages.Length)]);
        robotReactions.ReactToPop();

        // Spawn confetti
        if (confettiSpawner != null)
        {
            confettiSpawner.SpawnConfetti(balloonController.transform.position);
        }

        // Show restart button after delay
        StartCoroutine(ShowRestartButtonAfterDelay(2f));
    }

    private IEnumerator ShowRestartButtonAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        restartButton.gameObject.SetActive(true);
        currentState = GameState.Celebrating;
    }

    private void UpdateMicrophoneIndicator()
    {
        if (microphoneIndicator == null)
            return;

        if (microphoneInput.IsSpeaking)
        {
            // Pulse when speaking
            float pulse = (Mathf.Sin(Time.time * micIndicatorPulseSpeed) + 1f) / 2f;
            microphoneIndicator.color = Color.Lerp(speakingColor, Color.white, pulse);
        }
        else
        {
            microphoneIndicator.color = silentColor;
        }
    }

    private void UpdateVolumeBar()
    {
        if (volumeBar == null)
            return;

        volumeBar.value = Mathf.Lerp(volumeBar.value, microphoneInput.CurrentVolume, Time.deltaTime * 5f);
    }

    private void ShowMessage(string message)
    {
        if (encouragementText != null)
        {
            encouragementText.text = message;
            encouragementText.gameObject.SetActive(true);
        }
    }

    private void UpdateEncouragementText()
    {
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;

            if (messageTimer <= 0f && currentState != GameState.Popped)
            {
                encouragementText.gameObject.SetActive(false);
            }
        }
    }

    public void RestartGame()
    {
        currentState = GameState.Ready;
        balloonController.ResetBalloon();
        robotReactions.ResetRobot();
        confettiSpawner.ClearConfetti();
        restartButton.gameObject.SetActive(false);
        ShowMessage(startMessages[Random.Range(0, startMessages.Length)]);
        messageTimer = messageDuration;
    }

    private void OnDestroy()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(RestartGame);
        }
    }
}
