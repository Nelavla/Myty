using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MarkerDatabase", menuName = "Myty/Marker Database")]
public class MarkerDatabase : ScriptableObject
{
    [Header("All Markers")]
    public List<MarkerData> markers = new();

    // Index for quick lookups
    private Dictionary<string, MarkerData> _idIndex;

    public void Initialize()
    {
        _idIndex = new Dictionary<string, MarkerData>();
        foreach (var marker in markers)
        {
            if (marker != null && !string.IsNullOrEmpty(marker.id))
            {
                _idIndex[marker.id] = marker;
            }
        }
    }

    public MarkerData GetById(string id)
    {
        if (_idIndex == null) Initialize();
        return _idIndex.TryGetValue(id, out var marker) ? marker : null;
    }

    public List<MarkerData> GetByType(MarkerType type)
    {
        return markers.FindAll(m => m != null && m.markerType == type);
    }

    public List<MarkerData> GetMythologicalMarkers()
    {
        return GetByType(MarkerType.Mythological);
    }

    public List<MarkerData> GetPointsOfInterest()
    {
        return GetByType(MarkerType.PointOfInterest);
    }

    public List<MarkerData> GetDiscoveredMarkers()
    {
        return markers.FindAll(m => m != null && m.isDiscovered);
    }

    public List<MarkerData> GetUndiscoveredMarkers()
    {
        return markers.FindAll(m => m != null && !m.isDiscovered);
    }

    public List<CreatureData> GetUniqueCreatures()
    {
        var creatures = new List<CreatureData>();
        var seen = new HashSet<string>();

        foreach (var marker in markers)
        {
            if (marker != null &&
                marker.markerType == MarkerType.Mythological &&
                marker.creature != null &&
                !string.IsNullOrEmpty(marker.creature.creatureId) &&
                !seen.Contains(marker.creature.creatureId))
            {
                creatures.Add(marker.creature);
                seen.Add(marker.creature.creatureId);
            }
        }

        return creatures;
    }

    public MarkerData GetMarkerForCreature(CreatureData creature)
    {
        if (creature == null) return null;
        return markers.Find(m => m != null && m.creature == creature);
    }

    public MarkerData GetMarkerForCreature(string creatureId)
    {
        if (string.IsNullOrEmpty(creatureId)) return null;
        return markers.Find(m => m != null && m.creature != null && m.creature.creatureId == creatureId);
    }

#if UNITY_EDITOR
    [ContextMenu("Generate IDs for markers without ID")]
    private void GenerateIds()
    {
        foreach (var marker in markers)
        {
            if (marker != null && string.IsNullOrEmpty(marker.id))
            {
                marker.id = System.Guid.NewGuid().ToString();
                UnityEditor.EditorUtility.SetDirty(marker);
            }
        }
    }
#endif
}
