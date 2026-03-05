using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using System;
using Unity.VisualScripting;
using System.Collections.Generic;

/// <summary>
/// Keeps track of the current Slide and Section.
/// Swicthes slides and Sections based on provided times.
/// Slides switch automatically -> Creates slideshow
/// Section important for eye-tracking distinction.
/// </summary>
public class SlideshowController : MonoBehaviour
{
    public EyeTrackingManager eyeTrackingManager;
    [Header("Slide Settings")]
    [SerializeField] private RawImage imageDisplay;
    [SerializeField] private Texture2D[] pdfPages;
    [SerializeField] private float defaultDisplayTime = 5f; // Debugging Only, Default if no custom time set
    [SerializeField] private float[] slideDurationTimes; // Duration of slides (secs), Custom times array (1 per slide)
    [Header("Section Settings")]
    [SerializeField] private string[] sectionNames; // Name the sections per each slide
    [SerializeField] private float[] sectionDuarationTimes; // Duration of Sections (secs)
    

    // Manage which slides to show
    private int currentSlideIndex = 0;
    private float slideTimer = 0f;

    // Manage what Section is currently seen
    private int currentSectionIndex = 0;
    private float sectionTimer = 0f;
    private string currentSectionName;

    private bool lectureOngoing = false;
    private bool slideshowCompleted = false; 


    // DEBUGGING
    public TMP_Text currentTime_Text;
    public TMP_Text slideDuration_Text;
    private float nextLogTime = 0f;




    // Event triggered after all slides are shown

    public delegate void SlideshowCompleted();
    public event SlideshowCompleted OnSlideshowCompleted;

    private void Start()
    {
        /// <summary>
        /// Initialize the SlideshowController and set up the initial state.
        /// /// </summary>
        Debug.Log($"Scene Config:\n" +
              $"Slides: {pdfPages.Length}\n" +
              $"Slide Durations: {slideDurationTimes.Length}\n" +
              $"Sections: {sectionNames.Length}\n" +
              $"Section Names: " + string.Join(" ", sectionNames) +
              $"\nSection Durations: {sectionDuarationTimes.Length}");

        
        
                      

        if (sectionNames.Length != sectionDuarationTimes.Length)
        {
            Debug.LogError("Section names/durations mismatch in Scene 2!");

        }

        eyeTrackingManager = FindObjectOfType<EyeTrackingManager>();
    }

    

    void Update()
    {
        /// <summary>
        /// Update the slideshow state and handle slide transitions.
        /// If the lecture is ongoing, it updates the timers and checks for slide and section transitions.
        /// </summary>
        if (lectureOngoing)
        {
            slideTimer += Time.deltaTime;
            sectionTimer += Time.deltaTime;
            float currentSlideDuration = GetCurrentSlideDuration();
            float currentSectionDuration = GetCurrentSectionDuration();

            // DEBUG
            //currentTime_Text.text = slideTimer.ToString("F2");
            //slideDuration_Text.text = "Next Slide: " + currentSlideDuration.ToString() + "\nCurrent Section: " + currentSectionName;

            // Throttled debug logging
            if (Time.time >= nextLogTime)
            {
                Debug.Log($"Slide: {currentSlideIndex}/{pdfPages.Length}, " +
                          $"Section: {currentSectionIndex}/{sectionNames.Length}, " +
                          $"Timers: Slide={slideTimer:F1}, Section={sectionTimer:F1}");
                nextLogTime = Time.time + 2f; // timer for next log
            }


            if (slideTimer >= currentSlideDuration)
            {
                slideTimer = 0f;
                NextSlide();
            }

            if (sectionTimer >= currentSectionDuration)
            {
                sectionTimer = 0f;
                currentSectionName = NextSectionName();
                eyeTrackingManager.SetCurrentSection(currentSectionName);

            }
        }
        
    }


    public void StartLecture()
    {
        /// <summary>
        /// Start the lecture and display the first slide.
        /// /// </summary>
        // Display first image on start
        if (pdfPages.Length > 0 && imageDisplay != null)
        {
            imageDisplay.texture = pdfPages[0];
            
            if (sectionNames.Length > 0 && sectionDuarationTimes.Length > 0)
            {
                currentSectionName = sectionNames[0];
                eyeTrackingManager.SetCurrentSection(currentSectionName);
            }

            lectureOngoing = true;
        }
        else
        {
            Debug.LogError("No PDF images assigned or RawImage reference missing");
        }
    }

