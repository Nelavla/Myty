using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Helper to create CompendiumScreen UI structure.
/// Attach to CompendiumScreen GameObject, run via context menu.
/// </summary>
public class CompendiumScreenSetup : MonoBehaviour
{
    [Header("Colors")]
    [SerializeField] private Color bgColor = new Color(0.1f, 0.1f, 0.12f);
    [SerializeField] private Color headerColor = new Color(0.15f, 0.15f, 0.18f);
    [SerializeField] private Color accentColor = new Color(0.2f, 0.6f, 1f);
    [SerializeField] private Color popupBgColor = new Color(0, 0, 0, 0.8f);
    [SerializeField] private Color panelColor = new Color(0.18f, 0.18f, 0.22f);

    [ContextMenu("Create Compendium Screen Structure")]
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

        // Background (full screen)
        var bgImage = GetComponent<Image>();
        if (bgImage == null)
            bgImage = gameObject.AddComponent<Image>();
        bgImage.color = bgColor;

        // === SAFE AREA CONTENT ===
        var safeAreaContent = CreateChild("SafeAreaContent", transform);
        var safeAreaRect = safeAreaContent.GetComponent<RectTransform>();
        safeAreaRect.anchorMin = Vector2.zero;
        safeAreaRect.anchorMax = Vector2.one;
        safeAreaRect.offsetMin = Vector2.zero;
        safeAreaRect.offsetMax = Vector2.zero;

        // Add SafeArea component (respects top for notch, bottom handled by tab bar)
        var safeArea = safeAreaContent.AddComponent<SafeArea>();
#if UNITY_EDITOR
        var safeAreaSO = new UnityEditor.SerializedObject(safeArea);
        safeAreaSO.FindProperty("applyTop").boolValue = true;
        safeAreaSO.FindProperty("applyBottom").boolValue = false; // Tab bar handles bottom
        safeAreaSO.FindProperty("applyLeft").boolValue = true;
        safeAreaSO.FindProperty("applyRight").boolValue = true;
        safeAreaSO.ApplyModifiedProperties();
#endif

