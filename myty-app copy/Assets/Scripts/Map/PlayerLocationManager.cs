using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class PlayerLocationManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OSMMapLoader mapLoader;
    [SerializeField] private RectTransform playerMarker;
    [SerializeField] private Button resetButton;

    [Header("Settings")]
    [SerializeField] private bool centerOnStart = true;
    [SerializeField] private float updateInterval = 1f;
    [SerializeField] private float locationTimeout = 20f;
    [SerializeField] private int followModeZoom = 17;

    [Header("Debug")]
    [SerializeField] private bool useDebugLocation = false;
    [SerializeField] private double debugLatitude = 50.0875;
    [SerializeField] private double debugLongitude = 14.4213;

    public double CurrentLatitude { get; private set; }
    public double CurrentLongitude { get; private set; }
    public bool HasLocation { get; private set; }
    public bool IsFollowMode { get; private set; } = true;

    public event Action<double, double> OnLocationUpdated;
    public event Action<bool> OnFollowModeChanged;

    private bool _isTracking;
    private MapInputHandler _inputHandler;

    private void Start()
    {
        // Find input handler to detect manual interaction
        _inputHandler = FindFirstObjectByType<MapInputHandler>();
        if (_inputHandler != null)
        {
            _inputHandler.OnUserInteraction += HandleUserInteraction;
        }

        // Setup reset button
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(EnableFollowMode);
            resetButton.gameObject.SetActive(false);
        }

        if (useDebugLocation)
        {
            Debug.Log("[Location] Using DEBUG location mode - real GPS disabled!");
            CurrentLatitude = debugLatitude;
            CurrentLongitude = debugLongitude;
            HasLocation = true;

            if (centerOnStart && mapLoader != null)
            {
                mapLoader.SetZoom(followModeZoom);
                mapLoader.SetCenter(CurrentLatitude, CurrentLongitude);
            }

            UpdatePlayerMarkerPosition();
            OnLocationUpdated?.Invoke(CurrentLatitude, CurrentLongitude);

            // Start update loop for debug mode too (keeps map centered in follow mode)
            StartCoroutine(DebugLocationUpdateLoop());
        }
        else
        {
            Debug.Log("[Location] Using REAL GPS location mode");
            StartCoroutine(StartLocationTracking());
        }

        if (mapLoader != null)
        {
            mapLoader.OnMapUpdated += UpdatePlayerMarkerPosition;
        }
    }

    private void OnDestroy()
    {
        if (mapLoader != null)
        {
            mapLoader.OnMapUpdated -= UpdatePlayerMarkerPosition;
        }

        if (_inputHandler != null)
        {
            _inputHandler.OnUserInteraction -= HandleUserInteraction;
        }

        if (resetButton != null)
        {
            resetButton.onClick.RemoveListener(EnableFollowMode);
        }

        StopLocationTracking();
    }

    private void HandleUserInteraction()
    {
        if (IsFollowMode)
        {
            DisableFollowMode();
        }
    }

    public void EnableFollowMode()
    {
        IsFollowMode = true;

        if (resetButton != null)
        {
            resetButton.gameObject.SetActive(false);
        }

        // Center on player and set zoom
        if (mapLoader != null && HasLocation)
        {
            mapLoader.SetZoom(followModeZoom);
            mapLoader.SetCenter(CurrentLatitude, CurrentLongitude);
        }

        OnFollowModeChanged?.Invoke(true);
    }

    public void DisableFollowMode()
    {
        IsFollowMode = false;

        if (resetButton != null)
        {
            resetButton.gameObject.SetActive(true);
        }

        OnFollowModeChanged?.Invoke(false);
    }

    private IEnumerator StartLocationTracking()
    {
        Debug.Log("[Location] Starting location tracking...");

#if UNITY_ANDROID
        // Request fine location permission on Android
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Debug.Log("[Location] Requesting fine location permission...");
            Permission.RequestUserPermission(Permission.FineLocation);

            // Wait for user to respond to permission dialog
            float permissionWaitStart = Time.time;
            while (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            {
                if (Time.time - permissionWaitStart > 30f)
                {
                    Debug.LogWarning("[Location] Permission request timed out");
                    yield break;
                }
                yield return new WaitForSeconds(0.5f);
            }
            Debug.Log("[Location] Fine location permission granted");
        }
#endif

#if UNITY_IOS
        Debug.Log($"[Location] iOS - isEnabledByUser before Start(): {Input.location.isEnabledByUser}");
        Debug.Log($"[Location] iOS - status before Start(): {Input.location.status}");
#endif

        // On iOS, we need to call Start() first - this triggers the permission dialog
        // isEnabledByUser may return false until the user responds to the dialog
        Debug.Log("[Location] Starting location service (this will trigger permission dialog on iOS)...");

        // Start location service - on iOS this triggers the permission dialog
        Input.location.Start(1f, 1f);

        float startTime = Time.time;
        while (Input.location.status == LocationServiceStatus.Initializing)
        {
            if (Time.time - startTime > locationTimeout)
            {
                Debug.LogWarning("[Location] Location service timed out during initialization");
                yield break;
            }
            yield return new WaitForSeconds(0.5f);
        }

        if (Input.location.status == LocationServiceStatus.Failed)
        {
            Debug.LogWarning("[Location] Unable to determine device location - status: Failed");
            yield break;
        }

        _isTracking = true;
        Debug.Log($"[Location] Location service started successfully! Status: {Input.location.status}");

        // Initial location
        UpdateLocation();

        if (centerOnStart && mapLoader != null && HasLocation)
        {
            mapLoader.SetZoom(followModeZoom);
            mapLoader.SetCenter(CurrentLatitude, CurrentLongitude);
        }

        // Continuous updates
        while (_isTracking)
        {
            UpdateLocation();
            yield return new WaitForSeconds(updateInterval);
        }
    }

    private void UpdateLocation()
    {
        if (useDebugLocation)
        {
            CurrentLatitude = debugLatitude;
            CurrentLongitude = debugLongitude;
        }
        else if (Input.location.status == LocationServiceStatus.Running)
        {
            var loc = Input.location.lastData;
            CurrentLatitude = loc.latitude;
            CurrentLongitude = loc.longitude;
            Debug.Log($"[Location] GPS Update: {CurrentLatitude:F6}, {CurrentLongitude:F6}");
        }
        else
        {
            Debug.LogWarning($"[Location] Cannot update - status: {Input.location.status}");
            return;
        }

        HasLocation = true;

        // If in follow mode, keep map centered on player
        if (IsFollowMode && mapLoader != null)
        {
            mapLoader.SetCenter(CurrentLatitude, CurrentLongitude);
        }

        UpdatePlayerMarkerPosition();
        OnLocationUpdated?.Invoke(CurrentLatitude, CurrentLongitude);
    }

    private void UpdatePlayerMarkerPosition()
    {
        if (playerMarker == null || mapLoader == null || !HasLocation) return;

        Vector2 localPos = mapLoader.LatLngToLocalPosition(CurrentLatitude, CurrentLongitude);
        playerMarker.anchoredPosition = localPos;
    }

    public void StopLocationTracking()
    {
        _isTracking = false;
        if (Input.location.status == LocationServiceStatus.Running)
        {
            Input.location.Stop();
        }
    }

    public void CenterOnPlayer()
    {
        EnableFollowMode();
    }

    public void SetDebugLocation(double lat, double lng)
    {
        debugLatitude = lat;
        debugLongitude = lng;
        if (useDebugLocation)
        {
            CurrentLatitude = lat;
            CurrentLongitude = lng;
            HasLocation = true;

            if (IsFollowMode && mapLoader != null)
            {
                mapLoader.SetCenter(CurrentLatitude, CurrentLongitude);
            }

            UpdatePlayerMarkerPosition();
            OnLocationUpdated?.Invoke(CurrentLatitude, CurrentLongitude);
        }
    }

    private IEnumerator DebugLocationUpdateLoop()
    {
        while (useDebugLocation)
        {
            yield return new WaitForSeconds(updateInterval);

            // Re-center if in follow mode (useful after user pans away and clicks reset)
            if (IsFollowMode && mapLoader != null && HasLocation)
            {
                mapLoader.SetCenter(CurrentLatitude, CurrentLongitude);
            }
        }
    }
}
