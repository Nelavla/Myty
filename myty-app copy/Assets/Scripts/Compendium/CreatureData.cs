using UnityEngine;

[CreateAssetMenu(fileName = "New Creature", menuName = "Myty/Creature Data")]
public class CreatureData : ScriptableObject
{
    [Header("Identity")]
    public string creatureId;
    public string displayName;

    [Header("Visuals")]
    public Sprite icon;
    public Sprite fullImage;
    public GameObject model3D; // For AR/detail view later

    [Header("Description")]
    [TextArea(2, 4)]
    public string shortDescription;

    [TextArea(4, 10)]
    public string fullDescription;

    [Header("Lore")]
    [TextArea(4, 10)]
    public string mythology;
    public string origin; // e.g., "Czech folklore"

    [Header("Rarity")]
    public CreatureRarity rarity = CreatureRarity.Common;
}

public enum CreatureRarity
{
    Common,
    Uncommon,
    Rare,
    Legendary
}