        // === HEADER ===
        var header = CreatePanel("Header", safeAreaContent.transform);
        var headerRect = header.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0, 1);
        headerRect.anchorMax = new Vector2(1, 1);
        headerRect.pivot = new Vector2(0.5f, 1);
        headerRect.anchoredPosition = Vector2.zero;
        headerRect.sizeDelta = new Vector2(0, 120);
        header.GetComponent<Image>().color = headerColor;

        // Title
        var titleGO = CreateChild("Title", header.transform);
        var titleRect = titleGO.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 0.5f);
        titleRect.anchorMax = new Vector2(1, 1);
        titleRect.offsetMin = new Vector2(20, 0);
        titleRect.offsetMax = new Vector2(-20, -15);

        var titleText = titleGO.AddComponent<TextMeshProUGUI>();
        titleText.text = "Compendium";
        titleText.fontSize = 28;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = Color.white;
        titleText.alignment = TextAlignmentOptions.Left;

        // Progress container
        var progressContainer = CreateChild("ProgressContainer", header.transform);
        var progressContainerRect = progressContainer.GetComponent<RectTransform>();
        progressContainerRect.anchorMin = new Vector2(0, 0);
        progressContainerRect.anchorMax = new Vector2(1, 0.5f);
        progressContainerRect.offsetMin = new Vector2(20, 10);
        progressContainerRect.offsetMax = new Vector2(-20, 0);

        // Progress text
        var progressTextGO = CreateChild("ProgressText", progressContainer.transform);
        var progressTextRect = progressTextGO.GetComponent<RectTransform>();
        progressTextRect.anchorMin = new Vector2(0, 0.5f);
        progressTextRect.anchorMax = new Vector2(0, 0.5f);
        progressTextRect.pivot = new Vector2(0, 0.5f);
        progressTextRect.anchoredPosition = Vector2.zero;
        progressTextRect.sizeDelta = new Vector2(100, 30);

        var progressText = progressTextGO.AddComponent<TextMeshProUGUI>();
        progressText.text = "0 / 0";
        progressText.fontSize = 18;
        progressText.color = Color.white;
        progressText.alignment = TextAlignmentOptions.Left;

        // Progress bar background
        var progressBarBG = CreatePanel("ProgressBar", progressContainer.transform);
        var progressBarBGRect = progressBarBG.GetComponent<RectTransform>();
        progressBarBGRect.anchorMin = new Vector2(0, 0.5f);
        progressBarBGRect.anchorMax = new Vector2(1, 0.5f);
        progressBarBGRect.pivot = new Vector2(0.5f, 0.5f);
        progressBarBGRect.anchoredPosition = new Vector2(60, 0);
        progressBarBGRect.sizeDelta = new Vector2(-120, 12);
        progressBarBG.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.25f);

        // Progress bar fill
        var progressFill = CreatePanel("Fill", progressBarBG.transform);
        var progressFillRect = progressFill.GetComponent<RectTransform>();
        progressFillRect.anchorMin = Vector2.zero;
        progressFillRect.anchorMax = new Vector2(0.5f, 1);
        progressFillRect.offsetMin = Vector2.zero;
        progressFillRect.offsetMax = Vector2.zero;
        progressFill.GetComponent<Image>().color = accentColor;

        // Add Slider component
        var slider = progressBarBG.AddComponent<Slider>();
        slider.fillRect = progressFillRect;
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;

        // === SCROLL VIEW ===
        var scrollView = CreateChild("ScrollView", safeAreaContent.transform);
        var scrollViewRect = scrollView.GetComponent<RectTransform>();
        scrollViewRect.anchorMin = Vector2.zero;
        scrollViewRect.anchorMax = Vector2.one;
        scrollViewRect.offsetMin = new Vector2(0, 0);
        scrollViewRect.offsetMax = new Vector2(0, -120);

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

        // Content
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
        contentLayout.spacing = 10;
        contentLayout.padding = new RectOffset(15, 15, 15, 15);

        var contentSizeFitter = content.AddComponent<ContentSizeFitter>();
        contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Setup ScrollRect
        scrollRectComp.content = contentRect;
        scrollRectComp.viewport = viewportRect;
        scrollRectComp.horizontal = false;
        scrollRectComp.vertical = true;
        scrollRectComp.movementType = ScrollRect.MovementType.Elastic;

        // === UNDISCOVERED POPUP ===
        var popup = CreatePopup("UndiscoveredPopup", transform);

        // === DETAIL SCREEN ===
        var detailScreen = CreateDetailScreen("DetailScreen", transform);

        // === WIRE UP COMPENDIUM SCREEN ===
        var compScreen = GetComponent<CompendiumScreen>();
        if (compScreen == null)
            compScreen = gameObject.AddComponent<CompendiumScreen>();

