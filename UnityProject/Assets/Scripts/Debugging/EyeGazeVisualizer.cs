using UnityEngine;

public class EyeGazeVisualizer : MonoBehaviour
{
    public OVREyeGaze leftEyeGaze;
    public OVREyeGaze rightEyeGaze;
    public LineRenderer gazeRay;
    public float rayLength = 10f;
    public float startOffset = 0.01f; // Offset to prevent line from rendering in camera view

    void Update()
    {
        Vector3 gazeOrigin = (leftEyeGaze.transform.position + rightEyeGaze.transform.position) / 2f;
        Vector3 gazeDirection = (leftEyeGaze.transform.forward + rightEyeGaze.transform.forward).normalized;

        // Calculate a right vector relative to gaze direction
        Vector3 rightVector = Vector3.Cross(Vector3.up, gazeDirection).normalized;

        // Apply offset to starting position
        Vector3 offsetOrigin = gazeOrigin + rightVector * startOffset;

        gazeRay.SetPosition(0, gazeOrigin);
        gazeRay.SetPosition(1, gazeOrigin + gazeDirection * rayLength);
    }
}