    // Get duration for current slide (after how many seconds to switch to next slide)
    private float GetCurrentSlideDuration()
    {
        /// <summary>
        /// Get the duration for the current slide based on the index.
        /// If no custom duration is set, it returns the default display time.
        /// </summary>
        if (slideDurationTimes != null && currentSlideIndex < slideDurationTimes.Length)
        {
            return slideDurationTimes[currentSlideIndex];
        }
        return defaultDisplayTime;
    }


    private float GetCurrentSectionDuration()
    {
        /// <summary>
        /// Get the duration for the current section based on the index.
        /// If no custom duration is set, it returns the default display time.
        /// </summary>
        if (sectionDuarationTimes != null && currentSectionIndex < sectionDuarationTimes.Length)
        {
            return sectionDuarationTimes[currentSectionIndex];
        }

        return 5f;
    }

    private string NextSectionName()
    {
        /// <summary>
        /// Get the next section name based on the current index.
        /// If all sections have been shown, it resets to the last section.
        /// </summary>
        currentSectionIndex++;

        if (currentSectionIndex >= sectionNames.Length)
        {
            currentSectionIndex--; // Error prevenetion
            //lectureOngoing = false;
            //TriggerSlideshowCompleted();
            
        }

        return sectionNames[currentSectionIndex];
    }
    public void NextSlide()
    {
        /// <summary>
        /// Switch to the next slide in the slideshow.
        /// If all slides have been shown, trigger the slideshow completion event.
        /// </summary>
        if (pdfPages.Length == 0) return;

        currentSlideIndex++;
        

        // Check if all slides have been shown
        if (currentSlideIndex >= pdfPages.Length)
        {
            currentSlideIndex = 0; // Reset to the first slide or stop slideshow
            lectureOngoing = false;
            TriggerSlideshowCompleted(); // Trigger the event
            return; // Exit to prevent showing the next slide
        }

        imageDisplay.texture = pdfPages[currentSlideIndex];
    }

    public void PreviousSlide()
    {
        /// <summary>
        /// Switch to the previous slide in the slideshow.
        /// Currently not used.
        /// </summary>
        if (pdfPages.Length == 0) return;

        currentSlideIndex--;
        if (currentSlideIndex < 0) currentSlideIndex = pdfPages.Length - 1;
        imageDisplay.texture = pdfPages[currentSlideIndex];
    }

    // Show specific slide by index
    public void ShowSlide(int targetIndex) 
    {
        /// <summary>
        /// Show a specific slide based on the provided index.
        /// If the index is out of bounds, it logs an error.
        /// </summary>
        if (targetIndex >= 0 && targetIndex < pdfPages.Length)
        {
            currentSlideIndex = targetIndex;
            imageDisplay.texture = pdfPages[currentSlideIndex];
            slideTimer = 0f;
        }
        else
        {
            Debug.LogError($"Invalid slide index: {targetIndex}");
        }
    }

    public void SkipLecture ()
    {
        /// <summary>
        /// Debug function to skip the lecture.
        /// </summary>
        //lectureOngoing = false;
        //TriggerSlideshowCompleted();
    }

    // Method to trigger the slideshow completion event
    private void TriggerSlideshowCompleted()
    {
        /// <summary>
        /// Trigger the slideshow completion event and log the details.
        /// This method is called when all slides have been shown.
        /// </summary>
        Debug.Log("Triggered Slideshow completed!");
        Debug.Log("Section Name: " + currentSectionName + " Timer Section: " + sectionTimer.ToString()
            + " Timer SLIDE: " + slideTimer.ToString());
        if (slideshowCompleted) return;
        slideshowCompleted = true;

        // Invoke the event if there are subscribers
        OnSlideshowCompleted?.Invoke();

        // Handle Event in other Scripts

        //void Start()
        //{
        //    PDFSlideshow slideshow = FindObjectOfType<PDFSlideshow>();
        //    slideshow.OnSlideshowCompleted += HandleSlideshowCompletion;
        //}

        //void HandleSlideshowCompletion()
        //{
        //    Debug.Log("The slideshow has finished!");
        //   
        //}

    }
}
