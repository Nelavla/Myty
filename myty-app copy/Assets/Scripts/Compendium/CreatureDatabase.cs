using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CreatureDatabase", menuName = "Myty/Creature Database")]
public class CreatureDatabase : ScriptableObject
{
    [Header("All Creatures")]
    public List<CreatureData> creatures = new();

    private Dictionary<string, CreatureData> _idIndex;

    public void Initialize()
    {
        _idIndex = new Dictionary<string, CreatureData>();
        foreach (var creature in creatures)
        {
            if (creature != null && !string.IsNullOrEmpty(creature.creatureId))
            {
                _idIndex[creature.creatureId] = creature;
            }
        }
    }

    public CreatureData GetById(string id)
    {
        if (_idIndex == null) Initialize();
        return _idIndex != null && _idIndex.TryGetValue(id, out var creature) ? creature : null;
    }

    public List<CreatureData> GetByRarity(CreatureRarity rarity)
    {
        return creatures.FindAll(c => c != null && c.rarity == rarity);
    }

    public int TotalCount => creatures.Count;

#if UNITY_EDITOR
    [ContextMenu("Generate IDs for creatures without ID")]
    private void GenerateIds()
    {
        foreach (var creature in creatures)
        {
            if (creature != null && string.IsNullOrEmpty(creature.creatureId))
            {
                creature.creatureId = System.Guid.NewGuid().ToString();
                UnityEditor.EditorUtility.SetDirty(creature);
            }
        }
        UnityEditor.AssetDatabase.SaveAssets();
    }

    [ContextMenu("Populate from Marker Database")]
    private void PopulateFromMarkers()
    {
        var markerDb = UnityEditor.AssetDatabase.LoadAssetAtPath<MarkerDatabase>("Assets/Data/MarkerDatabase.asset");
        if (markerDb == null)
        {
            Debug.LogWarning("MarkerDatabase not found at Assets/Data/MarkerDatabase.asset");
            return;
        }

        var existingIds = new HashSet<string>();
        foreach (var c in creatures)
        {
            if (c != null && !string.IsNullOrEmpty(c.creatureId))
                existingIds.Add(c.creatureId);
        }

        foreach (var marker in markerDb.markers)
        {
            if (marker != null &&
                marker.markerType == MarkerType.Mythological &&
                marker.creature != null &&
                !string.IsNullOrEmpty(marker.creature.creatureId) &&
                !existingIds.Contains(marker.creature.creatureId))
            {
                Debug.Log($"Found new creature from marker: {marker.creature.creatureId} ({marker.creature.displayName})");
            }
        }
    }
#endif
}
