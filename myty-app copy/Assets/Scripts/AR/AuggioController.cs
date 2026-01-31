using Auggio.Plugin.SDK.Model;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using Google.XR.ARCoreExtensions;
using Auggio.Plugin.SDK.Runtime;

/// <summary>
/// Controls when the AR system and augg.io anchor tracking is active.
/// Disables everything when Find screen closes to save battery.
/// Re-enables and searches again when Find screen opens.
/// </summary>
public class AuggioController : MonoBehaviour
{
    [Header("AR System")]
    [SerializeField] private ARSession arSession;
    [SerializeField] private GameObject xrOrigin;
    [SerializeField] private ARCoreExtensions arCoreExtensions;
    [SerializeField] private AuggioTrackingManager trackingManager;

    public static AuggioController Instance { get; private set; }

    public bool IsARActive { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    [Header("Settings")]
    [SerializeField] private bool resetSessionOnStart = true;

    /// <summary>
    /// Enable AR system and start looking for anchors.
    /// Call this when Find screen opens.
    /// </summary>
    public void StartAR()
    {
        Debug.Log($"[AuggioController] Starting AR system... arSession:{arSession != null}, xrOrigin:{xrOrigin != null}, arCoreExtensions:{arCoreExtensions != null}, trackingManager:{trackingManager != null}");

        // Enable AR Session
        if (arSession != null)
        {
            arSession.gameObject.SetActive(true);
            Debug.Log("[AuggioController] AR Session enabled");

            // Reset session for a fresh start (clears all trackables)
            if (resetSessionOnStart)
            {
                arSession.Reset();
                Debug.Log("[AuggioController] AR Session reset");
            }
        }

        // Enable XR Origin
        if (xrOrigin != null)
        {
            xrOrigin.SetActive(true);
            Debug.Log("[AuggioController] XR Origin enabled");
        }

        // Enable ARCore Extensions (needed for Cloud Anchors)
        if (arCoreExtensions != null)
        {
            arCoreExtensions.gameObject.SetActive(true);
            Debug.Log("[AuggioController] ARCore Extensions enabled");
        }

        // Enable and initialize tracking manager
        if (trackingManager != null)
        {
            trackingManager.gameObject.SetActive(true);
            trackingManager.enabled = true;
            trackingManager.Initialize();
            Debug.Log("[AuggioController] Tracking Manager enabled and initialized");
        }

        IsARActive = true;
        Debug.Log("[AuggioController] AR system started");
    }

    /// <summary>
    /// Disable entire AR system and stop searching.
    /// Call this when Find screen closes.
    /// </summary>
    public void StopAR()
    {
        Debug.Log("[AuggioController] Stopping AR system...");

        // Disable all AuggioObjectTracker GameObjects
        var trackers = FindObjectsByType<AuggioObjectTracker>(FindObjectsSortMode.None);
        foreach (var tracker in trackers)
        {
            if (tracker != null)
            {
                tracker.gameObject.SetActive(false);
            }
        }
        Debug.Log($"[AuggioController] Disabled {trackers.Length} AuggioObjectTracker objects");

        // Disable tracking manager (clears resolved objects)
        if (trackingManager != null)
        {
            trackingManager.gameObject.SetActive(false);
        }

        // Disable ARCore Extensions
        if (arCoreExtensions != null)
        {
            arCoreExtensions.gameObject.SetActive(false);
        }

        // Disable XR Origin
        if (xrOrigin != null)
        {
            xrOrigin.SetActive(false);
        }

        // Disable AR Session
        if (arSession != null)
        {
            arSession.gameObject.SetActive(false);
        }

        IsARActive = false;
        Debug.Log("[AuggioController] AR system stopped");
    }
}
