using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Helper to create bottom tab bar structure.
/// Attach to Canvas, run via context menu, then remove this component.
/// </summary>
public class BottomTabBarSetup : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float barHeight = 80f;
    [SerializeField] private float bottomSafeAreaPadding = 34f; // For home indicator
    [SerializeField] private float findButtonSize = 70f;
    [SerializeField] private float findButtonElevation = 15f;
    [SerializeField] private Color barColor = new Color(0.1f, 0.1f, 0.1f, 0.95f);
    [SerializeField] private Color buttonColor = new Color(0.2f, 0.6f, 1f);

    [ContextMenu("Create Tab Bar Structure")]
    public void CreateTabBarStructure()
    {
        // Create main container (background extends to screen edge)
        var tabBarGO = new GameObject("BottomTabBar");
        tabBarGO.transform.SetParent(transform, false);
        tabBarGO.layer = LayerMask.NameToLayer("UI");

        var tabBarRect = tabBarGO.AddComponent<RectTransform>();
        tabBarRect.anchorMin = new Vector2(0, 0);
        tabBarRect.anchorMax = new Vector2(1, 0);
        tabBarRect.pivot = new Vector2(0.5f, 0);
        tabBarRect.anchoredPosition = Vector2.zero;
        tabBarRect.sizeDelta = new Vector2(0, barHeight + bottomSafeAreaPadding);

        // Background
        var bgImage = tabBarGO.AddComponent<Image>();
        bgImage.color = barColor;

        // Add BottomTabBar component
        var tabBar = tabBarGO.AddComponent<BottomTabBar>();

        // Add BottomSafeArea component
        var safeAreaHandler = tabBarGO.AddComponent<BottomSafeAreaHandler>();

        // Content container (respects safe area)
        var contentGO = new GameObject("Content");
        contentGO.transform.SetParent(tabBarGO.transform, false);
        contentGO.layer = LayerMask.NameToLayer("UI");

        var contentRect = contentGO.AddComponent<RectTransform>();
        contentRect.anchorMin = Vector2.zero;
        contentRect.anchorMax = Vector2.one;
        contentRect.offsetMin = new Vector2(0, bottomSafeAreaPadding);
        contentRect.offsetMax = Vector2.zero;

        // Create horizontal layout on content
        var layout = contentGO.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.padding = new RectOffset(20, 20, 5, 10);
        layout.spacing = 10;

        // Create tabs inside content
        var mapTab = CreateTab(contentGO.transform, "MapTab", "Map", false);
        var findTab = CreateTab(contentGO.transform, "FindTab", "Find", true);
        var compendiumTab = CreateTab(contentGO.transform, "CompendiumTab", "Compendium", false);

        // Create placeholder screens
        var findScreenGO = CreateScreen("FindScreen", "Find");
        var compendiumScreenGO = CreateScreen("CompendiumScreen", "Compendium");

        // Find existing MapContainer
        var mapContainer = transform.Find("MapContainer");

        // Wire up references via reflection
#if UNITY_EDITOR
        var so = new UnityEditor.SerializedObject(tabBar);

        so.FindProperty("mapButton").objectReferenceValue = mapTab.GetComponent<Button>();
        so.FindProperty("findButton").objectReferenceValue = findTab.GetComponent<Button>();
        so.FindProperty("compendiumButton").objectReferenceValue = compendiumTab.GetComponent<Button>();

        so.FindProperty("mapIcon").objectReferenceValue = mapTab.transform.Find("Icon").GetComponent<Image>();
        so.FindProperty("findIcon").objectReferenceValue = findTab.transform.Find("Icon").GetComponent<Image>();
        so.FindProperty("compendiumIcon").objectReferenceValue = compendiumTab.transform.Find("Icon").GetComponent<Image>();

        // Wire up screens
        if (mapContainer != null)
            so.FindProperty("mapScreen").objectReferenceValue = mapContainer.gameObject;
        so.FindProperty("findScreen").objectReferenceValue = findScreenGO;
        so.FindProperty("compendiumScreen").objectReferenceValue = compendiumScreenGO;

        so.ApplyModifiedProperties();

        UnityEditor.EditorUtility.SetDirty(tabBar);
#endif

        Debug.Log("Bottom Tab Bar created with screens! Assign icons and save the scene.");
    }

    private GameObject CreateScreen(string name, string title)
    {
        var screenGO = new GameObject(name);
        screenGO.transform.SetParent(transform, false);
        screenGO.layer = LayerMask.NameToLayer("UI");

        var screenRect = screenGO.AddComponent<RectTransform>();
        screenRect.anchorMin = Vector2.zero;
        screenRect.anchorMax = Vector2.one;
        screenRect.offsetMin = new Vector2(0, barHeight + bottomSafeAreaPadding); // Above tab bar including safe area
        screenRect.offsetMax = Vector2.zero;

        // Dark background
        var bgImage = screenGO.AddComponent<Image>();
        bgImage.color = new Color(0.1f, 0.1f, 0.12f, 1f);

        // Safe area content wrapper (handles notch)
        var safeAreaGO = new GameObject("SafeAreaContent");
        safeAreaGO.transform.SetParent(screenGO.transform, false);
        safeAreaGO.layer = LayerMask.NameToLayer("UI");

        var safeAreaRect = safeAreaGO.AddComponent<RectTransform>();
        safeAreaRect.anchorMin = Vector2.zero;
        safeAreaRect.anchorMax = Vector2.one;
        safeAreaRect.offsetMin = Vector2.zero;
        safeAreaRect.offsetMax = Vector2.zero;

        // Add SafeArea component (top for notch, bottom already handled by screen offset)
        var safeArea = safeAreaGO.AddComponent<SafeArea>();
#if UNITY_EDITOR
        var safeAreaSO = new UnityEditor.SerializedObject(safeArea);
        safeAreaSO.FindProperty("applyTop").boolValue = true;
        safeAreaSO.FindProperty("applyBottom").boolValue = false;
        safeAreaSO.FindProperty("applyLeft").boolValue = true;
        safeAreaSO.FindProperty("applyRight").boolValue = true;
        safeAreaSO.ApplyModifiedProperties();
#endif

        // Title text (inside safe area)
        var titleGO = new GameObject("Title");
        titleGO.transform.SetParent(safeAreaGO.transform, false);
        titleGO.layer = LayerMask.NameToLayer("UI");

        var titleRect = titleGO.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0, -20);
        titleRect.sizeDelta = new Vector2(300, 50);

        var titleText = titleGO.AddComponent<TextMeshProUGUI>();
        titleText.text = title;
        titleText.fontSize = 32;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = Color.white;
        titleText.alignment = TextAlignmentOptions.Center;

        // Start hidden (Map is default)
        screenGO.SetActive(false);

        return screenGO;
    }

    private GameObject CreateTab(Transform parent, string name, string labelText, bool isCenterButton)
    {
        var tabGO = new GameObject(name);
        tabGO.transform.SetParent(parent, false);
        tabGO.layer = LayerMask.NameToLayer("UI");

        var tabRect = tabGO.AddComponent<RectTransform>();

        // Layout element for sizing
        var layoutElement = tabGO.AddComponent<LayoutElement>();
        layoutElement.flexibleWidth = 1;
        layoutElement.minHeight = barHeight - 15;

        // Vertical layout for icon + label
        var vertLayout = tabGO.AddComponent<VerticalLayoutGroup>();
        vertLayout.childAlignment = TextAnchor.MiddleCenter;
        vertLayout.childControlWidth = false;
        vertLayout.childControlHeight = false;
        vertLayout.childForceExpandWidth = false;
        vertLayout.childForceExpandHeight = false;
        vertLayout.spacing = 4;

        if (isCenterButton)
        {
            vertLayout.padding = new RectOffset(0, 0, 0, 10);
        }

        // Button component
        var button = tabGO.AddComponent<Button>();
        button.transition = Selectable.Transition.None;

        // Icon
        var iconGO = new GameObject("Icon");
        iconGO.transform.SetParent(tabGO.transform, false);
        iconGO.layer = LayerMask.NameToLayer("UI");

        var iconRect = iconGO.AddComponent<RectTransform>();
        float iconSize = isCenterButton ? findButtonSize : 28f;
        iconRect.sizeDelta = new Vector2(iconSize, iconSize);

        var iconImage = iconGO.AddComponent<Image>();
        iconImage.color = buttonColor;
        iconImage.preserveAspect = true;

        if (isCenterButton)
        {
            // Add circular background for center button
            var bgGO = new GameObject("Background");
            bgGO.transform.SetParent(iconGO.transform, false);
            bgGO.transform.SetAsFirstSibling();
            bgGO.layer = LayerMask.NameToLayer("UI");

            var bgRect = bgGO.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = new Vector2(20, 20);
            bgRect.anchoredPosition = Vector2.zero;

            var bgImg = bgGO.AddComponent<Image>();
            bgImg.color = buttonColor;
            // Will need circular sprite assigned

            // Make icon white on colored background
            iconImage.color = Color.white;
        }

        // Label
        var labelGO = new GameObject("Label");
        labelGO.transform.SetParent(tabGO.transform, false);
        labelGO.layer = LayerMask.NameToLayer("UI");

        var labelRect = labelGO.AddComponent<RectTransform>();
        labelRect.sizeDelta = new Vector2(100, 20);

        var label = labelGO.AddComponent<TextMeshProUGUI>();
        label.text = labelText;
        label.fontSize = isCenterButton ? 14 : 12;
        label.fontStyle = isCenterButton ? FontStyles.Bold : FontStyles.Normal;
        label.color = buttonColor;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = false;

        return tabGO;
    }
}