#if UNITY_EDITOR
        var so = new UnityEditor.SerializedObject(compScreen);

        so.FindProperty("titleText").objectReferenceValue = titleText;
        so.FindProperty("progressText").objectReferenceValue = progressText;
        so.FindProperty("progressBar").objectReferenceValue = slider;
        so.FindProperty("itemsContainer").objectReferenceValue = content.transform;

        // Popup
        so.FindProperty("undiscoveredPopup").objectReferenceValue = popup;
        so.FindProperty("popupTitleText").objectReferenceValue = popup.transform.Find("Panel/Title").GetComponent<TMP_Text>();
        so.FindProperty("popupMessageText").objectReferenceValue = popup.transform.Find("Panel/Message").GetComponent<TMP_Text>();
        so.FindProperty("popupShowOnMapButton").objectReferenceValue = popup.transform.Find("Panel/ShowOnMapButton").GetComponent<Button>();
        so.FindProperty("popupCloseButton").objectReferenceValue = popup.transform.Find("Panel/CloseButton").GetComponent<Button>();

        // Detail screen
        so.FindProperty("detailScreen").objectReferenceValue = detailScreen;
        so.FindProperty("detailImage").objectReferenceValue = detailScreen.transform.Find("SafeAreaContent/Panel/Image").GetComponent<Image>();
        so.FindProperty("detailNameText").objectReferenceValue = detailScreen.transform.Find("SafeAreaContent/Panel/NameText").GetComponent<TMP_Text>();
        so.FindProperty("detailDescriptionText").objectReferenceValue = detailScreen.transform.Find("SafeAreaContent/Panel/DescriptionText").GetComponent<TMP_Text>();
        so.FindProperty("detailMythologyText").objectReferenceValue = detailScreen.transform.Find("SafeAreaContent/Panel/MythologyText").GetComponent<TMP_Text>();
        so.FindProperty("detailRarityText").objectReferenceValue = detailScreen.transform.Find("SafeAreaContent/Panel/RarityText").GetComponent<TMP_Text>();
        so.FindProperty("detailCloseButton").objectReferenceValue = detailScreen.transform.Find("SafeAreaContent/Panel/CloseButton").GetComponent<Button>();
        so.FindProperty("detailShowOnMapButton").objectReferenceValue = detailScreen.transform.Find("SafeAreaContent/Panel/ShowOnMapButton").GetComponent<Button>();

        so.ApplyModifiedProperties();
        UnityEditor.EditorUtility.SetDirty(compScreen);
