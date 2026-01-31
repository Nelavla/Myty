using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Helper to create/update Detail Screen structure.
/// Attach to DetailScreen GameObject, run via context menu.
/// </summary>
public class DetailScreenSetup : MonoBehaviour
{
    [Header("Colors")]
    [SerializeField] private Color bgColor = new Color(0.1f, 0.1f, 0.12f);
    [SerializeField] private Color accentColor = new Color(0.2f, 0.6f, 1f);
    [SerializeField] private Color panelColor = new Color(0.15f, 0.15f, 0.18f);

    [Header("Model Viewer")]
    [SerializeField] private float modelViewerHeight = 250f;

    [ContextMenu("Create Detail Screen Structure")]
    public void CreateStructure()
    {
        // Clear existing children
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        // Setup root
        var rootRect = GetComponent<RectTransform>();
        if (rootRect == null)
            rootRect = gameObject.AddComponent<RectTransform>();

        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        // Background
        var bgImage = GetComponent<Image>();
        if (bgImage == null)
            bgImage = gameObject.AddComponent<Image>();
        bgImage.color = bgColor;

        // === SAFE AREA WRAPPER ===
        var safeWrapper = CreateChild("SafeAreaContent", transform);
        var safeWrapperRect = safeWrapper.GetComponent<RectTransform>();
        safeWrapperRect.anchorMin = Vector2.zero;
        safeWrapperRect.anchorMax = Vector2.one;
        safeWrapperRect.offsetMin = Vector2.zero;
        safeWrapperRect.offsetMax = Vector2.zero;

        var safeArea = safeWrapper.AddComponent<SafeArea>();
#if UNITY_EDITOR
        var safeAreaSO = new UnityEditor.SerializedObject(safeArea);
        safeAreaSO.FindProperty("applyTop").boolValue = true;
        safeAreaSO.FindProperty("applyBottom").boolValue = false;
        safeAreaSO.FindProperty("applyLeft").boolValue = true;
        safeAreaSO.FindProperty("applyRight").boolValue = true;
        safeAreaSO.ApplyModifiedProperties();
#endif

        // === HEADER (Fixed at top) ===
        var header = CreateChild("Header", safeWrapper.transform);
        var headerRect = header.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0, 1);
        headerRect.anchorMax = new Vector2(1, 1);
        headerRect.pivot = new Vector2(0.5f, 1);
        headerRect.anchoredPosition = Vector2.zero;
        headerRect.sizeDelta = new Vector2(0, 60);

        // Close button (top right)
        var closeBtn = CreateButton("CloseButton", header.transform, "✕", new Color(0.3f, 0.3f, 0.35f));
        var closeBtnRect = closeBtn.GetComponent<RectTransform>();
        closeBtnRect.anchorMin = new Vector2(1, 0.5f);
        closeBtnRect.anchorMax = new Vector2(1, 0.5f);
        closeBtnRect.pivot = new Vector2(1, 0.5f);
        closeBtnRect.anchoredPosition = new Vector2(-15, 0);
        closeBtnRect.sizeDelta = new Vector2(44, 44);

        // === SCROLL VIEW ===
        var scrollView = CreateChild("ScrollView", safeWrapper.transform);
        var scrollViewRect = scrollView.GetComponent<RectTransform>();
        scrollViewRect.anchorMin = Vector2.zero;
        scrollViewRect.anchorMax = Vector2.one;
        scrollViewRect.offsetMin = new Vector2(0, 70); // Space for bottom button
        scrollViewRect.offsetMax = new Vector2(0, -60); // Space for header

        var scrollRectComp = scrollView.AddComponent<ScrollRect>();
        scrollView.AddComponent<Image>().color = Color.clear;
        scrollView.AddComponent<Mask>().showMaskGraphic = false;

        // Viewport
        var viewport = CreateChild("Viewport", scrollView.transform);
        var viewportRect = viewport.GetComponent<RectTransform>();
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = Vector2.zero;
        viewportRect.offsetMax = Vector2.zero;
        viewport.AddComponent<Image>().color = Color.clear;
        viewport.AddComponent<Mask>().showMaskGraphic = false;

