using UnityEngine;

/// <summary>
/// Creates a panel structure that respects safe area while allowing
/// background to extend to screen edges.
///
/// Structure:
/// - This GameObject (full screen background)
///   - SafeAreaContent (respects safe area, contains actual UI)
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SafeAreaPanel : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool respectTopSafeArea = true;
    [SerializeField] private bool respectBottomSafeArea = true;
    [SerializeField] private bool respectLeftSafeArea = true;
    [SerializeField] private bool respectRightSafeArea = true;

    [Header("Additional Padding")]
    [SerializeField] private float additionalTopPadding = 0f;
    [SerializeField] private float additionalBottomPadding = 0f;

    [Header("Debug")]
    [SerializeField] private bool simulateNotch = false;
    [SerializeField] private float simulatedTopInset = 47f;
    [SerializeField] private float simulatedBottomInset = 34f;

    private RectTransform _contentRect;
    private Rect _lastSafeArea;
    private Vector2Int _lastScreenSize;

    public RectTransform ContentRect => _contentRect;

    private void Awake()
    {
        SetupContentPanel();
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

    private void SetupContentPanel()
    {
        // Find or create content panel
        var existingContent = transform.Find("SafeAreaContent");
        if (existingContent != null)
        {
            _contentRect = existingContent.GetComponent<RectTransform>();
        }
        else
        {
            var contentGO = new GameObject("SafeAreaContent");
            contentGO.transform.SetParent(transform, false);
            _contentRect = contentGO.AddComponent<RectTransform>();
            _contentRect.anchorMin = Vector2.zero;
            _contentRect.anchorMax = Vector2.one;
            _contentRect.offsetMin = Vector2.zero;
            _contentRect.offsetMax = Vector2.zero;
        }
    }

    private void ApplySafeArea()
    {
        if (_contentRect == null) return;

        Rect safeArea = GetSafeArea();

        _lastSafeArea = Screen.safeArea;
        _lastScreenSize = new Vector2Int(Screen.width, Screen.height);

        // Calculate offsets in pixels
        float topOffset = Screen.height - (safeArea.y + safeArea.height);
        float bottomOffset = safeArea.y;
        float leftOffset = safeArea.x;
        float rightOffset = Screen.width - (safeArea.x + safeArea.width);

        // Apply only selected sides
        if (!respectTopSafeArea) topOffset = 0;
        if (!respectBottomSafeArea) bottomOffset = 0;
        if (!respectLeftSafeArea) leftOffset = 0;
        if (!respectRightSafeArea) rightOffset = 0;

        // Add additional padding
        topOffset += additionalTopPadding;
        bottomOffset += additionalBottomPadding;

        // Convert to anchor-relative offsets
        // We use anchors at 0,0 and 1,1 with offsets
        _contentRect.anchorMin = Vector2.zero;
        _contentRect.anchorMax = Vector2.one;
        _contentRect.offsetMin = new Vector2(leftOffset, bottomOffset);
        _contentRect.offsetMax = new Vector2(-rightOffset, -topOffset);
    }

    private Rect GetSafeArea()
    {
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
        return Screen.safeArea;
    }

    [ContextMenu("Refresh Safe Area")]
    public void RefreshSafeArea()
    {
        SetupContentPanel();
        ApplySafeArea();
    }
}
