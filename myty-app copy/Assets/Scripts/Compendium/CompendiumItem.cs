using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CompendiumItem : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject discoveredOverlay;
    [SerializeField] private GameObject undiscoveredOverlay;
    [SerializeField] private Image rarityIndicator;

    [Header("Colors")]
    [SerializeField] private Color discoveredBgColor = new Color(0.2f, 0.25f, 0.3f);
    [SerializeField] private Color undiscoveredBgColor = new Color(0.15f, 0.15f, 0.18f);
    [SerializeField] private Color commonColor = new Color(0.6f, 0.6f, 0.6f);
    [SerializeField] private Color uncommonColor = new Color(0.3f, 0.8f, 0.3f);
    [SerializeField] private Color rareColor = new Color(0.3f, 0.5f, 1f);
    [SerializeField] private Color legendaryColor = new Color(1f, 0.7f, 0.2f);

    public CreatureData CreatureData { get; private set; }
    public bool IsDiscovered { get; private set; }

    public event Action<CompendiumItem> OnItemClicked;

    private Button _button;
    private Sprite _defaultIcon;

    private void Awake()
    {
        _button = GetComponent<Button>();

        // Store the default icon from prefab
        if (iconImage != null)
            _defaultIcon = iconImage.sprite;
        if (_button == null)
            _button = gameObject.AddComponent<Button>();

        _button.onClick.AddListener(HandleClick);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(HandleClick);
    }

    public void Setup(CreatureData creature, bool isDiscovered)
    {
        CreatureData = creature;
        IsDiscovered = isDiscovered;

        UpdateVisuals();
    }

    public void SetDiscovered(bool discovered)
    {
        IsDiscovered = discovered;
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (CreatureData == null) return;

        // Name
        if (nameText != null)
        {
            nameText.text = IsDiscovered ? CreatureData.displayName : "???";
        }

        // Status text
        if (statusText != null)
        {
            statusText.text = IsDiscovered ? "Discovered" : "Not found";
            statusText.color = IsDiscovered ? Color.green : Color.gray;
        }

        // Icon
        if (iconImage != null)
        {
            if (IsDiscovered && CreatureData.icon != null)
            {
                iconImage.sprite = CreatureData.icon;
                iconImage.color = Color.white;
            }
            else
            {
                // Keep the default icon from prefab for undiscovered items
                iconImage.sprite = _defaultIcon;
                iconImage.color = Color.white;
            }
        }

        // Background
        if (backgroundImage != null)
        {
            backgroundImage.color = IsDiscovered ? discoveredBgColor : undiscoveredBgColor;
        }

        // Overlays
        if (discoveredOverlay != null)
            discoveredOverlay.SetActive(IsDiscovered);
        if (undiscoveredOverlay != null)
            undiscoveredOverlay.SetActive(!IsDiscovered);

        // Rarity indicator
        if (rarityIndicator != null)
        {
            rarityIndicator.color = GetRarityColor(CreatureData.rarity);
            rarityIndicator.gameObject.SetActive(IsDiscovered);
        }

        // Update name for debugging
        gameObject.name = $"Compendium_{CreatureData.displayName}";
    }

    private Color GetRarityColor(CreatureRarity rarity)
    {
        return rarity switch
        {
            CreatureRarity.Common => commonColor,
            CreatureRarity.Uncommon => uncommonColor,
            CreatureRarity.Rare => rareColor,
            CreatureRarity.Legendary => legendaryColor,
            _ => commonColor
        };
    }

    private void HandleClick()
    {
        OnItemClicked?.Invoke(this);
    }
}
