using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonCount : MonoBehaviour
{
    
    int buttonPresses = 0;
    public TextMeshProUGUI textField;
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.One) || Input.GetKeyDown(KeyCode.S))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("BIS Lecture");
            Debug.Log("JayDii: Load BIS Lecture");
        }
    }

    
    public void pressButton ()
    {
        buttonPresses++;
        textField.text = "Button Pressed:" + buttonPresses.ToString();

    }
}
