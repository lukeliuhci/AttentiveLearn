using TMPro;
using UnityEngine;

/// <summary>
/// Shows a Display of Information:
/// 1. Ask the player if he is ready when classroom scene is loaded
/// 2. After lecture: Gives a short explanation of the Interaction with the VR Tutor
/// </summary>
public class InfoDisplayText : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private GameObject infoPanel;
    [SerializeField] private ClassroomController classroomController;

    private string[] infoTexts = new string[] {
    "Great Job!\r\nYou finished the lecture!",
    "In the next step the Tutor AI will try to help you understand the current things you learned a bit better.",
    "To interact with the Tutor AI use the �A� button and dictate your input loud and clearly.",
    "Then if you want to send it to the Tutor AI press �B�. If you want to rephrase your input just press �A� again.",
    "You can scroll the chat window with the Stick next to the Buttons.",
    "One more thing! If at any point you want to stop using the VR Tutor you can switch to another Device."
    };

    private string readyText = "Are you ready to start the lecture?";
    

    private int currentTextIndex;
    private bool isReady = false;
    public bool readAllInfo = false;
    public bool panelIsOnScreen = false; // If Panel Not on Screen Update() here is skipped.

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Only handle Panel when displayed
        if (panelIsOnScreen)
        /// <summary>
        /// Handles the input for the InfoDisplayText.
        /// If the panel is on screen, it checks for input from the user.
        /// If the user presses the "A" button or the "N" key, it will either show the next info text or start the lecture.
        /// </summary>
        {
            if (OVRInput.GetDown(OVRInput.Button.One) || Input.GetKeyDown(KeyCode.N))
            {
                if (!isReady)
                {
                    isReady = true;
                    ShowInfoPanel(false);
                    classroomController.playLecture(true);

                }
                else if (readAllInfo)
                {
                    // Enable Webview
                    classroomController.ShowWebView();
                    // Load URL again?
                    // Disable
                    ShowInfoPanel(false);
                    classroomController.TellVRController_allInfoRead();
                }
                else
                {
                    ShowNextInfoText();
                }

            }
        }

    }

    public void ShowNextInfoText()
    {
        /// <summary>
        /// Shows the next info text in the info panel.
        /// If all info texts have been shown, it will show the "Ready to start lecture?" prompt.
        /// </summary>
        if (currentTextIndex < infoTexts.Length - 1)
        {
            
            infoText.text = infoTexts[currentTextIndex];
            currentTextIndex++;
        }
        else
        {
            // Show the "Ready to start lecture?" prompt
            infoText.text = "Are you ready? Please look to your right and follow the instructions of the tutor.";
            readAllInfo = true;
        }
    }

    public void ShowReadyText()
    {
        /// <summary>
        /// Shows the ready text in the info panel.
        /// </summary>
        ShowInfoPanel(true);
        infoText.text = readyText;
    }

    public void ShowTutorExplanation()
    {
        /// <summary>
        /// Shows the tutor explanation text in the info panel.
        /// </summary>
        ShowInfoPanel(true);
        ShowNextInfoText();
    }

    // Controls the Visibility of the Info Panel 
    private void ShowInfoPanel(bool active)
    {
        /// <summary>
        /// Shows or hides the info panel based on the active parameter.
        /// </summary>
        if (active)
        {
            infoPanel.SetActive(true);
            panelIsOnScreen = true;
        }

        if (!active)
        {
            infoPanel.SetActive(false);
            panelIsOnScreen = false;
            
        }
    }
}