        // Content (scrollable)
        var content = CreateChild("Content", viewport.transform);
        var contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0, 1);
        contentRect.anchorMax = new Vector2(1, 1);
        contentRect.pivot = new Vector2(0.5f, 1);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = new Vector2(0, 0);

        var contentLayout = content.AddComponent<VerticalLayoutGroup>();
        contentLayout.childAlignment = TextAnchor.UpperCenter;
        contentLayout.childControlWidth = true;
        contentLayout.childControlHeight = false;
        contentLayout.childForceExpandWidth = true;
        contentLayout.childForceExpandHeight = false;
        contentLayout.spacing = 15;
        contentLayout.padding = new RectOffset(20, 20, 10, 20);

        var contentSizeFitter = content.AddComponent<ContentSizeFitter>();
        contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Setup ScrollRect
        scrollRectComp.content = contentRect;
        scrollRectComp.viewport = viewportRect;
        scrollRectComp.horizontal = false;
        scrollRectComp.vertical = true;
        scrollRectComp.movementType = ScrollRect.MovementType.Elastic;

        // === CONTENT ELEMENTS ===

        // Model Viewer Container
        var modelContainer = CreateChild("ModelViewerContainer", content.transform);
        var modelContainerRect = modelContainer.GetComponent<RectTransform>();
        modelContainerRect.sizeDelta = new Vector2(0, modelViewerHeight);
        var modelContainerLayout = modelContainer.AddComponent<LayoutElement>();
        modelContainerLayout.preferredHeight = modelViewerHeight;
        modelContainerLayout.flexibleWidth = 1;

        // RawImage for model display
        var modelDisplay = CreateChild("ModelDisplay", modelContainer.transform);
        var modelDisplayRect = modelDisplay.GetComponent<RectTransform>();
        modelDisplayRect.anchorMin = new Vector2(0.5f, 0.5f);
        modelDisplayRect.anchorMax = new Vector2(0.5f, 0.5f);
        modelDisplayRect.sizeDelta = new Vector2(modelViewerHeight, modelViewerHeight);

        var rawImage = modelDisplay.AddComponent<RawImage>();
        rawImage.color = Color.white;

        var modelViewer = modelDisplay.AddComponent<ModelViewer>();
#if UNITY_EDITOR
        var modelViewerSO = new UnityEditor.SerializedObject(modelViewer);
        modelViewerSO.FindProperty("displayImage").objectReferenceValue = rawImage;
        modelViewerSO.ApplyModifiedProperties();
#endif

        // Fallback Image (shown when no 3D model)
        var fallbackImage = CreateChild("Image", modelContainer.transform);
        var fallbackImageRect = fallbackImage.GetComponent<RectTransform>();
        fallbackImageRect.anchorMin = new Vector2(0.5f, 0.5f);
        fallbackImageRect.anchorMax = new Vector2(0.5f, 0.5f);
        fallbackImageRect.sizeDelta = new Vector2(180, 180);

        var fallbackImg = fallbackImage.AddComponent<Image>();
        fallbackImg.color = new Color(0.2f, 0.2f, 0.25f);
        fallbackImg.preserveAspect = true;

        // Name
        var nameGO = CreateChild("NameText", content.transform);
        var nameLayout = nameGO.AddComponent<LayoutElement>();
        nameLayout.preferredHeight = 40;

        var nameText = nameGO.AddComponent<TextMeshProUGUI>();
        nameText.text = "Creature Name";
        nameText.fontSize = 28;
        nameText.fontStyle = FontStyles.Bold;
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.Center;

        // Rarity
        var rarityGO = CreateChild("RarityText", content.transform);
        var rarityLayout = rarityGO.AddComponent<LayoutElement>();
        rarityLayout.preferredHeight = 25;

        var rarityText = rarityGO.AddComponent<TextMeshProUGUI>();
        rarityText.text = "Legendary";
        rarityText.fontSize = 16;
        rarityText.color = accentColor;
        rarityText.alignment = TextAlignmentOptions.Center;

        // Origin
        var originGO = CreateChild("OriginText", content.transform);
        var originLayout = originGO.AddComponent<LayoutElement>();
        originLayout.preferredHeight = 22;

        var originText = originGO.AddComponent<TextMeshProUGUI>();
        originText.text = "Czech Folklore";
        originText.fontSize = 14;
        originText.fontStyle = FontStyles.Italic;
        originText.color = new Color(0.6f, 0.6f, 0.6f);
        originText.alignment = TextAlignmentOptions.Center;

        // Divider
        var divider1 = CreateDivider("Divider1", content.transform);

        // Description Header
        var descHeader = CreateSectionHeader("DescriptionHeader", content.transform, "Description");

        // Description
        var descGO = CreateChild("DescriptionText", content.transform);
        var descLayout = descGO.AddComponent<LayoutElement>();
        descLayout.flexibleWidth = 1;

        var descText = descGO.AddComponent<TextMeshProUGUI>();
        descText.text = "Description goes here...";
        descText.fontSize = 16;
        descText.color = new Color(0.85f, 0.85f, 0.85f);
        descText.alignment = TextAlignmentOptions.Left;
        descText.enableWordWrapping = true;

        // Add ContentSizeFitter to description for auto-height
        var descSizeFitter = descGO.AddComponent<ContentSizeFitter>();
        descSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Divider
        var divider2 = CreateDivider("Divider2", content.transform);

        // Mythology Header
        var mythHeader = CreateSectionHeader("MythologyHeader", content.transform, "Mythology & Lore");

        // Mythology
        var mythGO = CreateChild("MythologyText", content.transform);
        var mythLayout = mythGO.AddComponent<LayoutElement>();
        mythLayout.flexibleWidth = 1;

        var mythText = mythGO.AddComponent<TextMeshProUGUI>();
        mythText.text = "Mythology and lore...";
        mythText.fontSize = 15;
        mythText.color = new Color(0.75f, 0.75f, 0.75f);
        mythText.alignment = TextAlignmentOptions.Left;
        mythText.enableWordWrapping = true;

        var mythSizeFitter = mythGO.AddComponent<ContentSizeFitter>();
        mythSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // === BOTTOM BUTTON (Fixed) ===
        var bottomBar = CreateChild("BottomBar", safeWrapper.transform);
        var bottomBarRect = bottomBar.GetComponent<RectTransform>();
        bottomBarRect.anchorMin = new Vector2(0, 0);
        bottomBarRect.anchorMax = new Vector2(1, 0);
        bottomBarRect.pivot = new Vector2(0.5f, 0);
        bottomBarRect.anchoredPosition = Vector2.zero;
        bottomBarRect.sizeDelta = new Vector2(0, 70);

        var showBtn = CreateButton("ShowOnMapButton", bottomBar.transform, "Show on Map", accentColor);
        var showBtnRect = showBtn.GetComponent<RectTransform>();
        showBtnRect.anchorMin = new Vector2(0.5f, 0.5f);
        showBtnRect.anchorMax = new Vector2(0.5f, 0.5f);
        showBtnRect.sizeDelta = new Vector2(200, 48);

        // Start hidden
        gameObject.SetActive(false);

        Debug.Log("Detail Screen structure created! Wire up references in CompendiumScreen.");

