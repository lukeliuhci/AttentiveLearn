using Oculus.Voice;
using UnityEngine;

/// <summary>
/// WitActivation is responsible for managing the activation of the Wit AI.
/// It handles the activation of the Wit AI when the user presses a button on the VR controller.
/// </summary>
public class WitActivation : MonoBehaviour
{
    private AppVoiceExperience _voiceExperience;
    private void OnValidate()
    {
        if (!_voiceExperience) _voiceExperience = GetComponent<AppVoiceExperience>();
    }

    private void Start()
    {
        _voiceExperience = GetComponent<AppVoiceExperience>();
    }


    /// <summary>
    /// Activates Wit to start listening to the user.
    /// </summary>
    public void ActivateWit()
    {
        _voiceExperience.Activate();
    }
}