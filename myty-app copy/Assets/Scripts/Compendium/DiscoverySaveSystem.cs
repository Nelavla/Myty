using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Saves and loads creature discovery state.
/// Uses PlayerPrefs for simplicity, can be extended to use JSON file.
/// </summary>
public class DiscoverySaveSystem : MonoBehaviour
{
    private const string SAVE_KEY = "DiscoveredCreatures";

    [Header("References")]
    [SerializeField] private CreatureDatabase creatureDatabase;

    private HashSet<string> _discoveredCreatureIds = new();

    public static DiscoverySaveSystem Instance { get; private set; }

    public event Action<string> OnCreatureDiscovered;
    public event Action OnDiscoveryDataLoaded;
    public event Action OnDiscoveryDataCleared;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadDiscoveryData();
    }

    public void LoadDiscoveryData()
    {
        _discoveredCreatureIds.Clear();

        string json = PlayerPrefs.GetString(SAVE_KEY, "");
        if (!string.IsNullOrEmpty(json))
        {
            try
            {
                var data = JsonUtility.FromJson<DiscoverySaveData>(json);
                if (data?.discoveredIds != null)
                {
                    foreach (var id in data.discoveredIds)
                    {
                        _discoveredCreatureIds.Add(id);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Failed to load discovery data: {e.Message}");
            }
        }

        Debug.Log($"Loaded {_discoveredCreatureIds.Count} discovered creatures");
        OnDiscoveryDataLoaded?.Invoke();
    }

    public void SaveDiscoveryData()
    {
        var data = new DiscoverySaveData
        {
            discoveredIds = new List<string>(_discoveredCreatureIds)
        };

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();

        Debug.Log($"Saved {_discoveredCreatureIds.Count} discovered creatures");
    }

    public bool IsDiscovered(string creatureId)
    {
        return _discoveredCreatureIds.Contains(creatureId);
    }

    public void DiscoverCreature(string creatureId)
    {
        if (string.IsNullOrEmpty(creatureId)) return;
        if (_discoveredCreatureIds.Contains(creatureId)) return;

        _discoveredCreatureIds.Add(creatureId);
        SaveDiscoveryData();

        Debug.Log($"Creature discovered: {creatureId}");
        OnCreatureDiscovered?.Invoke(creatureId);
    }

    public int DiscoveredCount => _discoveredCreatureIds.Count;

    public int TotalCount => creatureDatabase != null ? creatureDatabase.TotalCount : 0;

    public List<string> GetDiscoveredIds()
    {
        return new List<string>(_discoveredCreatureIds);
    }

    [ContextMenu("Clear All Discovery Data")]
    public void ClearAllDiscoveryData()
    {
        _discoveredCreatureIds.Clear();
        PlayerPrefs.DeleteKey(SAVE_KEY);
        PlayerPrefs.Save();
        Debug.Log("All discovery data cleared");
        OnDiscoveryDataCleared?.Invoke();
    }

    [ContextMenu("Discover All (Debug)")]
    public void DiscoverAll()
    {
        if (creatureDatabase == null) return;

        foreach (var creature in creatureDatabase.creatures)
        {
            if (creature != null && !string.IsNullOrEmpty(creature.creatureId))
            {
                _discoveredCreatureIds.Add(creature.creatureId);
            }
        }
        SaveDiscoveryData();
        Debug.Log("All creatures discovered (debug)");
    }

    [ContextMenu("Discover All From Markers (Debug)")]
    public void DiscoverAllFromMarkers()
    {
        var markerDatabase = FindFirstObjectByType<MarkerManager>()?.GetComponent<MarkerManager>();
        if (markerDatabase == null)
        {
            // Try to find MarkerDatabase asset directly
            var databases = Resources.FindObjectsOfTypeAll<MarkerDatabase>();
            if (databases.Length == 0)
            {
                Debug.LogError("No MarkerDatabase found!");
                return;
            }
        }

        // Find all creatures from scene markers
        var allMarkerData = Resources.FindObjectsOfTypeAll<MarkerData>();
        int count = 0;
        foreach (var marker in allMarkerData)
        {
            if (marker != null && marker.creature != null && !string.IsNullOrEmpty(marker.creature.creatureId))
            {
                if (!_discoveredCreatureIds.Contains(marker.creature.creatureId))
                {
                    _discoveredCreatureIds.Add(marker.creature.creatureId);
                    count++;
                }
            }
        }
        SaveDiscoveryData();
        Debug.Log($"Discovered {count} creatures from markers (debug)");
    }

    /// <summary>
    /// Manually discover a creature by ID (for debugging)
    /// </summary>
    public void DebugDiscoverCreature(string creatureId)
    {
        DiscoverCreature(creatureId);
    }

    [Serializable]
    private class DiscoverySaveData
    {
        public List<string> discoveredIds;
    }
}
