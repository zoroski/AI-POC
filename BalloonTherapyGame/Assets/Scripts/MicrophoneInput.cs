using UnityEngine;
using System.Collections;

public class MicrophoneInput : MonoBehaviour
{
    [Header("Microphone Settings")]
    [SerializeField] private string microphoneDevice = null;
    [SerializeField] private int sampleWindow = 128;
    [SerializeField] private int frequency = 44100;

    [Header("Volume Settings")]
    [SerializeField] private float volumeMultiplier = 100f;
    [SerializeField] private float smoothTime = 0.1f;
    [SerializeField] private float volumeThreshold = 0.01f;

    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = false;

    private AudioClip microphoneClip;
    private float currentVolume = 0f;
    private float targetVolume = 0f;
    private float volumeVelocity = 0f;
    private bool isMicrophoneActive = false;

    public float CurrentVolume => currentVolume;
    public bool IsSpeaking => currentVolume > volumeThreshold;
    public bool IsMicrophoneActive => isMicrophoneActive;

    private void Start()
    {
        StartMicrophone();
    }

    public void StartMicrophone()
    {
        if (Microphone.devices.Length > 0)
        {
            if (string.IsNullOrEmpty(microphoneDevice))
            {
                microphoneDevice = Microphone.devices[0];
            }

            microphoneClip = Microphone.Start(microphoneDevice, true, 1, frequency);
            isMicrophoneActive = true;

            // Wait for microphone to start
            StartCoroutine(WaitForMicrophoneStart());
        }
        else
        {
            Debug.LogError("No microphone devices found!");
            isMicrophoneActive = false;
        }
    }

    private IEnumerator WaitForMicrophoneStart()
    {
        while (!(Microphone.GetPosition(microphoneDevice) > 0))
        {
            yield return null;
        }

        if (showDebugInfo)
        {
            Debug.Log("Microphone started successfully");
        }
    }

    public void StopMicrophone()
    {
        if (isMicrophoneActive && Microphone.IsRecording(microphoneDevice))
        {
            Microphone.End(microphoneDevice);
            isMicrophoneActive = false;
        }
    }

    private void Update()
    {
        if (isMicrophoneActive && microphoneClip != null)
        {
            targetVolume = GetAverageVolume() * volumeMultiplier;
            currentVolume = Mathf.SmoothDamp(currentVolume, targetVolume, ref volumeVelocity, smoothTime);
            currentVolume = Mathf.Clamp01(currentVolume);

            if (showDebugInfo && IsSpeaking)
            {
                Debug.Log($"Volume: {currentVolume:F3}");
            }
        }
    }

    private float GetAverageVolume()
    {
        float[] data = new float[sampleWindow];
        int microphonePosition = Microphone.GetPosition(microphoneDevice) - (sampleWindow + 1);

        if (microphonePosition < 0)
            return 0f;

        microphoneClip.GetData(data, microphonePosition);

        float sum = 0f;
        for (int i = 0; i < sampleWindow; i++)
        {
            sum += Mathf.Abs(data[i]);
        }

        return sum / sampleWindow;
    }

    private void OnDestroy()
    {
        StopMicrophone();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            StopMicrophone();
        }
        else
        {
            StartMicrophone();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            StopMicrophone();
        }
        else if (hasFocus && gameObject.activeInHierarchy)
        {
            StartMicrophone();
        }
    }
}
