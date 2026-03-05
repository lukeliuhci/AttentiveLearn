using TMPro;
using UnityEngine;
using Vuplex.WebView;

/// <summary>
/// Handles the input from the VR controller.
/// It manages the activation of the Wit AI, the sending of messages, and the scrolling of the chat window.
/// </summary>
public class VRControllerInput : MonoBehaviour
{
    public WebViewPrefab webViewPrefab; // Assign in the Unity Inspector
    public EyeTrackingLogger eyeTrackingLogger;
    public EyeTrackingManager eyeTrackingManager;
    public CSV_Sender_withSocket sender;
    public WitActivation witAI;
    public InfoDisplayText infoDisplayScript;

    [SerializeField] private TMP_Text status_Field;
    private bool readAllInfoText = false;
    public GameObject RecordingVisualizer;



    void Update()
    {
        /// <summary>
        /// Handles the input from the VR controller.
        /// It manages the activation of the Wit AI, the sending of messages, and the scrolling of the chat window.
        /// </summary>
        
       
        // Enable Voice Input: Button A
        if (OVRInput.GetDown(OVRInput.Button.One) || Input.GetKeyDown(KeyCode.Space))
        {
            // Only start Voice Activation after all info has been read
            if (readAllInfoText)
            {
                Debug.Log("*** Controller A to Start Wit AI ***");
                witAI.ActivateWit();
                RecordingVisualizer.SetActive(true);
            }
        }

        //Stop Logging Eyetracking and upload CSV: Button X
        //if (OVRInput.GetDown(OVRInput.Button.Three) || Input.GetKeyDown(KeyCode.L))
        //{
        //    //webViewPrefab.WebView.ExecuteJavaScript("document.dispatchEvent(new Event('startVoiceInputFromVR'));");

        //    eyeTrackingManager.StopEyeTracking_And_Logging();
        //    sender.UploadCSV();


        //}

        // SendInput: Button B
        if (OVRInput.GetDown(OVRInput.Button.Two) || Input.GetKeyDown(KeyCode.P))
        {
            webViewPrefab.WebView.ExecuteJavaScript("sendMessageFromVR()");
            Debug.Log("Sending with sendMessageFromVR()");
            // Give a Hint that Microphone is Active Currently OR just show a transcript of what currently is said.
        }


        // [Stick]: Scroll Window
        
        if (OVRInput.Get(OVRInput.Button.PrimaryThumbstickUp) || OVRInput.Get(OVRInput.Button.SecondaryThumbstickUp))
        {
            // Scroll up by 5px
            webViewPrefab.WebView.ExecuteJavaScript("document.getElementById(\"chat-messages\").scrollBy(0, -10);");
            Debug.Log("Jaydii: Scroll Up.");
        }
        else if (OVRInput.Get(OVRInput.Button.PrimaryThumbstickDown) || OVRInput.Get(OVRInput.Button.SecondaryThumbstickDown))
        {
            // Scroll down by 5px
            webViewPrefab.WebView.ExecuteJavaScript("document.getElementById(\"chat-messages\").scrollBy(0, 10);");
            Debug.Log("Jaydii: Scroll Down.");
        }


    }


    // Put {text} inside the WebApps Text Input field 
    public void SetInputFieldText(string text)
    {
        /// <summary>
        /// SetInputFieldText is responsible for setting the text in the input field of the web app.
        /// It escapes single quotes in the text to avoid breaking the JavaScript.
        /// It then executes JavaScript to set the input field value.
        /// </summary>
        // Escape single quotes in the text to avoid breaking the JavaScript
        string escapedText = text.Replace("'", "\\'");
        Debug.Log("Jaydii: The Escaped text for the input field looks like: " + escapedText);
        // Execute JavaScript to set the input field value
        webViewPrefab.WebView.ExecuteJavaScript(
            $"document.getElementById('messageInput').value = '{escapedText}';"
        );
    }

    public void AllInfoHasBeenRead()
    {
        readAllInfoText = true;
    }

    public void HideRecordingIcon()
    {
        RecordingVisualizer.SetActive(false);
    }
}
