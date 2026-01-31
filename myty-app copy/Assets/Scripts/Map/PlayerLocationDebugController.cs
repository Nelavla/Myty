using UnityEngine;

/// <summary>
/// Debug controller to simulate player movement in Editor.
/// Use WASD or Arrow keys to move the player position.
/// Only works when PlayerLocationManager.useDebugLocation is true.
/// </summary>
public class PlayerLocationDebugController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerLocationManager locationManager;

    [Header("Movement Settings")]
    [SerializeField] private double moveSpeed = 0.0001; // ~11 meters per key press at equator
    [SerializeField] private bool useArrowKeys = true;
    [SerializeField] private bool useWASD = true;

    [Header("Current Position (Read Only)")]
    [SerializeField] private double currentLat;
    [SerializeField] private double currentLng;

    private void Start()
    {
        if (locationManager == null)
        {
            locationManager = FindFirstObjectByType<PlayerLocationManager>();
        }

        if (locationManager != null)
        {
            currentLat = locationManager.CurrentLatitude;
            currentLng = locationManager.CurrentLongitude;
        }
    }

    private void Update()
    {
        if (locationManager == null || !locationManager.HasLocation) return;

#if UNITY_EDITOR
        HandleKeyboardInput();
#endif
    }

    private void HandleKeyboardInput()
    {
        double latDelta = 0;
        double lngDelta = 0;

        // Arrow keys
        if (useArrowKeys)
        {
            if (Input.GetKey(KeyCode.UpArrow)) latDelta += moveSpeed;
            if (Input.GetKey(KeyCode.DownArrow)) latDelta -= moveSpeed;
            if (Input.GetKey(KeyCode.RightArrow)) lngDelta += moveSpeed;
            if (Input.GetKey(KeyCode.LeftArrow)) lngDelta -= moveSpeed;
        }

        // WASD keys
        if (useWASD)
        {
            if (Input.GetKey(KeyCode.W)) latDelta += moveSpeed;
            if (Input.GetKey(KeyCode.S)) latDelta -= moveSpeed;
            if (Input.GetKey(KeyCode.D)) lngDelta += moveSpeed;
            if (Input.GetKey(KeyCode.A)) lngDelta -= moveSpeed;
        }

        // Shift for faster movement
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            latDelta *= 5;
            lngDelta *= 5;
        }

        if (latDelta != 0 || lngDelta != 0)
        {
            currentLat = locationManager.CurrentLatitude + latDelta;
            currentLng = locationManager.CurrentLongitude + lngDelta;

            locationManager.SetDebugLocation(currentLat, currentLng);
        }
        else
        {
            // Update display values
            currentLat = locationManager.CurrentLatitude;
            currentLng = locationManager.CurrentLongitude;
        }
    }

    [ContextMenu("Log Current Position")]
    public void LogCurrentPosition()
    {
        if (locationManager != null)
        {
            Debug.Log($"Current Position: {locationManager.CurrentLatitude:F6}, {locationManager.CurrentLongitude:F6}");
        }
    }
}