#if UNITY_EDITOR
        // Log the paths for reference wiring
        Debug.Log("Reference paths:");
        Debug.Log("  detailScreen: this GameObject");
        Debug.Log("  detailImage: SafeAreaContent/ScrollView/Viewport/Content/ModelViewerContainer/Image");
        Debug.Log("  detailNameText: SafeAreaContent/ScrollView/Viewport/Content/NameText");
        Debug.Log("  detailRarityText: SafeAreaContent/ScrollView/Viewport/Content/RarityText");
        Debug.Log("  detailOriginText: SafeAreaContent/ScrollView/Viewport/Content/OriginText");
        Debug.Log("  detailDescriptionText: SafeAreaContent/ScrollView/Viewport/Content/DescriptionText");
        Debug.Log("  detailMythologyText: SafeAreaContent/ScrollView/Viewport/Content/MythologyText");
        Debug.Log("  detailCloseButton: SafeAreaContent/Header/CloseButton");
        Debug.Log("  detailShowOnMapButton: SafeAreaContent/BottomBar/ShowOnMapButton");
        Debug.Log("  modelViewer: SafeAreaContent/ScrollView/Viewport/Content/ModelViewerContainer/ModelDisplay");
#endif
    }

    private GameObject CreateSectionHeader(string name, Transform parent, string text)
    {
        var headerGO = CreateChild(name, parent);
        var headerLayout = headerGO.AddComponent<LayoutElement>();
        headerLayout.preferredHeight = 30;

        var headerText = headerGO.AddComponent<TextMeshProUGUI>();
        headerText.text = text;
        headerText.fontSize = 18;
        headerText.fontStyle = FontStyles.Bold;
        headerText.color = Color.white;
        headerText.alignment = TextAlignmentOptions.Left;

        return headerGO;
    }

    private GameObject CreateDivider(string name, Transform parent)
    {
        var divider = CreateChild(name, parent);
        var dividerLayout = divider.AddComponent<LayoutElement>();
        dividerLayout.preferredHeight = 1;
        dividerLayout.flexibleWidth = 1;

        var dividerImage = divider.AddComponent<Image>();
        dividerImage.color = new Color(0.3f, 0.3f, 0.35f);

        return divider;
    }

    private GameObject CreateButton(string name, Transform parent, string text, Color color)
    {
        var btnGO = CreateChild(name, parent);
        var btnImage = btnGO.AddComponent<Image>();
        btnImage.color = color;

        var button = btnGO.AddComponent<Button>();
        button.targetGraphic = btnImage;

        var textGO = CreateChild("Text", btnGO.transform);
        var textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        var btnText = textGO.AddComponent<TextMeshProUGUI>();
        btnText.text = text;
        btnText.fontSize = 16;
        btnText.fontStyle = FontStyles.Bold;
        btnText.color = Color.white;
        btnText.alignment = TextAlignmentOptions.Center;

        return btnGO;
    }

    private GameObject CreateChild(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.layer = LayerMask.NameToLayer("UI");
        go.AddComponent<RectTransform>();
        return go;
    }
}
