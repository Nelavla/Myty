using UnityEngine;

/// <summary>
/// Handles bottom safe area for tab bars and bottom panels.
/// Adjusts the panel height and content offset based on device safe area.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class BottomSafeAreaHandler : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float baseHeight = 80f;
    [SerializeField] private float minBottomPadding = 10f;

    [Header("Debug")]
    [SerializeField] private bool simulateHomeIndicator = false;
    [SerializeField] private float simulatedBottomInset = 34f;

    private RectTransform _rectTransform;
    private RectTransform _contentRect;
    private Rect _lastSafeArea;
    private Vector2Int _lastScreenSize;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();

        // Find content child
        var content = transform.Find("Content");
        if (content != null)
        {
            _contentRect = content.GetComponent<RectTransform>();
        }
    }

    private void Start()
    {
        ApplySafeArea();
    }

    private void Update()
    {
        if (_lastSafeArea != Screen.safeArea ||
            _lastScreenSize.x != Screen.width ||
            _lastScreenSize.y != Screen.height)
        {
            ApplySafeArea();
        }
    }

    private void ApplySafeArea()
    {
        float bottomInset = GetBottomInset();

        _lastSafeArea = Screen.safeArea;
        _lastScreenSize = new Vector2Int(Screen.width, Screen.height);

        // Ensure minimum padding
        float bottomPadding = Mathf.Max(bottomInset, minBottomPadding);

        // Adjust panel height
        if (_rectTransform != null)
        {
            _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, baseHeight + bottomPadding);
        }

        // Adjust content offset
        if (_contentRect != null)
        {
            _contentRect.offsetMin = new Vector2(0, bottomPadding);
        }
    }

    private float GetBottomInset()
    {
#if UNITY_EDITOR
        if (simulateHomeIndicator)
        {
            return simulatedBottomInset;
        }
#endif
        Rect safeArea = Screen.safeArea;
        return safeArea.y; // Bottom inset is the y position of safe area
    }

    [ContextMenu("Refresh Safe Area")]
    public void RefreshSafeArea()
    {
        _rectTransform = GetComponent<RectTransform>();
        var content = transform.Find("Content");
        if (content != null)
        {
            _contentRect = content.GetComponent<RectTransform>();
        }
        ApplySafeArea();
    }

    /// <summary>
    /// Returns the total height of the tab bar including safe area padding.
    /// Useful for other UI elements that need to position above the tab bar.
    /// </summary>
    public float GetTotalHeight()
    {
        return _rectTransform != null ? _rectTransform.sizeDelta.y : baseHeight;
    }
}
