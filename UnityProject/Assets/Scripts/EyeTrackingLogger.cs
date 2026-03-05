using System;
using System.IO;
using System.Text;
using UnityEngine;
using TMPro;

public class EyeTrackingLogger : MonoBehaviour, IDisposable
{
    /// <summary>
    /// EyeTrackingLogger is responsible for logging eye tracking data to a CSV file.
    /// It handles the initialization of the logger, writing data to the file, and managing file operations.
    /// It also provides methods to start and stop logging, and to safely dispose of resources.
    /// </summary>
    [SerializeField] private EyeTrackingManager eyeTrackingManager;
    
    private StreamWriter logFile;
    private string logFilePath;
    private bool isLogging = false;
    private object fileLock = new object();

    // Improved layer mapping using Dictionary for O(1) lookups
    private readonly System.Collections.Generic.Dictionary<int, string> layerMap = new()
    {
        {0, "None"},
        {7, "Teacher"},
        {8, "SlideTopLeft"},
        {9, "SlideTopRight"},
        {10, "SlideBottomLeft"},
        {11, "SlideBottomRight"}
    };

    private void Start()
    {
        InitializeLogger();
    }

    private void InitializeLogger()
    {
        try
        {
            if (eyeTrackingManager == null)
                eyeTrackingManager = GetComponent<EyeTrackingManager>();

            if (eyeTrackingManager == null)
                throw new NullReferenceException("EyeTrackingManager not found!");

            string directory = Path.Combine(Application.persistentDataPath, "EyeTrackingData");
            Directory.CreateDirectory(directory); // No need for exists check

            // Only ever write to 1 File so, there will be no clutter on the device
            logFilePath = Path.Combine(directory, $"eyetracking_data_temp.csv");

            // If logFile is already open from a previous session, close it first.
            // This handles scenarios where InitializeLogger might be called more than once.
            if (logFile != null)
            {
                Dispose(); // Safely close existing stream before re-opening
            }

            // UTF-8 with BOM for Excel compatibility
            logFile = new StreamWriter(logFilePath, false, Encoding.UTF8)
            {
                AutoFlush = true // Ensure data isn't buffered
            };

            WriteHeader();
            
        }
        catch (Exception ex)
        {
            Debug.LogError($"Logger initialization failed: {ex}");
            enabled = false;
        }
    }

    private void WriteHeader()
    {
    
        SafeFileOperation(() =>
            logFile.WriteLine("Timestamp,UnixTimeMs,LayerID,LayerName,Section"));
    }

    public void StartLogging()
    {
        if (!isLogging && logFile != null)
        {
            isLogging = true;
            Debug.Log("Logging started");
        }
    }

    public void StopLogging()
    {
        Debug.Log("Trying to Stop Logging");
        if (isLogging)
        {
            Debug.Log("Detected logging was active. Now stopping and closing file.");
            isLogging = false;
            // **CRITICAL CHANGE**: Call Dispose to close the StreamWriter and release the file lock.
            Dispose();
            Debug.Log($"Logging stopped. Data saved to and file closed: {logFilePath}");
        }
    }

    private void LogHitData(int layerID, string sectionName)
    {
        /// <summary>
        /// LogHitData is called when a hit event occurs.
        /// It logs the layer ID, layer name, and section name to the CSV file.
        /// </summary>
        if (!isLogging || logFile == null) return;

        try
        {
            var now = DateTime.Now;
            var unixTime = new DateTimeOffset(now).ToUnixTimeMilliseconds();

            // CSV-safe section name
            var safeSection = sectionName?.Replace("\"", "\"\"") ?? "null";
            if (safeSection.Contains(","))
                safeSection = $"\"{safeSection}\"";

            // Layer name lookup with fallback
            if (!layerMap.TryGetValue(layerID, out var layerName))
                layerName = "Unknown";

            var line = $"{now:yyyy-MM-dd HH:mm:ss.fff},{unixTime},{layerID},{layerName},{safeSection}";

            SafeFileOperation(() => logFile.Write(line + Environment.NewLine));
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to log hit data: {ex}");
        }
    }

    private void SafeFileOperation(Action fileAction)
    {
        /// <summary>
        /// Safely performs file operations with exception handling.
        /// This method ensures that file operations are thread-safe and handles any IO exceptions.
        /// </summary>
        lock (fileLock) // Thread-safe access
        {
            try
            {
                if (logFile != null && logFile.BaseStream != null && logFile.BaseStream.CanWrite)
                {
                    fileAction();
                }
                else
                {
                    // This might happen if Dispose was called, or initialization failed
                    Debug.LogWarning("Attempted file operation on a closed or invalid logFile stream.");
                }
            }
            catch (IOException ex)
            {
                Debug.LogError($"File operation failed: {ex}");
                Dispose(); // Clean up resources
            }
        }
    }


    public void Dispose()
    {
        lock (fileLock)
        {
            if (logFile != null) // Only attempt to dispose if the stream exists
            {
                try
                {
                    logFile.Flush(); // Ensure all buffered data is written before closing
                    logFile.Dispose(); // This closes the file stream and releases the lock
                    Debug.Log("Eye tracking log file successfully flushed and disposed.");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error during logFile dispose: {ex.Message}");
                }
                finally
                {
                    logFile = null; // Set to null to indicate it's closed, regardless of error
                }
            }
        }
    }

    private void OnDestroy()
    {
        Dispose();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
            SafeFileOperation(() => logFile?.Flush());
    }

    // Existing event subscriptions remain unchanged
    // (OnEnable/OnDisable for eyeTrackingManager events)



    private void OnEnable()
    {
        // Subscribe to hit events from EyeTrackingManager
        if (eyeTrackingManager != null)
        {
            eyeTrackingManager.OnLayerHit += LogHitData;
        }
    }

    private void OnDisable()
    {
        // Unsubscribe from events
        if (eyeTrackingManager != null)
        {
            eyeTrackingManager.OnLayerHit -= LogHitData;
        }
    }

 


}
