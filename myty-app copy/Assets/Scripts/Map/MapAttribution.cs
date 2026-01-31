using UnityEngine;
using TMPro;

/// <summary>
/// Displays required OpenStreetMap attribution.
/// Attach to a TextMeshProUGUI component.
/// </summary>
[RequireComponent(typeof(TextMeshProUGUI))]
public class MapAttribution : MonoBehaviour
{
    [SerializeField] private OSMMapLoader mapLoader;

    private TextMeshProUGUI _text;

    private void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
        UpdateAttribution();
    }

    private void Start()
    {
        if (mapLoader != null)
        {
            mapLoader.OnMapUpdated += UpdateAttribution;
        }
    }

    private void OnDestroy()
    {
        if (mapLoader != null)
        {
            mapLoader.OnMapUpdated -= UpdateAttribution;
        }
    }

    private void UpdateAttribution()
    {
        string attribution = mapLoader != null
            ? GetAttributionForProvider(mapLoader)
            : "(c) OpenStreetMap contributors";

        _text.text = attribution;
    }

    private string GetAttributionForProvider(OSMMapLoader loader)
    {
        // All providers using OSM data require this attribution
        return "(c) OpenStreetMap contributors";
    }
}
