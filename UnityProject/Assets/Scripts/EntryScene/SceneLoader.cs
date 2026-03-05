using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// SceneLoader class is responsible for handling the initial scene of the experiment.
/// It shows introductory texts and waits for the user to press A to continue.
/// The user can also press B to skip the introductory part and start part 2.
/// The class also handles the logic for loading the main scene.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private TextMeshProUGUI continueInfoText;
    [SerializeField] private GameObject buttons;
    [SerializeField] private GameObject textFields;
    private bool experimentStarted = false;
    private bool readAllInfomartion = false;

    //private AsyncOperation asyncLoad; // Needed to preload the next scene

    private string[] infoTexts = new string[] {
    "Welcome to this VR Classroom Experiment. \nPlease follow all instructions carefully.",
    "This experiment will simulate a Classroom in Virtual Reality.",
    "You will hear the beginning of Bayesian Data Analysis lecture. \nTry to pay attention.",
    "At the end of the lecture the system will try to help you understand the topic better.",
    "After that we will take a short quiz to see how much your understanding improved.",
    "Don't worry about your results. They are solely for the evaluation of the system i built."
    };

    private string[] continueInfo = new string[]
    {
        "Press A to continue."
    };

    private int currentTextIndex = 0;

        /// <summary>
        /// The Start method is called when the script is loaded, and initializes the scene loader.
        /// If the scene name is not set, it defaults to "BDA Part UNO". It also starts preloading the
        /// next scene, but this is deactivated in the debug process.
        /// </summary>
    public void Start()
    {

        // default scene to load
        if (sceneName == null)
        {
            sceneName = "BDA Part UNO";
        }
        else
        {
            // [DEBUG Functionality] Deactivated in the Debug Process
            // Begin preloading the next scene
            //asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            //asyncLoad.allowSceneActivation = false;
        }
    }

/// <summary>
/// Handles user input to control the flow of the experiment.
/// - Button A: Starts the experiment, shows the next info text, or loads the main scene (Part 1).
/// - Button B: Skips the intro and info texts, starts Part 2, and sets the game state.
/// - Stick Press: Debug functionality to skip the lecture.
/// Supports both controller buttons and keyboard keys for in editor testing (A and B).
/// </summary>

    public void Update()
    {
        // Button A: Start [E]xperiment from Beginning 
        // Button A: Show Next Info Text
        // Button A: After that, confirm loading next scene (Part 1)
        // Works for Controller Button and Keyboard Key A
        if (OVRInput.GetDown(OVRInput.Button.One) || Input.GetKeyDown(KeyCode.A))
        {
            if (!experimentStarted)
            {
                StartExperiment();
          
            }
            else if (!readAllInfomartion) 
            {
                ShowNextInfoText();
            }
            else
            {
                sceneName = "BDA Part UNO";
                LoadMainScene();
            }

            
            
        }

        // Button B: Start Part 2 and skip Info Texts
        if (OVRInput.GetDown(OVRInput.Button.Two) || Input.GetKeyDown(KeyCode.B))
        {
            //SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
            sceneName = "BDA Part Dos";
            textFields.SetActive(true);
            PlayerPrefs.SetInt("GameState", 0);
            buttons.SetActive(false);
            LoadMainScene();
        }

        //[DEBUG Functionality]
        // Stick Press: [Skip] Lecture
        if (OVRInput.GetDown(OVRInput.Button.PrimaryThumbstick) || Input.GetKeyDown(KeyCode.S))
        {
            //SkipLecture();
        }
    }


    public void ShowNextInfoText()
    {
        if (currentTextIndex < infoTexts.Length - 1)
        {
            infoText.text = infoTexts[currentTextIndex];
            currentTextIndex++;
            
        }
        else
        {
            // Show the "Ready to start lecture?" prompt
            infoText.text = "Are you ready to start the lecture?";
            readAllInfomartion = true;
        }
    }


    public void StartExperiment()
    {
        experimentStarted = true;
        PlayerPrefs.SetInt("GameState", 0);
        buttons.SetActive(false);
        textFields.SetActive(true);
    }

    public void JumpToLecture()
    {
        PlayerPrefs.SetInt("GameState", 1);
        LoadMainScene();
    }

    public void SkipLecture()
    {
        PlayerPrefs.SetInt("GameState", 2);
        LoadMainScene();
    }

    private void LoadMainScene()
    {
        infoText.text = "Loading ...";

     
        // Unload current scene first
        SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());

        // Load new scene
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single); // Use LoadSceneMode.Single


        //ActivatePreloadedScene();
        
        Debug.Log("JayDii: Load " + sceneName);
    }

    //public void ActivatePreloadedScene()
    //{
    //    asyncLoad.allowSceneActivation = true;
    //}
}
