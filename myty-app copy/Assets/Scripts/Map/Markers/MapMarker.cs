using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class MapMarker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image iconImage;

    [Header("Settings")]
    [SerializeField] private Color mythologicalColor = new Color(0.8f, 0.2f, 0.3f);
    [SerializeField] private Color poiColor = new Color(0.5f, 0.5f, 0.5f);
    [SerializeField] private Color discoveredColor = new Color(0.3f, 0.8f, 0.3f);

    public MarkerData Data { get; private set; }
    public RectTransform RectTransform { get; private set; }

    public event Action<MapMarker> OnMarkerClicked;

    private Button _button;

    private void Awake()
    {
        RectTransform = GetComponent<RectTransform>();
        _button = GetComponent<Button>();

        if (_button != null)
        {
            _button.onClick.AddListener(HandleClick);
        }
    }

    public void Setup(MarkerData data)
    {
        Data = data;
        UpdateVisuals();
    }

    public void UpdateVisuals()
    {
        if (Data == null) return;

        // Set icon
        if (iconImage != null && Data.icon != null)
        {
            iconImage.sprite = Data.icon;
            iconImage.enabled = true;
        }
        else if (iconImage != null)
        {
            iconImage.enabled = false;
        }

        // Set color based on type and discovery state
        if (iconImage != null)
        {
            Color color;

            if (Data.isDiscovered)
            {
                color = discoveredColor;
            }
            else if (Data.markerType == MarkerType.Mythological)
            {
                color = Data.markerColor != default ? Data.markerColor : mythologicalColor;
            }
            else
            {
                color = poiColor;
            }

            iconImage.color = color;
        }

        // Update name for debugging
        gameObject.name = $"Marker_{Data.displayName}";
    }

    public void SetPosition(Vector2 localPosition)
    {
        RectTransform.anchoredPosition = localPosition;
    }

    private void HandleClick()
    {
        OnMarkerClicked?.Invoke(this);
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(HandleClick);
        }
    }
}