#endif

        Debug.Log("CompendiumScreen structure created! Assign MarkerDatabase and ItemPrefab, then save.");
    }

    private GameObject CreatePopup(string name, Transform parent)
    {
        var popup = CreateChild(name, parent);
        var popupRect = popup.GetComponent<RectTransform>();
        popupRect.anchorMin = Vector2.zero;
        popupRect.anchorMax = Vector2.one;
        popupRect.offsetMin = Vector2.zero;
        popupRect.offsetMax = Vector2.zero;

        var popupBg = popup.AddComponent<Image>();
        popupBg.color = popupBgColor;

        // Panel
        var panel = CreatePanel("Panel", popup.transform);
        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(320, 250);
        panel.GetComponent<Image>().color = panelColor;

        // Title
        var titleGO = CreateChild("Title", panel.transform);
        var titleRect = titleGO.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 1);
        titleRect.anchorMax = new Vector2(1, 1);
        titleRect.pivot = new Vector2(0.5f, 1);
        titleRect.anchoredPosition = new Vector2(0, -20);
        titleRect.sizeDelta = new Vector2(-40, 35);

        var titleText = titleGO.AddComponent<TextMeshProUGUI>();
        titleText.text = "Creature Not Found";
        titleText.fontSize = 22;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = Color.white;
        titleText.alignment = TextAlignmentOptions.Center;

        // Message
        var messageGO = CreateChild("Message", panel.transform);
        var messageRect = messageGO.GetComponent<RectTransform>();
        messageRect.anchorMin = new Vector2(0, 0.4f);
        messageRect.anchorMax = new Vector2(1, 0.85f);
        messageRect.offsetMin = new Vector2(20, 0);
        messageRect.offsetMax = new Vector2(-20, 0);

        var messageText = messageGO.AddComponent<TextMeshProUGUI>();
        messageText.text = "You haven't discovered this creature yet. Visit its location on the map to find it!";
        messageText.fontSize = 16;
        messageText.color = new Color(0.8f, 0.8f, 0.8f);
        messageText.alignment = TextAlignmentOptions.Center;

        // Show on Map button
        var showBtn = CreateButton("ShowOnMapButton", panel.transform, "Show on Map", accentColor);
        var showBtnRect = showBtn.GetComponent<RectTransform>();
        showBtnRect.anchorMin = new Vector2(0.5f, 0);
        showBtnRect.anchorMax = new Vector2(0.5f, 0);
        showBtnRect.pivot = new Vector2(0.5f, 0);
        showBtnRect.anchoredPosition = new Vector2(0, 60);
        showBtnRect.sizeDelta = new Vector2(200, 45);

        // Close button
        var closeBtn = CreateButton("CloseButton", panel.transform, "Close", new Color(0.3f, 0.3f, 0.35f));
        var closeBtnRect = closeBtn.GetComponent<RectTransform>();
        closeBtnRect.anchorMin = new Vector2(0.5f, 0);
        closeBtnRect.anchorMax = new Vector2(0.5f, 0);
        closeBtnRect.pivot = new Vector2(0.5f, 0);
        closeBtnRect.anchoredPosition = new Vector2(0, 15);
        closeBtnRect.sizeDelta = new Vector2(200, 40);

        popup.SetActive(false);
        return popup;
    }

    private GameObject CreateDetailScreen(string name, Transform parent)
    {
        var screen = CreateChild(name, parent);
        var screenRect = screen.GetComponent<RectTransform>();
        screenRect.anchorMin = Vector2.zero;
        screenRect.anchorMax = Vector2.one;
        screenRect.offsetMin = Vector2.zero;
        screenRect.offsetMax = Vector2.zero;

        var screenBg = screen.AddComponent<Image>();
        screenBg.color = bgColor;

        // Safe area wrapper for detail content
        var safeWrapper = CreateChild("SafeAreaContent", screen.transform);
        var safeWrapperRect = safeWrapper.GetComponent<RectTransform>();
        safeWrapperRect.anchorMin = Vector2.zero;
        safeWrapperRect.anchorMax = Vector2.one;
        safeWrapperRect.offsetMin = Vector2.zero;
        safeWrapperRect.offsetMax = Vector2.zero;

        // Add SafeArea component (respects top for notch, bottom not needed as screen is above tab bar)
        var detailSafeArea = safeWrapper.AddComponent<SafeArea>();
#if UNITY_EDITOR
        var detailSafeAreaSO = new UnityEditor.SerializedObject(detailSafeArea);
        detailSafeAreaSO.FindProperty("applyTop").boolValue = true;
        detailSafeAreaSO.FindProperty("applyBottom").boolValue = false;
        detailSafeAreaSO.FindProperty("applyLeft").boolValue = true;
        detailSafeAreaSO.FindProperty("applyRight").boolValue = true;
        detailSafeAreaSO.ApplyModifiedProperties();
#endif

        // Panel (scrollable content area)
        var panel = CreateChild("Panel", safeWrapper.transform);
        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = new Vector2(20, 80);
        panelRect.offsetMax = new Vector2(-20, -20);

        // Image
        var imageGO = CreateChild("Image", panel.transform);
        var imageRect = imageGO.GetComponent<RectTransform>();
        imageRect.anchorMin = new Vector2(0.5f, 1);
        imageRect.anchorMax = new Vector2(0.5f, 1);
        imageRect.pivot = new Vector2(0.5f, 1);
        imageRect.anchoredPosition = Vector2.zero;
        imageRect.sizeDelta = new Vector2(200, 200);

        var image = imageGO.AddComponent<Image>();
        image.color = new Color(0.2f, 0.2f, 0.25f);
        image.preserveAspect = true;

        // Name
        var nameGO = CreateChild("NameText", panel.transform);
        var nameRect = nameGO.GetComponent<RectTransform>();
        nameRect.anchorMin = new Vector2(0, 1);
        nameRect.anchorMax = new Vector2(1, 1);
        nameRect.pivot = new Vector2(0.5f, 1);
        nameRect.anchoredPosition = new Vector2(0, -210);
        nameRect.sizeDelta = new Vector2(0, 40);

        var nameText = nameGO.AddComponent<TextMeshProUGUI>();
        nameText.text = "Creature Name";
        nameText.fontSize = 28;
        nameText.fontStyle = FontStyles.Bold;
        nameText.color = Color.white;
        nameText.alignment = TextAlignmentOptions.Center;

        // Rarity
        var rarityGO = CreateChild("RarityText", panel.transform);
        var rarityRect = rarityGO.GetComponent<RectTransform>();
        rarityRect.anchorMin = new Vector2(0, 1);
        rarityRect.anchorMax = new Vector2(1, 1);
        rarityRect.pivot = new Vector2(0.5f, 1);
        rarityRect.anchoredPosition = new Vector2(0, -250);
        rarityRect.sizeDelta = new Vector2(0, 25);

        var rarityText = rarityGO.AddComponent<TextMeshProUGUI>();
        rarityText.text = "Legendary";
        rarityText.fontSize = 16;
        rarityText.color = accentColor;
        rarityText.alignment = TextAlignmentOptions.Center;

        // Description
        var descGO = CreateChild("DescriptionText", panel.transform);
        var descRect = descGO.GetComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0, 1);
        descRect.anchorMax = new Vector2(1, 1);
        descRect.pivot = new Vector2(0.5f, 1);
        descRect.anchoredPosition = new Vector2(0, -290);
        descRect.sizeDelta = new Vector2(0, 100);

        var descText = descGO.AddComponent<TextMeshProUGUI>();
        descText.text = "Description goes here...";
        descText.fontSize = 16;
        descText.color = new Color(0.85f, 0.85f, 0.85f);
        descText.alignment = TextAlignmentOptions.Left;

        // Mythology
        var mythGO = CreateChild("MythologyText", panel.transform);
        var mythRect = mythGO.GetComponent<RectTransform>();
        mythRect.anchorMin = new Vector2(0, 1);
        mythRect.anchorMax = new Vector2(1, 1);
        mythRect.pivot = new Vector2(0.5f, 1);
        mythRect.anchoredPosition = new Vector2(0, -400);
        mythRect.sizeDelta = new Vector2(0, 100);

        var mythText = mythGO.AddComponent<TextMeshProUGUI>();
        mythText.text = "Mythology and lore...";
        mythText.fontSize = 14;
        mythText.fontStyle = FontStyles.Italic;
        mythText.color = new Color(0.7f, 0.7f, 0.7f);
        mythText.alignment = TextAlignmentOptions.Left;

        // Show on Map button
        var showBtn = CreateButton("ShowOnMapButton", panel.transform, "Show on Map", accentColor);
        var showBtnRect = showBtn.GetComponent<RectTransform>();
        showBtnRect.anchorMin = new Vector2(0.5f, 0);
        showBtnRect.anchorMax = new Vector2(0.5f, 0);
        showBtnRect.pivot = new Vector2(0.5f, 0);
        showBtnRect.anchoredPosition = new Vector2(0, 10);
        showBtnRect.sizeDelta = new Vector2(200, 45);

        // Close button (top right)
        var closeBtn = CreateButton("CloseButton", panel.transform, "✕", new Color(0.3f, 0.3f, 0.35f));
        var closeBtnRect = closeBtn.GetComponent<RectTransform>();
        closeBtnRect.anchorMin = new Vector2(1, 1);
        closeBtnRect.anchorMax = new Vector2(1, 1);
        closeBtnRect.pivot = new Vector2(1, 1);
        closeBtnRect.anchoredPosition = new Vector2(10, 10);
        closeBtnRect.sizeDelta = new Vector2(40, 40);

        screen.SetActive(false);
        return screen;
    }

    private GameObject CreateButton(string name, Transform parent, string text, Color color)
    {
        var btnGO = CreatePanel(name, parent);
        var btnImage = btnGO.GetComponent<Image>();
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

    private GameObject CreatePanel(string name, Transform parent)
    {
        var go = CreateChild(name, parent);
        go.AddComponent<Image>();
        return go;
    }
}
