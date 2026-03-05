using UnityEngine;
using TMPro; 
using Oculus.Voice; 

/// <summary>
/// VoiceTranscriptionToTMP is responsible for handling the voice transcription events from the Meta Voice SDK.
/// For Debugging purposes, it updates a TMP_Text component with the transcribed text.
/// It listens for partial and full transcriptions and updates the text accordingly.
/// </summary>
public class VoiceTranscriptionToTMP : MonoBehaviour
{
    [SerializeField] private TMP_Text transcriptionText; // Reference to the Debug Display on the Canvas
    [SerializeField] private AppVoiceExperience voiceExperience; // Reference to the Meta Voice SDK AppVoiceExperience component

    public VRControllerInput inputFromVR_Script;

    private void Awake()
    {
        if (voiceExperience != null)
        {
            // Add listeners for transcription events
            voiceExperience.VoiceEvents.OnPartialTranscription.AddListener(HandlePartialTranscription);
            voiceExperience.VoiceEvents.OnFullTranscription.AddListener(HandleFullTranscription);
            voiceExperience.VoiceEvents.OnStoppedListening.AddListener(HandleStoppedListening);
        }
        else
        {
            Debug.LogError("Jaydii: AppVoiceExperience is not assigned!");
        }

        if (transcriptionText == null)
        {
            Debug.LogError("Jaydii: TMP_Text is not assigned!");
        }
    }
    private void Start()
    {
        inputFromVR_Script = GetComponent<VRControllerInput>();
    }


    private void OnDestroy()
    {
        if (voiceExperience != null)
        {
            // Remove listeners to avoid memory leaks
            voiceExperience.VoiceEvents.OnFullTranscription.RemoveAllListeners();
            voiceExperience.VoiceEvents.OnPartialTranscription.RemoveAllListeners();
            voiceExperience.VoiceEvents.OnStoppedListening.RemoveListener(HandleStoppedListening);


        }
    }

    // TODO did this partial transcription work
    private void HandlePartialTranscription(string partialTranscript)
    {
        // Update TMP text with partial transcription
        transcriptionText.text = "Listening: " + partialTranscript;
        try
        {
            inputFromVR_Script.SetInputFieldText(partialTranscript);

        }
        catch (System.Exception ex)
        {

            Debug.Log("Jaydii:Error while Inputing Text to Webview: " + ex.Message);
        }
    }

    private void HandleFullTranscription(string fullTranscript)
    {
        // Update TMP text with full transcription
        transcriptionText.text = "You said: " + fullTranscript;
        Debug.Log("Jaydii: we try to Set the InputFieldText with: " + fullTranscript);
        
        try
        {
            inputFromVR_Script.SetInputFieldText(fullTranscript);

        }
        catch (System.Exception ex) {

            Debug.Log("Jaydii:Error while Inputing Text to Webview: " + ex.Message);
        }


    }

    private void HandleStoppedListening()
    {
        Debug.Log("Voice experience stopped listening/recording!");
        // You can update your UI or perform any logic you need here
        // For example:
        inputFromVR_Script.HideRecordingIcon();
    }

}
