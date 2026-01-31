using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FindScreen : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text titleText;

    [Header("AR Settings")]
    [SerializeField] private bool controlAnchorSearching = true;

    private MarkerData _targetMarker;

    private void OnEnable()
    {
        Debug.Log($"[FindScreen] Opened. Target: {_targetMarker?.DisplayName ?? "none"}");
        Debug.Log($"[FindScreen] controlAnchorSearching: {controlAnchorSearching}, AuggioController.Instance: {(AuggioController.Instance != null ? "exists" : "NULL")}");

        // Start AR system when Find screen opens
        if (controlAnchorSearching && AuggioController.Instance != null)
        {
            Debug.Log("[FindScreen] Calling StartAR...");
            AuggioController.Instance.StartAR();
        }
        else
        {
            Debug.LogWarning("[FindScreen] Cannot start AR - check controlAnchorSearching or AuggioController.Instance");
        }
    }

    private void OnDisable()
    {
        Debug.Log("[FindScreen] Closed");

        // Stop AR system when Find screen closes
        if (controlAnchorSearching && AuggioController.Instance != null)
        {
            AuggioController.Instance.StopAR();
        }
    }

    /// <summary>
    /// Set the marker/creature to find (called from MarkerPopup)
    /// </summary>
    public void SetTargetMarker(MarkerData marker)
    {
        _targetMarker = marker;
        Debug.Log($"[FindScreen] Target set: {marker?.DisplayName}");
    }

    /// <summary>
    /// Get the current target marker
    /// </summary>
    public MarkerData TargetMarker => _targetMarker;
}
