using System.Collections;
using TMPro;
using UnityEngine;

public class MicrophoneTest : MonoBehaviour
{
    private string deviceName;
    private AudioClip recordedClip;
    public TMP_Text DebugText;
    public AudioSource audioSource;


    void Start()
    {
        // Check for microphone availability
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone devices found.");
            DebugText.text = "No microphone devices found.";
            return;
        }

        // Use the first available microphone device
        deviceName = Microphone.devices[0];
        Debug.Log("Microphone device found: " + deviceName);
        DebugText.text = "Microphone device found: " + deviceName;

        // Start recording
        recordedClip = Microphone.Start(deviceName, true, 10, 44100); // Record for 10 seconds at 44100Hz
        Debug.Log("Recording started...");
        DebugText.text = "Recording started...";

        // Wait for recording to complete (optional)
        // You can add a coroutine or timer to stop recording and test playback
        StartCoroutine(StopRecordingAfterDelay(10)); // Stop recording after 10 seconds
    }

    // Example coroutine to stop recording after a delay
    private IEnumerator StopRecordingAfterDelay(float delaySeconds)
    {
        yield return new WaitForSeconds(delaySeconds);
        Microphone.End(deviceName); // Stop recording
        Debug.Log("Recording stopped.");
        DebugText.text = "Recording stopped.";

        // Play back recorded audio (optional)
        

        audioSource.clip = recordedClip;
        audioSource.Play();
        Debug.Log("Playing recorded audio...");
    }
}
