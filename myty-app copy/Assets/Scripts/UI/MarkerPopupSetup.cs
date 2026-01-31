using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Helper to create MarkerPopup UI structure.
/// Attach to a Canvas, run via context menu, then remove this component.
/// </summary>
public class MarkerPopupSetup : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float popupWidth = 340f;
    [SerializeField] private float popupMaxHeight = 500f;
    [SerializeField] private Color bgColor = new Color(0.12f, 0.12f, 0.15f, 0.98f);
    [SerializeField] private Color accentColor = new Color(0.2f, 0.6f, 1f);

    [ContextMenu("Create Marker Popup Structure")]
    public void CreatePopupStructure()
    {
        // === DIMMED BACKGROUND (click to close) ===
        var popupRoot = new GameObject("MarkerPopup");
        popupRoot.transform.SetParent(transform, false);
        popupRoot.layer = LayerMask.NameToLayer("UI");

        var rootRect = popupRoot.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        // Dim background
        var dimImage = popupRoot.AddComponent<Image>();
        dimImage.color = new Color(0, 0, 0, 0.6f);

        // Button on background to close
        var bgButton = popupRoot.AddComponent<Button>();
        bgButton.transition = Selectable.Transition.None;

        // Add MarkerPopup component
        var markerPopup = popupRoot.AddComponent<MarkerPopup>();

        // === POPUP PANEL (centered) ===
        var panel = CreateChild("Panel", popupRoot.transform);
        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(popupWidth, popupMaxHeight);

        var panelImage = panel.AddComponent<Image>();
        panelImage.color = bgColor;

        // Round corners would need a custom sprite - using solid for now

        // Vertical layout for panel content
        var panelLayout = panel.AddComponent<VerticalLayoutGroup>();
        panelLayout.childAlignment = TextAnchor.UpperCenter;
        panelLayout.childControlWidth = true;
        panelLayout.childControlHeight = false;
        panelLayout.childForceExpandWidth = true;
        panelLayout.childForceExpandHeight = false;
        panelLayout.spacing = 0;
        panelLayout.padding = new RectOffset(0, 0, 0, 0);

        var panelSizeFitter = panel.AddComponent<ContentSizeFitter>();
        panelSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // === HEADER ===
        var header = CreateChild("Header", panel.transform);
        var headerLayout = header.AddComponent<LayoutElement>();
        headerLayout.preferredHeight = 50;

        var headerImage = header.AddComponent<Image>();
        headerImage.color = new Color(0.15f, 0.15f, 0.18f);

        // Close button (top right of header)
        var closeBtn = CreateChild("CloseButton", header.transform);
        var closeBtnRect = closeBtn.GetComponent<RectTransform>();
        closeBtnRect.anchorMin = new Vector2(1, 0.5f);
        closeBtnRect.anchorMax = new Vector2(1, 0.5f);
        closeBtnRect.pivot = new Vector2(1, 0.5f);
        closeBtnRect.anchoredPosition = new Vector2(-10, 0);
        closeBtnRect.sizeDelta = new Vector2(40, 40);

        var closeBtnImage = closeBtn.AddComponent<Image>();
        closeBtnImage.color = new Color(0.3f, 0.3f, 0.35f);

        var closeBtnButton = closeBtn.AddComponent<Button>();
        closeBtnButton.targetGraphic = closeBtnImage;

        var closeBtnText = CreateChild("Text", closeBtn.transform);
        var closeBtnTextRect = closeBtnText.GetComponent<RectTransform>();
        closeBtnTextRect.anchorMin = Vector2.zero;
        closeBtnTextRect.anchorMax = Vector2.one;
        closeBtnTextRect.offsetMin = Vector2.zero;
        closeBtnTextRect.offsetMax = Vector2.zero;

        var closeTextTMP = closeBtnText.AddComponent<TextMeshProUGUI>();
        closeTextTMP.text = "X";
        closeTextTMP.fontSize = 20;
        closeTextTMP.fontStyle = FontStyles.Bold;
        closeTextTMP.color = Color.white;
        closeTextTMP.alignment = TextAlignmentOptions.Center;

        // Title in header
        var titleGO = CreateChild("Title", header.transform);
        var titleRect = titleGO.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 0);
        titleRect.anchorMax = new Vector2(1, 1);
        titleRect.offsetMin = new Vector2(15, 0);
        titleRect.offsetMax = new Vector2(-55, 0);

        var titleText = titleGO.AddComponent<TextMeshProUGUI>();
        titleText.text = "Marker Name";
        titleText.fontSize = 22;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = Color.white;
        titleText.alignment = TextAlignmentOptions.Left;
        titleText.verticalAlignment = VerticalAlignmentOptions.Middle;

        // === SCROLL VIEW ===
        var scrollView = CreateChild("ScrollView", panel.transform);
        var scrollViewLayout = scrollView.AddComponent<LayoutElement>();
        scrollViewLayout.flexibleHeight = 1;
        scrollViewLayout.preferredHeight = 300;
        scrollViewLayout.minHeight = 100;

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
        contentLayout.spacing = 15;
        contentLayout.padding = new RectOffset(20, 20, 15, 20);

        var contentSizeFitter = content.AddComponent<ContentSizeFitter>();
        contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Setup ScrollRect
        scrollRectComp.content = contentRect;
        scrollRectComp.viewport = viewportRect;
        scrollRectComp.horizontal = false;
        scrollRectComp.vertical = true;
        scrollRectComp.movementType = ScrollRect.MovementType.Elastic;

        // === CONTENT ELEMENTS ===

        // Type/Rarity label
        var typeGO = CreateChild("TypeText", content.transform);
        var typeLayout = typeGO.AddComponent<LayoutElement>();
        typeLayout.preferredHeight = 22;

        var typeText = typeGO.AddComponent<TextMeshProUGUI>();
        typeText.text = "Legendary";
        typeText.fontSize = 14;
        typeText.fontStyle = FontStyles.Bold;
        typeText.color = accentColor;
        typeText.alignment = TextAlignmentOptions.Center;

        // Icon
        var iconContainer = CreateChild("IconContainer", content.transform);
        var iconContainerLayout = iconContainer.AddComponent<LayoutElement>();
        iconContainerLayout.preferredHeight = 100;

        var iconGO = CreateChild("Icon", iconContainer.transform);
        var iconRect = iconGO.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.sizeDelta = new Vector2(80, 80);

        var iconImage = iconGO.AddComponent<Image>();
        iconImage.color = Color.white;
        iconImage.preserveAspect = true;

        // Short description
        var shortDescGO = CreateChild("ShortDescription", content.transform);
        var shortDescLayout = shortDescGO.AddComponent<LayoutElement>();
        shortDescLayout.flexibleWidth = 1;

        var shortDescText = shortDescGO.AddComponent<TextMeshProUGUI>();
        shortDescText.text = "Short description here...";
        shortDescText.fontSize = 16;
        shortDescText.fontStyle = FontStyles.Italic;
        shortDescText.color = new Color(0.9f, 0.9f, 0.9f);
        shortDescText.alignment = TextAlignmentOptions.Center;
        shortDescText.enableWordWrapping = true;

        var shortDescSizeFitter = shortDescGO.AddComponent<ContentSizeFitter>();
        shortDescSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Divider
        var divider = CreateChild("Divider", content.transform);
        var dividerLayout = divider.AddComponent<LayoutElement>();
        dividerLayout.preferredHeight = 1;
        dividerLayout.flexibleWidth = 1;
        divider.AddComponent<Image>().color = new Color(0.3f, 0.3f, 0.35f);

        // Full description
        var fullDescGO = CreateChild("FullDescription", content.transform);
        var fullDescLayout = fullDescGO.AddComponent<LayoutElement>();
        fullDescLayout.flexibleWidth = 1;

        var fullDescText = fullDescGO.AddComponent<TextMeshProUGUI>();
        fullDescText.text = "Full description with finding instructions goes here. This can be quite long and will scroll if needed.";
        fullDescText.fontSize = 15;
        fullDescText.color = new Color(0.8f, 0.8f, 0.8f);
        fullDescText.alignment = TextAlignmentOptions.Left;
        fullDescText.enableWordWrapping = true;

        var fullDescSizeFitter = fullDescGO.AddComponent<ContentSizeFitter>();
        fullDescSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // === BOTTOM BUTTONS ===
        var bottomBar = CreateChild("BottomBar", panel.transform);
        var bottomBarLayout = bottomBar.AddComponent<LayoutElement>();
        bottomBarLayout.preferredHeight = 70;

        var bottomBarImage = bottomBar.AddComponent<Image>();
        bottomBarImage.color = new Color(0.15f, 0.15f, 0.18f);

        var bottomBarHLayout = bottomBar.AddComponent<HorizontalLayoutGroup>();
        bottomBarHLayout.childAlignment = TextAnchor.MiddleCenter;
        bottomBarHLayout.childControlWidth = false;
        bottomBarHLayout.childControlHeight = false;
        bottomBarHLayout.spacing = 15;
        bottomBarHLayout.padding = new RectOffset(20, 20, 10, 10);

        // Find button container (hidden for POI markers)
        var findBtnContainer = CreateChild("FindButtonContainer", bottomBar.transform);
        var findBtnContainerLayout = findBtnContainer.AddComponent<LayoutElement>();
        findBtnContainerLayout.preferredWidth = 200;
        findBtnContainerLayout.preferredHeight = 48;

        var findBtnContainerRect = findBtnContainer.GetComponent<RectTransform>();
        findBtnContainerRect.sizeDelta = new Vector2(200, 48);

        var findBtn = CreateChild("FindButton", findBtnContainer.transform);
        var findBtnRect = findBtn.GetComponent<RectTransform>();
        findBtnRect.anchorMin = Vector2.zero;
        findBtnRect.anchorMax = Vector2.one;
        findBtnRect.offsetMin = Vector2.zero;
        findBtnRect.offsetMax = Vector2.zero;

        var findBtnImage = findBtn.AddComponent<Image>();
        findBtnImage.color = accentColor;

        var findBtnButton = findBtn.AddComponent<Button>();
        findBtnButton.targetGraphic = findBtnImage;

        var findBtnTextGO = CreateChild("Text", findBtn.transform);
        var findBtnTextRect = findBtnTextGO.GetComponent<RectTransform>();
        findBtnTextRect.anchorMin = Vector2.zero;
        findBtnTextRect.anchorMax = Vector2.one;
        findBtnTextRect.offsetMin = Vector2.zero;
        findBtnTextRect.offsetMax = Vector2.zero;

        var findBtnText = findBtnTextGO.AddComponent<TextMeshProUGUI>();
        findBtnText.text = "Find Creature";
        findBtnText.fontSize = 18;
        findBtnText.fontStyle = FontStyles.Bold;
        findBtnText.color = Color.white;
        findBtnText.alignment = TextAlignmentOptions.Center;

        // Wire up references
