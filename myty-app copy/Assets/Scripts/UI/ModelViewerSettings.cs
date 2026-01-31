using UnityEngine;

/// <summary>
/// Add this component to a model prefab to customize how it appears in the ModelViewer.
/// </summary>
public class ModelViewerSettings : MonoBehaviour
{
    [Header("Scale")]
    [Tooltip("Override the auto-calculated scale. Set to 0 to use auto-scale.")]
    [Range(0f, 5f)]
    public float overrideScale = 0f;

    [Header("Position Offset")]
    [Tooltip("Offset from the calculated center position.")]
    public Vector3 positionOffset = Vector3.zero;

    [Header("Rotation")]
    [Tooltip("Initial Y rotation in degrees.")]
    [Range(0f, 360f)]
    public float initialRotation = 0f;

    [Header("Camera")]
    [Tooltip("Override camera distance. Set to 0 to use default.")]
    [Range(0f, 10f)]
    public float overrideCameraDistance = 0f;

    [Header("Animation")]
    [Tooltip("How to handle animations on this model")]
    public AnimationMode animationMode = AnimationMode.PlayAnimation;

    [Tooltip("Lock the model to center position every frame (fixes root motion drift)")]
    public bool lockPosition = false;

    [Tooltip("Specific animation clip to play (optional)")]
    public AnimationClip overrideClip;

    [Header("Manual Bounds (for problematic models)")]
    [Tooltip("Skip automatic bounds calculation and use manual center point")]
    public bool useManualBounds = false;

    [Tooltip("Manual center offset from model origin (used when useManualBounds is true)")]
    public Vector3 manualCenterOffset = Vector3.zero;

    [Tooltip("Manual size for scale calculation (used when useManualBounds is true). Set to 0 to use overrideScale.")]
    public float manualSize = 1f;

    public enum AnimationMode
    {
        PlayAnimation,      // Let animations play normally
        DisableAnimator,    // Turn off all animations (T-pose or bind pose)
        FreezeFirstFrame,   // Play first frame only
        IdleOnly            // Only play idle animation if found
    }

    [Header("Live Preview (Play Mode Only)")]
    [Tooltip("Enable to see changes in real-time during Play mode")]
    public bool livePreview = false;

    private ModelViewer _activeViewer;

    private void Update()
    {
        if (livePreview && Application.isPlaying && _activeViewer == null)
        {
            _activeViewer = FindFirstObjectByType<ModelViewer>();
        }
    }

    private void OnValidate()
    {
        // When values change in inspector during play mode, refresh the view
        if (Application.isPlaying && livePreview)
        {
            RefreshViewer();
        }
    }

    private void RefreshViewer()
    {
        if (_activeViewer == null)
            _activeViewer = FindFirstObjectByType<ModelViewer>();

        if (_activeViewer != null)
        {
            _activeViewer.RefreshCurrentModel();
        }
    }

    [ContextMenu("Apply Settings Now")]
    public void ApplySettingsNow()
    {
        RefreshViewer();
    }
}
