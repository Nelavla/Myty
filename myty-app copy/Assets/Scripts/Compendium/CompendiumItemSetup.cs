using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Helper to create CompendiumItem prefab structure.
/// Attach to an empty GameObject, run in Editor, then save as prefab.
/// </summary>
public class CompendiumItemSetup : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Vector2 itemSize = new Vector2(0, 100);
    [SerializeField] private Color bgColor = new Color(0.2f, 0.22f, 0.25f);

    [ContextMenu("Create Compendium Item Structure")]
    public void CreateStructure()
    {
        // Setup root
        var rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
            rectTransform = gameObject.AddComponent<RectTransform>();

        rectTransform.sizeDelta = itemSize;

        // Background
        var bgImage = GetComponent<Image>();
        if (bgImage == null)
            bgImage = gameObject.AddComponent<Image>();
        bgImage.color = bgColor;

        // Button
        var button = GetComponent<Button>();
        if (button == null)
            button = gameObject.AddComponent<Button>();
        button.targetGraphic = bgImage;
        button.transition = Selectable.Transition.ColorTint;

        // Layout element for proper sizing in scroll view
        var rootLayoutElement = GetComponent<LayoutElement>();
        if (rootLayoutElement == null)
            rootLayoutElement = gameObject.AddComponent<LayoutElement>();
        rootLayoutElement.preferredHeight = itemSize.y;
        rootLayoutElement.minHeight = itemSize.y;
        rootLayoutElement.flexibleWidth = 1;

        // Horizontal layout
        var layout = GetComponent<HorizontalLayoutGroup>();
        if (layout == null)
            layout = gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        layout.padding = new RectOffset(15, 15, 10, 10);
        layout.spacing = 15;

        // Icon container
        var iconContainer = CreateChild("IconContainer", transform);
        var iconContainerRect = iconContainer.GetComponent<RectTransform>();
        iconContainerRect.sizeDelta = new Vector2(70, 70);

        var iconBg = iconContainer.AddComponent<Image>();
        iconBg.color = new Color(0.15f, 0.15f, 0.18f);

        // Icon
        var iconGO = CreateChild("Icon", iconContainer.transform);
        var iconRect = iconGO.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.1f, 0.1f);
        iconRect.anchorMax = new Vector2(0.9f, 0.9f);
        iconRect.offsetMin = Vector2.zero;
        iconRect.offsetMax = Vector2.zero;

        var iconImage = iconGO.AddComponent<Image>();
        iconImage.preserveAspect = true;
        iconImage.color = Color.white;

        // Text container
        var textContainer = CreateChild("TextContainer", transform);
        var textContainerRect = textContainer.GetComponent<RectTransform>();
        textContainerRect.sizeDelta = new Vector2(200, 80);

        var textLayout = textContainer.AddComponent<VerticalLayoutGroup>();
        textLayout.childAlignment = TextAnchor.MiddleLeft;
        textLayout.childControlWidth = true;
        textLayout.childControlHeight = false;
        textLayout.childForceExpandWidth = true;
        textLayout.childForceExpandHeight = false;
        textLayout.spacing = 5;

        // Name text
        var nameGO = CreateChild("NameText", textContainer.transform);
        var nameRect = nameGO.GetComponent<RectTransform>();
        nameRect.sizeDelta = new Vector2(200, 30);

        var nameText = nameGO.AddComponent<TextMeshProUGUI>();
        nameText.text = "Creature Name";
        nameText.fontSize = 20;
        nameText.fontStyle = FontStyles.Bold;
        nameText.color = Color.white;

        // Status text
        var statusGO = CreateChild("StatusText", textContainer.transform);
        var statusRect = statusGO.GetComponent<RectTransform>();
        statusRect.sizeDelta = new Vector2(200, 20);

        var statusText = statusGO.AddComponent<TextMeshProUGUI>();
        statusText.text = "Not found";
        statusText.fontSize = 14;
        statusText.color = Color.gray;

        // Rarity indicator (right side)
        var rarityGO = CreateChild("RarityIndicator", transform);
        var rarityRect = rarityGO.GetComponent<RectTransform>();
        rarityRect.sizeDelta = new Vector2(8, 60);

        var rarityImage = rarityGO.AddComponent<Image>();
        rarityImage.color = new Color(0.6f, 0.6f, 0.6f);

        // Layout element to push rarity to right
        var textLayoutElement = textContainer.AddComponent<LayoutElement>();
        textLayoutElement.flexibleWidth = 1;

        // Add CompendiumItem component and wire up
        var item = GetComponent<CompendiumItem>();
        if (item == null)
            item = gameObject.AddComponent<CompendiumItem>();

#if UNITY_EDITOR
        var so = new UnityEditor.SerializedObject(item);
        so.FindProperty("iconImage").objectReferenceValue = iconImage;
        so.FindProperty("backgroundImage").objectReferenceValue = bgImage;
        so.FindProperty("nameText").objectReferenceValue = nameText;
        so.FindProperty("statusText").objectReferenceValue = statusText;
        so.FindProperty("rarityIndicator").objectReferenceValue = rarityImage;
        so.ApplyModifiedProperties();

        UnityEditor.EditorUtility.SetDirty(item);
#endif

        Debug.Log("CompendiumItem structure created! Save as prefab.");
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
