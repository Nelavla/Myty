using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CompendiumScreen : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MarkerDatabase markerDatabase;
    [SerializeField] private Transform itemsContainer;
    [SerializeField] private CompendiumItem itemPrefab;

    [Header("UI Elements")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Slider progressBar;

    [Header("Popup")]
    [SerializeField] private GameObject undiscoveredPopup;
    [SerializeField] private TMP_Text popupTitleText;
    [SerializeField] private TMP_Text popupMessageText;
    [SerializeField] private Button popupShowOnMapButton;
    [SerializeField] private Button popupCloseButton;

    [Header("Detail Screen")]
    [SerializeField] private GameObject detailScreen;
    [SerializeField] private Image detailImage;
    [SerializeField] private TMP_Text detailNameText;
    [SerializeField] private TMP_Text detailDescriptionText;
    [SerializeField] private TMP_Text detailMythologyText;
    [SerializeField] private TMP_Text detailRarityText;
    [SerializeField] private TMP_Text detailOriginText;
    [SerializeField] private Button detailCloseButton;
    [SerializeField] private Button detailShowOnMapButton;
    [SerializeField] private ModelViewer modelViewer;

    private List<CompendiumItem> _items = new();
    private CreatureData _selectedCreature;
    private BottomTabBar _tabBar;

    private void Awake()
    {
        _tabBar = FindFirstObjectByType<BottomTabBar>();

        // Setup popup buttons
        if (popupShowOnMapButton != null)
            popupShowOnMapButton.onClick.AddListener(OnShowOnMapClicked);
        if (popupCloseButton != null)
            popupCloseButton.onClick.AddListener(ClosePopup);

        // Setup detail buttons
        if (detailCloseButton != null)
            detailCloseButton.onClick.AddListener(CloseDetailScreen);
        if (detailShowOnMapButton != null)
            detailShowOnMapButton.onClick.AddListener(OnShowOnMapClicked);
    }

    private void OnEnable()
    {
        RefreshList();

        if (DiscoverySaveSystem.Instance != null)
        {
            DiscoverySaveSystem.Instance.OnCreatureDiscovered += OnCreatureDiscovered;
            DiscoverySaveSystem.Instance.OnDiscoveryDataCleared += OnDiscoveryDataCleared;
        }
    }

    private void OnDisable()
    {
        if (DiscoverySaveSystem.Instance != null)
        {
            DiscoverySaveSystem.Instance.OnCreatureDiscovered -= OnCreatureDiscovered;
            DiscoverySaveSystem.Instance.OnDiscoveryDataCleared -= OnDiscoveryDataCleared;
        }
    }

    private void OnDiscoveryDataCleared()
    {
        Debug.Log("[Compendium] Discovery data cleared, refreshing list");
        RefreshList();
    }

    private void OnDestroy()
    {
        if (popupShowOnMapButton != null)
            popupShowOnMapButton.onClick.RemoveListener(OnShowOnMapClicked);
        if (popupCloseButton != null)
            popupCloseButton.onClick.RemoveListener(ClosePopup);
        if (detailCloseButton != null)
            detailCloseButton.onClick.RemoveListener(CloseDetailScreen);
        if (detailShowOnMapButton != null)
            detailShowOnMapButton.onClick.RemoveListener(OnShowOnMapClicked);
    }

    public void RefreshList()
    {
        Debug.Log("[Compendium] RefreshList called");

        if (markerDatabase == null)
        {
            Debug.LogError("[Compendium] MarkerDatabase is not assigned!");
            return;
        }

        if (itemPrefab == null)
        {
            Debug.LogError("[Compendium] ItemPrefab is not assigned!");
            return;
        }

        if (itemsContainer == null)
        {
            Debug.LogError("[Compendium] ItemsContainer is not assigned!");
            return;
        }

        // Clear existing items
        foreach (var item in _items)
        {
            if (item != null)
                Destroy(item.gameObject);
        }
        _items.Clear();

        // Get unique creatures from markers
        var creatures = markerDatabase.GetUniqueCreatures();
        Debug.Log($"[Compendium] Found {creatures.Count} unique creatures from {markerDatabase.markers.Count} markers");

        // Debug: Check markers
        foreach (var marker in markerDatabase.markers)
        {
            if (marker == null)
            {
                Debug.LogWarning("[Compendium] Found null marker in database");
                continue;
            }

            if (marker.markerType != MarkerType.Mythological)
            {
                Debug.Log($"[Compendium] Marker '{marker.displayName}' is type {marker.markerType}, not Mythological");
                continue;
            }

            if (marker.creature == null)
            {
                Debug.LogWarning($"[Compendium] Marker '{marker.displayName}' has no creature assigned!");
                continue;
            }

            if (string.IsNullOrEmpty(marker.creature.creatureId))
            {
                Debug.LogWarning($"[Compendium] Creature on marker '{marker.displayName}' has no creatureId!");
            }
        }

        int discoveredCount = 0;

        foreach (var creature in creatures)
        {
            if (creature == null) continue;

            bool isDiscovered = DiscoverySaveSystem.Instance != null &&
                                DiscoverySaveSystem.Instance.IsDiscovered(creature.creatureId);

            if (isDiscovered) discoveredCount++;

            var item = CreateItem(creature, isDiscovered);
            if (item != null)
            {
                _items.Add(item);
                Debug.Log($"[Compendium] Created item for: {creature.displayName}");
            }
        }

        // Update progress
        UpdateProgress(discoveredCount, creatures.Count);
        Debug.Log($"[Compendium] Refresh complete. {_items.Count} items created.");
    }

    private CompendiumItem CreateItem(CreatureData creature, bool isDiscovered)
    {
        if (itemPrefab == null || itemsContainer == null) return null;

        var itemGO = Instantiate(itemPrefab.gameObject, itemsContainer);
        var item = itemGO.GetComponent<CompendiumItem>();

        item.Setup(creature, isDiscovered);
        item.OnItemClicked += HandleItemClicked;

        // Debug item placement
        var rect = itemGO.GetComponent<RectTransform>();
        if (rect != null)
        {
            Debug.Log($"[Compendium] Item '{creature.displayName}' created at pos:{rect.anchoredPosition}, size:{rect.sizeDelta}, active:{itemGO.activeSelf}");
        }

        // Make sure item is active
        itemGO.SetActive(true);

        return item;
    }

    private void UpdateProgress(int discovered, int total)
    {
        if (progressText != null)
        {
            progressText.text = $"{discovered} / {total}";
        }

        if (progressBar != null)
        {
            progressBar.value = total > 0 ? (float)discovered / total : 0f;
        }
    }

    private void HandleItemClicked(CompendiumItem item)
    {
        if (item?.CreatureData == null) return;

        _selectedCreature = item.CreatureData;

        if (item.IsDiscovered)
        {
            ShowDetailScreen(item.CreatureData);
        }
        else
        {
            ShowUndiscoveredPopup(item.CreatureData);
        }
    }

    private void ShowUndiscoveredPopup(CreatureData creature)
    {
        if (undiscoveredPopup == null) return;

        if (popupTitleText != null)
            popupTitleText.text = "Creature Not Found";

        if (popupMessageText != null)
            popupMessageText.text = "You haven't discovered this creature yet. Visit its location on the map to find it!";

        undiscoveredPopup.SetActive(true);
    }

    public void ClosePopup()
    {
        if (undiscoveredPopup != null)
            undiscoveredPopup.SetActive(false);
    }

    private void ShowDetailScreen(CreatureData creature)
    {
        if (detailScreen == null) return;

        // Hide bottom tab bar
        if (_tabBar != null)
            _tabBar.gameObject.SetActive(false);

        // Activate screen FIRST so ModelViewer.Awake() runs before we set the model
        detailScreen.SetActive(true);

        if (detailNameText != null)
            detailNameText.text = creature.displayName;

        if (detailRarityText != null)
        {
            detailRarityText.text = creature.rarity.ToString();
            detailRarityText.color = GetRarityColor(creature.rarity);
        }

        if (detailOriginText != null)
            detailOriginText.text = creature.origin;

        if (detailDescriptionText != null)
            detailDescriptionText.text = creature.fullDescription;

        if (detailMythologyText != null)
            detailMythologyText.text = creature.mythology;

        // Set 3D model if available
        if (modelViewer != null)
        {
            if (creature.model3D != null)
            {
                modelViewer.SetModel(creature.model3D);
                modelViewer.gameObject.SetActive(true);

                // Hide 2D image when showing 3D model
                if (detailImage != null)
                    detailImage.gameObject.SetActive(false);
            }
            else
            {
                modelViewer.ClearModel();
                modelViewer.gameObject.SetActive(false);

                // Show 2D image fallback
                if (detailImage != null)
                {
                    if (creature.fullImage != null)
                    {
                        detailImage.sprite = creature.fullImage;
                        detailImage.gameObject.SetActive(true);
                    }
                    else if (creature.icon != null)
                    {
                        detailImage.sprite = creature.icon;
                        detailImage.gameObject.SetActive(true);
                    }
                }
            }
        }
        else
        {
            // No model viewer, use 2D image
            if (detailImage != null && creature.fullImage != null)
            {
                detailImage.sprite = creature.fullImage;
                detailImage.gameObject.SetActive(true);
            }
            else if (detailImage != null && creature.icon != null)
            {
                detailImage.sprite = creature.icon;
                detailImage.gameObject.SetActive(true);
            }
        }
    }

    public void CloseDetailScreen()
    {
        if (modelViewer != null)
            modelViewer.ClearModel();

        if (detailScreen != null)
            detailScreen.SetActive(false);

        // Show bottom tab bar again
        if (_tabBar != null)
            _tabBar.gameObject.SetActive(true);
    }

    private void OnShowOnMapClicked()
    {
        if (_selectedCreature == null || markerDatabase == null) return;

        // Find the marker for this creature
        var marker = markerDatabase.GetMarkerForCreature(_selectedCreature);
        if (marker == null)
        {
            Debug.LogWarning($"No marker found for creature: {_selectedCreature.displayName}");
            return;
        }

        // Close popups
        ClosePopup();
        CloseDetailScreen();

        // Switch to map tab
        if (_tabBar != null)
        {
            _tabBar.SelectTab(BottomTabBar.Tab.Map);
        }

        // Disable follow mode so map stays on creature location
        var playerLocationManager = FindFirstObjectByType<PlayerLocationManager>();
        if (playerLocationManager != null)
        {
            playerLocationManager.DisableFollowMode();
        }

        // Center map on marker
        var markerManager = FindFirstObjectByType<MarkerManager>();
        if (markerManager != null)
        {
            markerManager.CenterOnMarker(marker);
        }

        Debug.Log($"Showing {_selectedCreature.displayName} on map at {marker.latitude}, {marker.longitude}");
    }

    private void OnCreatureDiscovered(string creatureId)
    {
        // Update the specific item
        foreach (var item in _items)
        {
            if (item?.CreatureData != null && item.CreatureData.creatureId == creatureId)
            {
                item.SetDiscovered(true);
                break;
            }
        }

        // Update progress
        var creatures = markerDatabase.GetUniqueCreatures();
        int discoveredCount = 0;
        foreach (var c in creatures)
        {
            if (DiscoverySaveSystem.Instance.IsDiscovered(c.creatureId))
                discoveredCount++;
        }
        UpdateProgress(discoveredCount, creatures.Count);
    }

    private Color GetRarityColor(CreatureRarity rarity)
    {
        return rarity switch
        {
            CreatureRarity.Common => new Color(0.6f, 0.6f, 0.6f),
            CreatureRarity.Uncommon => new Color(0.3f, 0.8f, 0.3f),
            CreatureRarity.Rare => new Color(0.3f, 0.5f, 1f),
            CreatureRarity.Legendary => new Color(1f, 0.7f, 0.2f),
            _ => Color.white
        };
    }

#if UNITY_EDITOR
    [ContextMenu("Debug Refresh List")]
    private void DebugRefreshList()
    {
        RefreshList();
    }

    [ContextMenu("Debug Check Setup")]
    private void DebugCheckSetup()
    {
        Debug.Log("=== Compendium Setup Check ===");
        Debug.Log($"MarkerDatabase: {(markerDatabase != null ? markerDatabase.name : "NOT ASSIGNED")}");
        Debug.Log($"ItemPrefab: {(itemPrefab != null ? itemPrefab.name : "NOT ASSIGNED")}");
        Debug.Log($"ItemsContainer: {(itemsContainer != null ? itemsContainer.name : "NOT ASSIGNED")}");
        Debug.Log($"DiscoverySaveSystem: {(DiscoverySaveSystem.Instance != null ? "Found" : "NOT FOUND")}");

        if (markerDatabase != null)
        {
            Debug.Log($"Markers in database: {markerDatabase.markers.Count}");
            var creatures = markerDatabase.GetUniqueCreatures();
            Debug.Log($"Unique creatures: {creatures.Count}");
        }
    }
#endif
}
