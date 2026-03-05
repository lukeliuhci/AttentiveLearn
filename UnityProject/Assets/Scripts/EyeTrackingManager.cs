using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class EyeTrackingManager : MonoBehaviour
{
    /// <summary>
    /// EyeTrackingManager is responsible for managing the eye tracking functionality.
    /// It handles the eye gaze direction, raycasting to detect hits on specific layers, and invokes an event periodically.
    /// </summary>
    public OVREyeGaze eyeGazeLeft;
    public OVREyeGaze eyeGazeRight;
    public GameObject SphereEyeGazeHelper;
    public EyeTrackingLogger eyeTrackingLogger;
    

    private bool eyeTrackingEnabled = false;


    // #### For Debugging ####
    public TMP_Text DebugText;
    public TMP_Text headDirectionText;
    public TMP_Text eyeDirectionText;
    
    
    [SerializeField]
    private float rayDistance = 10f;
    [SerializeField]
    private LayerMask raycastLayerMask;

    // layer constants for readability
    private const int TEACHER_LAYER = 7;
    private const int SLIDE_TOP_LEFT_LAYER = 8;
    private const int SLIDE_TOP_RIGHT_LAYER = 9;
    private const int SLIDE_BOTTOM_LEFT_LAYER = 10;
    private const int SLIDE_BOTTOM_RIGHT_LAYER = 11;

    private string currentSection;

    public delegate void LayerHitEvent(int layerID, string sectionName);
    public event LayerHitEvent OnLayerHit;


    void Start()
    {
        /// <summary>
        /// Initialize raycastlayermask.
        /// </summary>
        
        raycastLayerMask = (1 << TEACHER_LAYER) |
                         (1 << SLIDE_TOP_LEFT_LAYER) |
                         (1 << SLIDE_TOP_RIGHT_LAYER) |
                         (1 << SLIDE_BOTTOM_LEFT_LAYER) |
                         (1 << SLIDE_BOTTOM_RIGHT_LAYER);

        currentSection = "None";
                   
    }

    int count = 0;
    // timer to reduce Cast frequency
    private float castInterval = 0.033f; // 30 times per second
    private float nextCastTime = 0f;



    void FixedUpdate()
    {
        /// <summary>
        /// as long as eye tracking is enabled, raycast from the eye gaze direction to detect hits on specific layers.
        /// </summary>
        if (eyeTrackingEnabled)
        {
            /// <summary>
            /// periodically cast a ray from the eye gaze direction to detect hits on specific layers.
            /// </summary>
            if (Time.time < nextCastTime) return;
            nextCastTime = Time.time + castInterval;


            //// Get the eye gaze direction from the OVREyeGaze component
            Vector3 gazeOrigin = eyeGazeLeft.transform.position;


            // Get eye rotation relative to the head (ignores head movement)
            Quaternion localEyeRotation = eyeGazeLeft.transform.localRotation;

            // Get head orientation from TrackingSpace
            Transform trackingSpace = eyeGazeLeft.transform.parent.parent; // OVRCameraRig > TrackingSpace
            Quaternion headRotation = trackingSpace.rotation;

            // Combine head and eye rotations
            Vector3 worldGazeDirection = (headRotation * localEyeRotation) * Vector3.forward;



            // Use to verify Eye Tracking is working
            //SphereEyeGazeHelper.transform.position = gazeOrigin + worldGazeDirection * 2.5f;

          
            


            RaycastHit hit;


            if (Physics.Raycast(gazeOrigin, worldGazeDirection, out hit, rayDistance, raycastLayerMask))
            {
                /// <summary>
                /// If a hit is detected, check the layer of the hit object and invoke the OnLayerHit event with the layer ID and current section name.
                /// 0 for no hit of an AOI.
                /// /// </summary>
                
                // Relay the hit to all subscribers
                // ? is the null-conditional operator that prevents null reference exceptions if there are non.
                OnLayerHit?.Invoke(hit.collider.gameObject.layer, currentSection);

                // [Debugging Functionality]        
                //count++;

                //if (count % 20 == 0)
                //{
                //    //Debug.Log(count);
                //    switch (hit.collider.gameObject.layer)
                //    {
                //        case TEACHER_LAYER:
                //            Debug.Log("Hit Teacher");
                //            DebugText.text = "Hit Teacher";
                //            break;
                //        case SLIDE_TOP_LEFT_LAYER:
                //            Debug.Log("Hit TopLEFT");
                //            DebugText.text = "Hit TOPLEFT";
                //            break;
                //        case SLIDE_TOP_RIGHT_LAYER:
                //            DebugText.text = "Hit TopRIGHT";
                //            Debug.Log("Hit TopRIGHT");
                //            break;
                //        case SLIDE_BOTTOM_LEFT_LAYER:
                //            DebugText.text = "Hit BotLEFT";
                //            Debug.Log("Hit BottomLEFT");
                //            break;
                //        case SLIDE_BOTTOM_RIGHT_LAYER:
                //            DebugText.text = "Hit BotRIGHTx";
                //            Debug.Log("Hit BottomRIGHT");
                //            break;
                //        default:
                //            Debug.Log("HIT Unkown");
                //            DebugText.text = "HIT Unknown";
                //            break;
                //    }
                    
                //}



            }
            else
            {
                OnLayerHit?.Invoke(0, currentSection); // 0 for no hit

                //count++;

                //if (count % 20 == 0)
                //{
                //    DebugText.text = "NO HIT!";
                //    Debug.Log("NO Focus");
                //}
                    

            
            }

        }
    }

    public void StopEyeTracking_And_Logging()
    {
        /// <summary>
        /// Stop eye tracking and logging.
        /// </summary>
        Debug.Log("Calling StopEyeTracking_And_Logging()");
        eyeTrackingEnabled = false;
        eyeTrackingLogger.StopLogging();

    }

    public void StartEyetracking_And_Logging()
    {
        /// <summary>
        /// Start eye tracking and logging.
        /// </summary>
        eyeTrackingEnabled = true;
        eyeTrackingLogger.StartLogging();
    }

    public void SetCurrentSection (string sectionName)
    {
        /// <summary>
        /// Set the current section name.
        /// </summary>
        //Debug.Log("Jaydii: Setting new Section: " + sectionName);
        currentSection = sectionName;
    }
   
}
