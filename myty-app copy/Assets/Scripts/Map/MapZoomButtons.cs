using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Simple zoom button controller for the map.
/// </summary>
public class MapZoomButtons : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OSMMapLoader mapLoader;
    [SerializeField] private Button zoomInButton;
    [SerializeField] private Button zoomOutButton;
    [SerializeField] private TextMeshProUGUI zoomLevelText;

    [Header("Settings")]
    [SerializeField] private int minZoom = 1;
    [SerializeField] private int maxZoom = 19;

    private void Start()
    {
        if (zoomInButton != null)
            zoomInButton.onClick.AddListener(OnZoomIn);

        if (zoomOutButton != null)
            zoomOutButton.onClick.AddListener(OnZoomOut);

        if (mapLoader != null)
            mapLoader.OnMapUpdated += UpdateUI;

        UpdateUI();
    }

    private void OnDestroy()
    {
        if (zoomInButton != null)
            zoomInButton.onClick.RemoveListener(OnZoomIn);

        if (zoomOutButton != null)
            zoomOutButton.onClick.RemoveListener(OnZoomOut);

        if (mapLoader != null)
            mapLoader.OnMapUpdated -= UpdateUI;
    }

    private void OnZoomIn()
    {
        if (mapLoader != null && mapLoader.CurrentZoom < maxZoom)
        {
            mapLoader.ZoomIn();
        }
    }

    private void OnZoomOut()
    {
        if (mapLoader != null && mapLoader.CurrentZoom > minZoom)
        {
            mapLoader.ZoomOut();
        }
    }

    private void UpdateUI()
    {
        if (mapLoader == null) return;

        int currentZoom = mapLoader.CurrentZoom;

        if (zoomInButton != null)
            zoomInButton.interactable = currentZoom < maxZoom;

        if (zoomOutButton != null)
            zoomOutButton.interactable = currentZoom > minZoom;

        if (zoomLevelText != null)
            zoomLevelText.text = $"{currentZoom}";
    }
}
