using UnityEngine;

/// <summary>
/// Adjusts RectTransform to fit within device safe area (handles notches, rounded corners).
/// Attach to any UI panel that should respect the safe area.
/// </summary>
[RequireComponent(typeof(RectTransform))]
[ExecuteAlways]
public class SafeArea : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool applyTop = true;
    [SerializeField] private bool applyBottom = true;
    [SerializeField] private bool applyLeft = true;
    [SerializeField] private bool applyRight = true;

    [Header("iOS Fallback (when Screen.safeArea fails)")]
    [SerializeField] private bool useIOSFallback = true;
    [SerializeField] private float iosTopInset = 59f; // iPhone 14/15 Pro dynamic island
    [SerializeField] private float iosBottomInset = 34f; // Home indicator

    [Header("Debug")]
    [SerializeField] private bool simulateNotch = false;
    [SerializeField] private float simulatedTopInset = 59f;
    [SerializeField] private float simulatedBottomInset = 34f;
    [SerializeField] private bool debugLog = false;

    private RectTransform _rectTransform;
    private Rect _lastSafeArea;
    private Vector2Int _lastScreenSize;
    private ScreenOrientation _lastOrientation;
    private Canvas _parentCanvas;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _parentCanvas = GetComponentInParent<Canvas>();
    }

    private void OnEnable()
    {
        ApplySafeArea();
    }

    private void Start()
    {
        ApplySafeArea();
    }

    private void Update()
    {
        // Check if safe area changed (orientation change, etc.)
        if (_lastSafeArea != Screen.safeArea ||
            _lastScreenSize.x != Screen.width ||
            _lastScreenSize.y != Screen.height ||
            _lastOrientation != Screen.orientation)
        {
            ApplySafeArea();
        }
    }

    private void ApplySafeArea()
    {
        if (_rectTransform == null)
            _rectTransform = GetComponent<RectTransform>();

        Rect safeArea = GetSafeArea();

        _lastSafeArea = Screen.safeArea;
        _lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        _lastOrientation = Screen.orientation;

        if (debugLog)
        {
            Debug.Log($"[SafeArea] Screen: {Screen.width}x{Screen.height}, SafeArea: {safeArea}, Orientation: {Screen.orientation}");
        }

        // Convert safe area to anchor values (0-1)
        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;

        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        // Apply only selected sides
        if (!applyLeft) anchorMin.x = 0;
        if (!applyBottom) anchorMin.y = 0;
        if (!applyRight) anchorMax.x = 1;
        if (!applyTop) anchorMax.y = 1;

        _rectTransform.anchorMin = anchorMin;
        _rectTransform.anchorMax = anchorMax;
        _rectTransform.offsetMin = Vector2.zero;
        _rectTransform.offsetMax = Vector2.zero;

        if (debugLog)
        {
            Debug.Log($"[SafeArea] Applied anchors: min={anchorMin}, max={anchorMax}");
        }
    }

    private Rect GetSafeArea()
    {
        // Editor simulation
#if UNITY_EDITOR
        if (simulateNotch)
        {
            return new Rect(
                0,
                simulatedBottomInset,
                Screen.width,
                Screen.height - simulatedTopInset - simulatedBottomInset
            );
        }
#endif

        Rect safeArea = Screen.safeArea;

        // Check if Screen.safeArea is reporting full screen (no insets)
        // This can happen in simulators or when the API doesn't work correctly
        bool safeAreaIsFullScreen = Mathf.Approximately(safeArea.x, 0) &&
                                     Mathf.Approximately(safeArea.y, 0) &&
                                     Mathf.Approximately(safeArea.width, Screen.width) &&
                                     Mathf.Approximately(safeArea.height, Screen.height);

#if UNITY_IOS
        // On iOS, if safe area reports full screen but we're on a notched device, use fallback
        if (useIOSFallback && safeAreaIsFullScreen && IsLikelyNotchedDevice())
        {
            float topInset = iosTopInset;
            float bottomInset = iosBottomInset;

            // Adjust for orientation
            if (Screen.orientation == ScreenOrientation.LandscapeLeft ||
                Screen.orientation == ScreenOrientation.LandscapeRight)
            {
                // In landscape, the notch is on the side
                return new Rect(
                    topInset,
                    bottomInset,
                    Screen.width - topInset - bottomInset,
                    Screen.height - bottomInset
                );
            }

            return new Rect(
                0,
                bottomInset,
                Screen.width,
                Screen.height - topInset - bottomInset
            );
        }
#endif

        return safeArea;
    }

    private bool IsLikelyNotchedDevice()
    {
        // Check aspect ratio - notched iPhones have taller screens
        float aspectRatio = (float)Screen.height / Screen.width;
        if (Screen.orientation == ScreenOrientation.LandscapeLeft ||
            Screen.orientation == ScreenOrientation.LandscapeRight)
        {
            aspectRatio = (float)Screen.width / Screen.height;
        }

        // iPhone X and later have aspect ratio ~2.16 (19.5:9)
        // iPhone 8 and earlier have aspect ratio ~1.78 (16:9)
        return aspectRatio > 2.0f;
    }

    [ContextMenu("Apply Safe Area Now")]
    public void ApplySafeAreaNow()
    {
        _rectTransform = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    [ContextMenu("Reset to Full Screen")]
    public void ResetToFullScreen()
    {
        _rectTransform = GetComponent<RectTransform>();
        _rectTransform.anchorMin = Vector2.zero;
        _rectTransform.anchorMax = Vector2.one;
        _rectTransform.offsetMin = Vector2.zero;
        _rectTransform.offsetMax = Vector2.zero;
    }

    [ContextMenu("Debug Log Safe Area")]
    public void DebugLogSafeArea()
    {
        Debug.Log($"[SafeArea Debug] Screen: {Screen.width}x{Screen.height}");
        Debug.Log($"[SafeArea Debug] Screen.safeArea: {Screen.safeArea}");
        Debug.Log($"[SafeArea Debug] Orientation: {Screen.orientation}");
        Debug.Log($"[SafeArea Debug] IsLikelyNotched: {IsLikelyNotchedDevice()}");
        Debug.Log($"[SafeArea Debug] Calculated SafeArea: {GetSafeArea()}");
    }
}
