using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Popup displayed when clicking on a map marker.
/// Shows different content for POI vs Mythological markers.
/// </summary>
public class MarkerPopup : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text typeText;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text shortDescriptionText;
    [SerializeField] private TMP_Text fullDescriptionText;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Buttons")]
    [SerializeField] private Button closeButton;
    [SerializeField] private Button findButton;
    [SerializeField] private GameObject findButtonContainer;

    [Header("Colors")]
    [SerializeField] private Color creatureNestColor = new Color(0.8f, 0.3f, 0.4f);
    [SerializeField] private Color poiTypeColor = new Color(0.5f, 0.5f, 0.5f);

    [Header("Default Icons")]
    [SerializeField] private Sprite poiIcon;
    [SerializeField] private Sprite creatureNestIcon; // Question mark

    private MarkerData _currentMarker;
    private BottomTabBar _tabBar;
    private FindScreen _findScreen;

    public event Action OnPopupClosed;
    public event Action<MarkerData> OnFindRequested;

    private void Awake()
    {
        _tabBar = FindFirstObjectByType<BottomTabBar>();
        _findScreen = FindFirstObjectByType<FindScreen>();

        if (closeButton != null)
            closeButton.onClick.AddListener(Close);

        if (findButton != null)
            findButton.onClick.AddListener(OnFindClicked);

        // Start hidden
        if (popupPanel != null)
            popupPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (closeButton != null)
            closeButton.onClick.RemoveListener(Close);

        if (findButton != null)
            findButton.onClick.RemoveListener(OnFindClicked);
    }

    /// <summary>
    /// Show the popup for a specific marker
    /// </summary>
    public void Show(MarkerData marker)
    {
        if (marker == null) return;

        _currentMarker = marker;

        // Set title (always from marker, not creature)
        if (titleText != null)
            titleText.text = marker.displayName;

        // Set type label
        if (typeText != null)
        {
            if (marker.markerType == MarkerType.Mythological)
            {
                typeText.text = "Creature Nest";
                typeText.color = creatureNestColor;
            }
            else
            {
                typeText.text = "Point of Interest";
                typeText.color = poiTypeColor;
            }
        }

        // Set icon (use default icons based on type)
        if (iconImage != null)
        {
            Sprite icon = marker.markerType == MarkerType.Mythological ? creatureNestIcon : poiIcon;
            if (icon != null)
            {
                iconImage.sprite = icon;
                iconImage.gameObject.SetActive(true);
            }
            else
            {
                iconImage.gameObject.SetActive(false);
            }
        }

        // Set descriptions (always from marker, not creature)
        string shortDesc = marker.shortDescription;
        string fullDesc = marker.fullDescription;

        if (shortDescriptionText != null)
        {
            shortDescriptionText.text = shortDesc;
            shortDescriptionText.gameObject.SetActive(!string.IsNullOrEmpty(shortDesc));
        }

        if (fullDescriptionText != null)
        {
            fullDescriptionText.text = fullDesc;
            fullDescriptionText.gameObject.SetActive(!string.IsNullOrEmpty(fullDesc));
        }

        // Show/hide Find button based on marker type
        if (findButtonContainer != null)
        {
            findButtonContainer.SetActive(marker.markerType == MarkerType.Mythological);
        }
        else if (findButton != null)
        {
            findButton.gameObject.SetActive(marker.markerType == MarkerType.Mythological);
        }

        // Reset scroll position
        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 1f;
        }

        // Show popup
        if (popupPanel != null)
            popupPanel.SetActive(true);

        Debug.Log($"[MarkerPopup] Showing popup for: {marker.DisplayName} ({marker.markerType})");
    }

    /// <summary>
    /// Close the popup
    /// </summary>
    public void Close()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);

        _currentMarker = null;
        OnPopupClosed?.Invoke();

        Debug.Log("[MarkerPopup] Popup closed");
    }

    /// <summary>
    /// Check if popup is currently visible
    /// </summary>
    public bool IsVisible => popupPanel != null && popupPanel.activeSelf;

    private void OnFindClicked()
    {
        if (_currentMarker == null) return;

        var marker = _currentMarker;

        // Close popup first
        Close();

        // Notify listeners
        OnFindRequested?.Invoke(marker);

        // Set target creature on FindScreen if available
        if (_findScreen != null)
        {
            _findScreen.SetTargetMarker(marker);
        }

        // Switch to Find tab
        if (_tabBar != null)
        {
            _tabBar.SelectTab(BottomTabBar.Tab.Find);
        }

        Debug.Log($"[MarkerPopup] Find requested for: {marker.DisplayName}");
    }
}
