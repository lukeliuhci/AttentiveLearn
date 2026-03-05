using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using Vuplex.WebView;

/// <summary>
/// ClassroomController is responsible for managing the classroom environment.
/// It handles the web view, audio, animations, and the state of the classroom.
/// It also manages the interaction with the VR controller and the eye tracking manager.
/// </summary>
public class ClassroomController : MonoBehaviour
{
    /// <summary>
    /// The WebViewController instance used to manage the web view.
    /// </summary>
    public WebViewController webviewController;
    /// <summary>
    /// The GameObject representing the teacher Avatar in the classroom.
    /// </summary>
    public GameObject teacherObject;
    /// <summary> 
    /// The EyeTrackingManager instance used to manage eye tracking.
    /// </summary>
    public EyeTrackingManager eyeTrackingManager;
    /// <summary>
    /// The InfoDisplayText instance used to manage the display of information text.
    /// </summary>
    public InfoDisplayText infoDisplayTextController;
    /// <summary>
    /// The GameObject representing the audio source for the teacher.
    /// </summary>
    private AudioSource audioSource;
    /// <summary>
    /// The Animator instance used to manage the teacher's animations.
    /// </summary>
    private Animator animator;
    /// <summary>
    /// The SlideshowController instance used to manage the slideshow.
    /// </summary>
    public SlideshowController slideshowController;
    /// <summary>
    /// gamestate is used to manage the state of the classroom. At the current iteration it is not used.
    /// </summary>
    private int gameState;
    // <summary>
    /// The GameObject representing the VR controller input.
    /// </summary>
    public VRControllerInput controllerInput;
    /// <summary>
    /// The CSV_Sender_withSocket instance used to send data to the server.
    /// </summary>
    public CSV_Sender_withSocket sender;
    /// <summary>
    /// The GameObject representing the people in the classroom.
    /// </summary>
    public GameObject people;


    // Start is called before the first frame update
    void Start()
    {
        audioSource = teacherObject.GetComponent<AudioSource>();
        animator = teacherObject.GetComponent <Animator>();
        int gameState = PlayerPrefs.GetInt("GameState", 0);
        SetupScene(gameState);
        slideshowController = GetComponent<SlideshowController>();
        slideshowController.OnSlideshowCompleted += HandleSlideshowCompletion;

    }

    public void Update()
    {
        // Option to skip to Tutoring.
        //if (OVRInput.GetDown(OVRInput.Button.PrimaryThumbstick) || Input.GetKeyDown(KeyCode.S))
        //{
        //    gameState = 2;
        //    SetupScene(gameState);
        //}
    }

    // General starting in state 0 state 1 and 2 only for debugging
    void SetupScene(int state)
    {
        /// <summary>
        /// SetupScene is responsible for setting up the classroom environment based on the current state.
        /// It handles the visibility of the web view, the audio playback, and the animations of the teacher.
        /// It also manages the eye tracking and the display of information text.
        /// </summary>
        switch (state)
        {

            case 0: // Start Experiment with text

                infoDisplayTextController.ShowReadyText();
                webviewController.HideWebview();
                playLecture(false);
                Debug.Log("Case 0");
                break;

            // Debugging Cases
            case 1: // Jump to Lecture
                webviewController.HideWebview();   
                playLecture(true);
                Debug.Log("Case 1");
                break;
            case 2: // Jump to Tutoring
                playLecture(false);
                eyeTrackingManager.StopEyeTracking_And_Logging();
                slideshowController.SkipLecture();
                
                Debug.Log("Case 2, calls StopETAL");
                break;
        }
    }

    public void playLecture(bool play_the_lecture)
    {
        /// <summary>
        /// playLecture is responsible for managing the playback of the lecture audio and the animations of the teacher.
        /// It also manages the eye tracking and the display of information text.
        /// </summary>
        
        // Handle Media and Animations 
        if (play_the_lecture)
        {
            audioSource.Play();
            slideshowController.StartLecture();
            animator.enabled = true;
            animator.speed = 1f;
            eyeTrackingManager.StartEyetracking_And_Logging();
        }
        else
        {
            audioSource.Stop();
            animator.speed = 0f;
            eyeTrackingManager.StopEyeTracking_And_Logging();
            Debug.Log("play_the_lecture calss StopET_a_L");
            
        }
    }

    void HandleSlideshowCompletion()
    {
        /// <summary>
        /// HandleSlideshowCompletion is called when the slideshow has completed.
        /// It stops the lecture audio, disables the teacher's animations, and manages the eye tracking.
        /// It also sends data to the server and reloads the web view.
        /// </summary>
        playLecture(false);
        eyeTrackingManager.StopEyeTracking_And_Logging();
        Debug.Log("Handling Event: The slideshow has finished!, call stopETandLogging");
        SendDataToServer();
        webviewController.webViewPrefab.WebView.Reload(); // Reload the web view
        infoDisplayTextController.ShowTutorExplanation();
        HidePeople();

        
    }

    public void SendDataToServer()
    {
        /// <summary>
        /// SendDataToServer is responsible for sending data to the server.
        /// It uses the CSV_Sender_withSocket instance to upload the data.
        /// </summary>
        //Debug.Log("Jaydii: Sent Data to server");
        sender.UploadCSV();
    }

    public void ShowWebView()
    {
        /// <summary>
        /// ShowWebView is responsible for displaying the web view in the classroom.
        /// It uses the WebViewController instance to manage the web view.
        /// </summary>
        webviewController.ShowWebview();
    }

    public void TellVRController_allInfoRead()
    {
        /// <summary>
        /// TellVRController_allInfoRead is responsible for notifying the VR controller that all information has been read.
        /// It uses the VRControllerInput instance to manage the interaction with the VR controller.
        /// </summary>
        controllerInput.AllInfoHasBeenRead();
    }

    private void HidePeople()
    {
        /// <summary>
        /// HidePeople is responsible for hiding the people in the classroom
        /// </summary>
        people.SetActive(false);
    }

    private void OnDestroy()
    {
        /// <summary>
        /// OnDestroy is called when the object is destroyed.
        /// It unsubscribes from the OnSlideshowCompleted event to prevent memory leaks.
        /// </summary>
        slideshowController.OnSlideshowCompleted -= HandleSlideshowCompletion;
    }


}
