using UnityEngine;

public enum MarkerType
{
    Mythological,  // Colored - creatures to catch
    PointOfInterest // Gray - interesting places, no creatures
}

[CreateAssetMenu(fileName = "New Marker", menuName = "Myty/Marker Data")]
public class MarkerData : ScriptableObject
{
    [Header("Identity")]
    public string id;  // Unique ID for database sync
    public string displayName;

    [Header("Location")]
    public double latitude;
    public double longitude;

    [Header("Type")]
    public MarkerType markerType = MarkerType.Mythological;

    [Header("Creature (for Mythological markers)")]
    public CreatureData creature;  // Direct reference to creature data

    [Header("Visuals")]
    public Sprite icon;
    public Color markerColor = Color.red;

    [Header("Content (for POI markers without creature)")]
    [TextArea(2, 4)]
    public string shortDescription;

    [TextArea(4, 10)]
    public string fullDescription;

    // Convenience properties
    public string DisplayName => creature != null ? creature.displayName : displayName;
    public Sprite DisplayIcon => creature != null && creature.icon != null ? creature.icon : icon;
    public string Description => creature != null ? creature.shortDescription : shortDescription;

    // Runtime state (not saved in ScriptableObject)
    [System.NonSerialized] public bool isDiscovered;
    [System.NonSerialized] public System.DateTime? discoveredAt;
}
