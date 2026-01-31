using System;
using System.Collections.Generic;
using UnityEngine;

public class MarkerManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OSMMapLoader mapLoader;
    [SerializeField] private RectTransform markersContainer;
    [SerializeField] private MapMarker markerPrefab;
    [SerializeField] private MarkerPopup markerPopup;

    [Header("Data")]
    [SerializeField] private MarkerDatabase markerDatabase;

    [Header("Settings")]
    [SerializeField] private float markerSize = 40f;

    // Active markers
    private Dictionary<string, MapMarker> _activeMarkers = new();

    // Events
    public event Action<MarkerData> OnMarkerSelected;

    private void Start()
    {
        if (markerDatabase != null)
        {
            markerDatabase.Initialize();
            SpawnMarkers();
        }

        if (mapLoader != null)
        {
            mapLoader.OnMapUpdated += UpdateMarkerPositions;
        }
    }

    private void OnDestroy()
    {
        if (mapLoader != null)
        {
            mapLoader.OnMapUpdated -= UpdateMarkerPositions;
        }
    }

    public void SpawnMarkers()
    {
        if (markerDatabase == null || markerPrefab == null) return;

        // Clear existing markers
        foreach (var marker in _activeMarkers.Values)
        {
            if (marker != null)
            {
                Destroy(marker.gameObject);
            }
        }
        _activeMarkers.Clear();

        // Spawn new markers
        foreach (var data in markerDatabase.markers)
        {
            if (data == null) continue;
            SpawnMarker(data);
        }

        UpdateMarkerPositions();
    }

    private MapMarker SpawnMarker(MarkerData data)
    {
        var markerGO = Instantiate(markerPrefab.gameObject, markersContainer);
        var marker = markerGO.GetComponent<MapMarker>();

        marker.Setup(data);
        marker.OnMarkerClicked += HandleMarkerClicked;

        // Set size
        marker.RectTransform.sizeDelta = new Vector2(markerSize, markerSize);

        _activeMarkers[data.id] = marker;

        return marker;
    }

    public void UpdateMarkerPositions()
    {
        if (mapLoader == null) return;

        foreach (var kvp in _activeMarkers)
        {
            var marker = kvp.Value;
            if (marker == null || marker.Data == null) continue;

            Vector2 localPos = mapLoader.LatLngToLocalPosition(
                marker.Data.latitude,
                marker.Data.longitude
            );

            marker.SetPosition(localPos);
        }
    }

    private void HandleMarkerClicked(MapMarker marker)
    {
        if (marker?.Data == null) return;

        var data = marker.Data;
        Debug.Log($"=== Marker Clicked ===\n" +
                  $"Name: {data.displayName}\n" +
                  $"Type: {data.markerType}\n" +
                  $"Location: {data.latitude:F6}, {data.longitude:F6}\n" +
                  $"Description: {data.shortDescription}\n" +
                  $"Discovered: {data.isDiscovered}");

        // Show popup
        if (markerPopup != null)
        {
            markerPopup.Show(data);
        }

        OnMarkerSelected?.Invoke(data);
    }

    // Public methods for external use

    public void RefreshMarker(string markerId)
    {
        if (_activeMarkers.TryGetValue(markerId, out var marker))
        {
            marker.UpdateVisuals();
        }
    }

    public void RefreshAllMarkers()
    {
        foreach (var marker in _activeMarkers.Values)
        {
            marker?.UpdateVisuals();
        }
    }

    public MapMarker GetMarker(string markerId)
    {
        return _activeMarkers.TryGetValue(markerId, out var marker) ? marker : null;
    }

    public void CenterOnMarker(string markerId)
    {
        if (markerDatabase == null || mapLoader == null) return;

        var data = markerDatabase.GetById(markerId);
        if (data != null)
        {
            mapLoader.SetCenter(data.latitude, data.longitude);
        }
    }

    public void CenterOnMarker(MarkerData data)
    {
        if (data == null || mapLoader == null) return;
        mapLoader.SetCenter(data.latitude, data.longitude);
    }
}
