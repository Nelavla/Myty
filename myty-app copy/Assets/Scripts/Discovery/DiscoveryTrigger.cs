using UnityEngine;

/// <summary>
/// Discovers a creature when this GameObject becomes active.
/// Attach to the object that appears when player finds a creature.
/// </summary>
public class DiscoveryTrigger : MonoBehaviour
{
    [Header("Creature to Discover")]
    [SerializeField] private CreatureData creature;
    [SerializeField] private MarkerData marker; // Alternative: use marker's creature

    [Header("Settings")]
    [SerializeField] private bool discoverOnEnable = true;

    [Header("References (Optional)")]
    [SerializeField] private DiscoveryNotification notification; // If null, will auto-find

    private void OnEnable()
    {
        if (discoverOnEnable)
        {
            TriggerDiscovery();
        }
    }

    /// <summary>
    /// Set the creature to discover at runtime
    /// </summary>
    public void SetCreature(CreatureData creatureData)
    {
        creature = creatureData;
    }

    /// <summary>
    /// Set the marker to discover at runtime
    /// </summary>
    public void SetMarker(MarkerData markerData)
    {
        marker = markerData;
    }

    /// <summary>
    /// Trigger the discovery manually
    /// </summary>
    public void TriggerDiscovery()
    {
        // Get creature ID
        string creatureId = null;
        string creatureName = null;

        if (creature != null)
        {
            creatureId = creature.creatureId;
            creatureName = creature.displayName;
        }
        else if (marker != null && marker.creature != null)
        {
            creatureId = marker.creature.creatureId;
            creatureName = marker.creature.displayName;
        }

        if (string.IsNullOrEmpty(creatureId))
        {
            Debug.LogWarning("[DiscoveryTrigger] No creature to discover!");
            return;
        }

        // Check if already discovered
        if (DiscoverySaveSystem.Instance != null &&
            DiscoverySaveSystem.Instance.IsDiscovered(creatureId))
        {
            Debug.Log($"[DiscoveryTrigger] {creatureName} was already discovered");
            return;
        }

        // Discover the creature
        if (DiscoverySaveSystem.Instance != null)
        {
            DiscoverySaveSystem.Instance.DiscoverCreature(creatureId);
        }

        // Show notification
        var notif = notification != null ? notification : FindFirstObjectByType<DiscoveryNotification>();
        if (notif != null)
        {
            notif.Show(creatureName);
        }

        Debug.Log($"[DiscoveryTrigger] Discovered: {creatureName}!");
    }
}
