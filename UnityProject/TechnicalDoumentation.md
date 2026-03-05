# Table of Contents
- [Noteworthy Gameobjects](#noteworthy-gameobjects)
    - [EyeTrackManager Gameobject](#eyetrackmanager-gameobject)
    - [DataManager Gameobject](#datamanager-gameobject)
- [Scripts](#scripts)
    - [SceneLoader (Unity C#)](#sceneloader-unity-c)
    - [ClassroomController (Unity C#)](#classroomcontroller-unity-c)
    - [InfoDisplayText (Unity C#)](#infodisplaytext-unity-c)
    - [SlideshowController (Unity C#)](#slideshowcontroller-unity-c)
    - [EyeTrackingManager (Unity C#)](#eyetrackingmanager-unity-c)
    - [EyeTrackingLogger (Unity C#)](#eyetrackinglogger-unity-c)
    - [CSV_Sender_withSocket (Unity C#)](#csv_sender_withsocket-unity-c)
    - [VRControllerInput (Unity C#)](#vrcontrollerinput-unity-c)
    - [VoiceTranscriptionToTMP (Unity C#)](#voicetranscriptiontotmp-unity-c)
    - [WebViewController (Unity C#)](#webviewcontroller-unity-c)
    - [WitActivation (Unity C#)](#witactivation-unity-c)



# Noteworthy Gameobjects

## EyeTrackManager Gameobject
- **Location** OVRCameraRig \ TrackingSpace \ LeftEyeAnchor
- **Attached Scritps** OVR Eye Gaze, EyeTrackingManager
- **Responsibility** Handles Gaze and Position Tracking.

## DataManager Gameobject
- **Location** \
- **Attached Scritps** ClassroomController, EyeTrackingLogger, CSV_Sender, SlideshowController, InfoDiplayText
- **Responsibility** Handles everything related to Data and the Slideshow 


# Scripts

## SceneLoader (Unity C#)

The `SceneLoader` class manages the initial scene of the VR experiment, displaying introductory information and handling user input to control scene transitions.

### Responsibilities

- **Intro Sequence:** Shows a series of introductory texts to the user.
- **User Input:** Waits for the user to press A to continue through the intro or B to skip to part 2.
- **Scene Management:** Loads the appropriate main scene based on user input.
- **State Tracking:** Tracks whether the experiment has started and if all information has been read.

### Key Fields

- `sceneName`: Name of the scene to load.
- `infoText`, `continueInfoText`: UI elements for displaying information.
- `buttons`, `textFields`: UI GameObjects for user interaction.
- `experimentStarted`: Tracks if the experiment has started.
- `readAllInfomartion`: Tracks if all intro info has been read.
- `infoTexts`: Array of intro messages.
- `currentTextIndex`: Tracks which intro message is currently shown.

### Main Methods

- `Start()`: Initializes the scene loader and sets the default scene name.
- `Update()`: Handles user input (A/B/S keys or controller buttons) to progress, skip, or debug the intro.
- `ShowNextInfoText()`: Displays the next intro message or prompts to start the lecture.
- `StartExperiment()`: Begins the experiment and updates UI state.
- `LoadMainScene()`: Loads the selected main scene and unloads the current one.

Only for debugging:
- `JumpToLecture()`: Skips to the lecture
- `SkipLecture()`: Skips the lecture and advances the state to tutoring.

---

## ClassroomController (Unity C#)

The `ClassroomController` class manages the VR classroom environment, coordinating the web view, teacher avatar, eye tracking, slideshow, and user interactions.

### Responsibilities

- **Web View:** Show/hide web content via `WebViewController`.
- **Teacher Avatar:** Control audio and animations for the teacher.
- **Eye Tracking:** Start/stop eye tracking and logging.
- **Slideshow:** Manage lecture slides and handle completion events.
- **Info Display:** Show instructions or information to the user.
- **VR Controller:** Notify when all info has been read.
- **Data Upload:** Send collected data to a server.
- **Classroom State:** Set up the environment based on the current state.

### Key Fields

- `webviewController`: Manages the web view.
- `teacherObject`: Teacher avatar GameObject.
- `eyeTrackingManager`: Handles eye tracking.
- `infoDisplayTextController`: Manages info text display.
- `audioSource`: Plays teacher audio.
- `animator`: Controls teacher animations.
- `slideshowController`: Manages slideshow flow.
- `controllerInput`: Handles VR controller input.
- `sender`: Sends data to the server.
- `people`: Represents people in the classroom.

### Main Methods

- `Start()`: Initializes components and sets up the scene.
- `SetupScene(int state)`: Configures the classroom for the given state.
- `playLecture(bool)`: Starts/stops lecture audio, animations, and eye tracking.
- `HandleSlideshowCompletion()`: Handles actions after slideshow ends.
- `SendDataToServer()`: Uploads data to the server.
- `ShowWebView()`: Displays the web view.
- `TellVRController_allInfoRead()`: Notifies VR controller that info is read.
- `HidePeople()`: Hides people in the classroom.
- `OnDestroy()`: Cleans up event subscriptions.

---

## InfoDisplayText (Unity C#)

The `InfoDisplayText` class manages the display of informational messages to the user in the VR classroom, including readiness prompts and instructions for interacting with the VR Tutor.

### Responsibilities

- **Ready Prompt:** Asks the user if they are ready when the classroom scene loads.
- **Tutor Instructions:** Displays step-by-step instructions for interacting with the VR Tutor after the lecture.
- **Panel Management:** Controls the visibility and content of the info panel.
- **User Input:** Handles input to progress through messages or start the lecture.

### Key Fields

- `infoText`: UI element for displaying messages.
- `infoPanel`: The panel GameObject for showing info.
- `classroomController`: Reference to the main classroom controller.
- `infoTexts`: Array of instructional messages.
- `readyText`: Prompt shown before starting.
- `currentTextIndex`: Tracks the current message.
- `isReady`, `readAllInfo`, `panelIsOnScreen`: State flags for user readiness and panel visibility.

### Main Methods

- `ShowNextInfoText()`: Shows the next instructional message or readiness prompt.
- `ShowReadyText()`: Displays the initial ready prompt.
- `ShowTutorExplanation()`: Starts the sequence of tutor instructions.
- `ShowInfoPanel(bool)`: Shows or hides the info panel.
- `Update()`: Handles user input to progress through messages or start the lecture.

---

## SlideshowController (Unity C#)

The `SlideshowController` class manages the automatic display and timing of slides and sections during a VR lecture, and signals when the slideshow is complete.

### Responsibilities

- **Slide Management:** Automatically switches slides based on timing or user input.
- **Section Tracking:** Tracks and updates the current section for eye tracking purposes.
- **Event Notification:** Triggers an event when the slideshow is finished.
- **Debugging:** Provides debug information about the current slide, section, and timers.

### Key Fields

- `imageDisplay`: UI element for showing slide images.
- `pdfPages`: Array of slide textures.
- `slideDurationTimes`: Custom display times for each slide.
- `sectionNames`, `sectionDuarationTimes`: Names and durations for each section.
- `currentSlideIndex`, `currentSectionIndex`: Track current slide and section.
- `lectureOngoing`, `slideshowCompleted`: State flags for slideshow progress.
- `OnSlideshowCompleted`: Event triggered when all slides are shown.
- `eyeTrackingManager`: Updates eye tracking with the current section.

### Main Methods

- `Start()`: Initializes the slideshow and checks configuration.
- `Update()`: Handles timing and transitions between slides and sections.
- `StartLecture()`: Begins the slideshow and sets the first slide/section.
- `NextSlide()`: Advances to the next slide or triggers completion if finished.
- `PreviousSlide()`: Moves to the previous slide.
- `ShowSlide(int)`: Displays a specific slide by index.
- `SkipLecture()`: Debug function to skip the lecture.
- `TriggerSlideshowCompleted()`: Fires the completion event and logs details.

---

## EyeTrackingManager (Unity C#)

The `EyeTrackingManager` class manages eye tracking functionality in the VR classroom, including gaze direction, raycasting for area-of-interest detection, and logging.

### Responsibilities

- **Eye Tracking Control:** Enables or disables eye tracking and logging.
- **Raycasting:** Periodically casts rays from the user's eye gaze to detect hits on specific classroom layers (e.g., teacher, slide areas).
- **Event Notification:** Invokes events when the user's gaze hits a specific layer or area of interest.
- **Section Tracking:** Associates gaze data with the current lecture section for analysis.
- **Debugging:** Provides debug output for gaze and hit detection.

### Key Fields

- `eyeGazeLeft`, `eyeGazeRight`: OVREyeGaze components for tracking eye direction.
- `SphereEyeGazeHelper`: Visual helper for gaze direction.
- `eyeTrackingLogger`: Handles logging of eye tracking data.
- `eyeTrackingEnabled`: Flag for tracking state.
- `DebugText`, `headDirectionText`, `eyeDirectionText`: UI elements for debugging.
- `rayDistance`, `raycastLayerMask`: Raycasting configuration.
- `currentSection`: Name of the current lecture section.
- `OnLayerHit`: Event triggered when a gaze hit is detected.

### Main Methods

- `Start()`: Initializes raycast layers and sets the default section.
- `FixedUpdate()`: If enabled, periodically raycasts from the eye gaze to detect hits and invokes events.
- `StartEyetracking_And_Logging()`: Enables eye tracking and starts logging.
- `StopEyeTracking_And_Logging()`: Disables eye tracking and stops logging.
- `SetCurrentSection(string)`: Updates the current section name for logging and event purposes.

---

## EyeTrackingLogger (Unity C#)

The `EyeTrackingLogger` class is responsible for logging eye tracking events to a CSV file during the VR classroom session.

### Responsibilities

- **Logging:** Records gaze hit events (layer, section, timestamp) to a CSV file.
- **File Management:** Handles file creation, writing, flushing, and disposal.
- **Event Subscription:** Subscribes to gaze hit events from `EyeTrackingManager`.
- **Thread Safety:** Ensures file operations are thread-safe and robust against IO errors.

### Key Fields

- `eyeTrackingManager`: Reference to the eye tracking manager for event subscription.
- `logFile`: StreamWriter for the CSV log file.
- `logFilePath`: Path to the log file.
- `isLogging`: Indicates if logging is active.
- `fileLock`: Lock object for thread safety.
- `layerMap`: Maps layer IDs to human-readable names.

### Main Methods

- `Start()`: Initializes the logger and prepares the log file.
- `StartLogging()`: Begins logging events.
- `StopLogging()`: Stops logging and flushes the file.
- `LogHitData(int, string)`: Logs a gaze hit event (layer and section).
- `SafeFileOperation(Action)`: Performs file operations safely and thread-safely.
- `Dispose()`: Cleans up file resources.
- `OnEnable()/OnDisable()`: Subscribes/unsubscribes to gaze hit events.
- `OnDestroy()`: Ensures resources are released on destruction.
- `OnApplicationPause(bool)`: Flushes the log file when the app is paused.

---

## CSV_Sender_withSocket (Unity C#)

The `CSV_Sender_withSocket` class handles uploading a CSV file (such as eye tracking data) to a server from within a Unity application.

### Responsibilities

- **File Path Management:** Determines the path to the CSV file to upload.
- **Uploading:** Reads the CSV file and uploads its contents to a specified server URL.
- **UI Feedback:** Updates a debug text field with upload status and errors.
- **SSL Certificate Handling:** Uses a custom certificate handler to bypass SSL validation (for development/testing only).

### Key Fields

- `csvFilePath`: Path to the CSV file to upload.
- `serverUrl`: URL of the server endpoint for uploads.
- `debugText`: UI text element for displaying upload status.
- `isUploading`: Prevents multiple simultaneous uploads.

### Main Methods

- `Start()`: Initializes the CSV file path.
- `UploadCSV()`: Starts the upload process if not already in progress.
- `ReadAndUploadCSV()`: Coroutine that reads the CSV file and uploads it, handling errors and updating the UI.
- `BypassCertificate`: Custom certificate handler that accepts any SSL certificate (not for production use).

---

## VRControllerInput (Unity C#)

The `VRControllerInput` class handles user input from the VR controller, enabling interaction with the chat web view and voice input.

### Responsibilities

- **Voice Activation:** Starts voice input (Wit AI) when the user presses Button A (or Space), after all info has been read.
- **Message Sending:** Sends chat messages to the web view when Button B (or P) is pressed.
- **Scrolling:** Scrolls the chat window up or down using the thumbstick.
- **Input Field Management:** Sets the chat input field text in the web view.
- **Recording Visualizer:** Shows or hides a visual indicator when recording is active.
- **State Tracking:** Tracks if all informational text has been read before enabling certain features.

### Key Fields

- `webViewPrefab`: Reference to the chat web view.
- `eyeTrackingLogger`, `eyeTrackingManager`: For eye tracking and logging (not always used directly).
- `sender`: Handles CSV data upload.
- `witAI`: Handles voice input activation.
- `infoDisplayScript`: Reference to info display logic.
- `status_Field`: UI text for status updates.
- `RecordingVisualizer`: GameObject for recording status.
- `readAllInfoText`: Tracks if all info has been read.

### Main Methods

- `Update()`: Handles controller input for voice activation, message sending, and chat scrolling.
- `SetInputFieldText(string)`: Sets the chat input field in the web view via JavaScript.
- `AllInfoHasBeenRead()`: Enables features after all info is read.
- `HideRecordingIcon()`: Hides the recording visualizer.

---

## VoiceTranscriptionToTMP (Unity C#)

The `VoiceTranscriptionToTMP` class connects the Meta Voice SDK's voice transcription events to a TMP_Text UI element for debugging and user feedback, and passes transcribed text to the VR chat input.

### Responsibilities

- **Voice Event Handling:** Listens for partial and full transcription events from the Meta Voice SDK.
- **UI Feedback:** Updates a TMP_Text component with the current transcription (partial or full).
- **Input Integration:** Sends the transcribed text to the VR chat input field via `VRControllerInput`.
- **Cleanup:** Removes event listeners on destruction to prevent memory leaks.

### Key Fields

- `transcriptionText`: TMP_Text UI element for displaying transcription.
- `voiceExperience`: Reference to the Meta Voice SDK's `AppVoiceExperience`.
- `inputFromVR_Script`: Reference to the VR controller input script.

### Main Methods

- `Awake()`: Sets up event listeners for voice transcription events.
- `OnDestroy()`: Removes event listeners to avoid memory leaks.
- `HandlePartialTranscription(string)`: Updates UI and chat input with partial transcription.
- `HandleFullTranscription(string)`: Updates UI and chat input with full transcription.
- `HandleStoppedListening()`: Handles logic when voice input stops (e.g., hides recording icon).

---

## WebViewController (Unity C#)

The `WebViewController` class manages the lifecycle and visibility of a web view within the VR classroom, including initialization, URL loading, and microphone permission handling.

### Responsibilities

- **Web View Initialization:** Sets up the web view and loads the target URL on startup.
- **Permission Management:** Checks and requests microphone permission from the user.
- **Visibility Control:** Provides methods to show or hide the web view as needed.
- **Certificate Handling:** Ignores certificate errors for development purposes.

### Key Fields

- `webViewPrefab`: Reference to the Vuplex WebViewPrefab component.

### Main Methods

- `Awake()`: Initializes the web view, sets certificate handling, and loads the initial URL.
- `Start()`: Checks and requests microphone permission.
- `ShowWebview()`: Makes the web view visible in the scene.
- `HideWebview()`: Hides the web view from the scene.

---

## WitActivation (Unity C#)

The `WitActivation` class manages the activation of the Wit AI voice recognition system in the VR classroom, allowing the application to start listening for user speech input.

### Responsibilities

- **Wit AI Activation:** Triggers the Wit AI to start listening when requested (e.g., via a VR controller button).
- **Component Management:** Ensures the `AppVoiceExperience` component is referenced and initialized.

### Key Fields

- `_voiceExperience`: Reference to the `AppVoiceExperience` component from the Meta Voice SDK.

### Main Methods

- `OnValidate()`: Ensures `_voiceExperience` is set in the Unity Editor.
- `Start()`: Initializes `_voiceExperience` at runtime.
- `ActivateWit()`: Activates Wit AI to begin listening for user speech.

---