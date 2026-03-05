using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.Networking; // Make sure this is included
using TMPro; // Make sure this is included

/// <summary>
/// CSV_Sender_withSocket is responsible for uploading a CSV file to a server.
/// It handles the file path, server URL, and the upload process.
/// It also provides methods to start the upload and handle the server response.
/// </summary>
public class CSV_Sender_withSocket : MonoBehaviour
{
    [SerializeField] private string csvFilePath;
    [SerializeField] private string serverUrl = "https://192.168.178.116:5000/upload"; // Double-check this URL, especially the port (Flask runs on 5001)
    public TMP_Text debugText;
    private bool isUploading = false;

    public void Start()
    {
        string csvFolder = Path.Combine(Application.persistentDataPath, "EyeTrackingData");
        csvFilePath = Path.Combine(csvFolder, "eyetracking_data_temp.csv");
    }

    public void UploadCSV()
    {
        /// <summary>
        /// UploadCSV is called to start the upload process.
        /// It checks if the upload is already in progress and starts a coroutine to handle the upload.
        /// </summary>
        if (!isUploading)
        {
            StartCoroutine(ReadAndUploadCSV());
        }

    }

    private IEnumerator ReadAndUploadCSV()
    {
        /// <summary>
        /// ReadAndUploadCSV is a coroutine that reads the CSV file and uploads it to the server.
        /// It handles the file reading, server communication, and error handling.
        /// </summary>
        isUploading = true;

        // Check if file exists
        if (!File.Exists(csvFilePath))
        {
            Debug.LogError("CSV file not found at path: " + csvFilePath);
            if (debugText != null) debugText.text = "CSV file not found at path: " + csvFilePath;
            yield break;
        }

        // Read the CSV file as bytes
        // This is crucial for AddBinaryData
        byte[] csvBytes = File.ReadAllBytes(csvFilePath);
        Debug.Log("CSV data loaded as bytes, length: " + csvBytes.Length);

        if (debugText != null) debugText.text = "CSV data loaded as bytes, length: " + csvBytes.Length;

        // Create form data for upload
        WWWForm form = new WWWForm();
        // Change from AddField to AddBinaryData
        // The first argument "file" must match `request.files['file']` in Flask
        // The third argument is the filename that Flask will see (e.g., in secure_filename)
        // The fourth argument is the content type, important for Flask to recognize it as a CSV
        form.AddBinaryData("file", csvBytes, "eyetracking_data.csv", "text/csv");

        // Send to server
        using (UnityWebRequest www = UnityWebRequest.Post(serverUrl, form))
        {
            // Set a timeout to prevent indefinite waiting
            www.timeout = 60; // seconds, adjust as needed

            // Bypass certificate validation (ONLY FOR DEVELOPMENT/TESTING)
            www.certificateHandler = new BypassCertificate();

            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error uploading CSV: " + www.error);
                if (debugText != null) debugText.text = "Error uploading CSV: " + www.error;
            }
            else
            {
                Debug.Log("CSV upload successful!");
                if (debugText != null) debugText.text = "CSV upload successful!";
                Debug.Log("Server response: " + www.downloadHandler.text);
            }
        }
        isUploading = false;
    }
}

// Workaround for the SSL Certificate Error
/// <summary>
/// BypassCertificate is a custom certificate handler that bypasses SSL certificate validation.
/// </summary>
public class BypassCertificate : UnityEngine.Networking.CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true; // Accept any certificate
    }
}