#if UNITY_EDITOR
        var so = new UnityEditor.SerializedObject(markerPopup);
        so.FindProperty("popupPanel").objectReferenceValue = popupRoot;
        so.FindProperty("titleText").objectReferenceValue = titleText;
        so.FindProperty("typeText").objectReferenceValue = typeText;
        so.FindProperty("iconImage").objectReferenceValue = iconImage;
        so.FindProperty("shortDescriptionText").objectReferenceValue = shortDescText;
        so.FindProperty("fullDescriptionText").objectReferenceValue = fullDescText;
        so.FindProperty("scrollRect").objectReferenceValue = scrollRectComp;
        so.FindProperty("closeButton").objectReferenceValue = closeBtnButton;
        so.FindProperty("findButton").objectReferenceValue = findBtnButton;
        so.FindProperty("findButtonContainer").objectReferenceValue = findBtnContainer;
        so.ApplyModifiedProperties();

        // Wire background button to close
        UnityEditor.Events.UnityEventTools.AddPersistentListener(
            bgButton.onClick,
            new UnityEngine.Events.UnityAction(markerPopup.Close)
        );

        UnityEditor.EditorUtility.SetDirty(markerPopup);
#endif

        // Start hidden
        popupRoot.SetActive(false);

        Debug.Log("MarkerPopup structure created! Wire it up to MarkerManager.");

#if UNITY_EDITOR
        Debug.Log("Reference path: MarkerPopup is the root GameObject");
#endif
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
