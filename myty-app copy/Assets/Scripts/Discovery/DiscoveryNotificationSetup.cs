using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Helper to create DiscoveryNotification UI structure.
/// Attach to Canvas, run via context menu, then remove.
/// </summary>
public class DiscoveryNotificationSetup : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Color glowColor = new Color(1f, 0.8f, 0.2f, 0.5f);
    [SerializeField] private Color nameColor = new Color(1f, 0.8f, 0.2f);

    [ContextMenu("Create Discovery Notification")]
    public void CreateNotification()
    {
        // Root object
        var rootGO = new GameObject("DiscoveryNotification");
        rootGO.transform.SetParent(transform, false);
        rootGO.layer = LayerMask.NameToLayer("UI");

        var rootRect = rootGO.AddComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0.5f, 0.5f);
        rootRect.anchorMax = new Vector2(0.5f, 0.5f);
        rootRect.sizeDelta = new Vector2(400, 150);
        rootRect.anchoredPosition = new Vector2(0, 100); // Slightly above center

        var canvasGroup = rootGO.AddComponent<CanvasGroup>();
        var notification = rootGO.AddComponent<DiscoveryNotification>();

        // Panel (the visible part)
        var panel = CreateChild("Panel", rootGO.transform);
        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        // Glow effect (behind text)
        var glow = CreateChild("Glow", panel.transform);
        var glowRect = glow.GetComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.offsetMin = new Vector2(-50, -30);
        glowRect.offsetMax = new Vector2(50, 30);

        var glowImage = glow.AddComponent<Image>();
        glowImage.color = new Color(glowColor.r, glowColor.g, glowColor.b, 0f);
        // Would need a soft glow sprite for best effect

        // Text container
        var textContainer = CreateChild("TextContainer", panel.transform);
        var textContainerRect = textContainer.GetComponent<RectTransform>();
        textContainerRect.anchorMin = Vector2.zero;
        textContainerRect.anchorMax = Vector2.one;
        textContainerRect.offsetMin = Vector2.zero;
        textContainerRect.offsetMax = Vector2.zero;

        var vertLayout = textContainer.AddComponent<VerticalLayoutGroup>();
        vertLayout.childAlignment = TextAnchor.MiddleCenter;
        vertLayout.childControlWidth = true;
        vertLayout.childControlHeight = false;
        vertLayout.childForceExpandWidth = true;
        vertLayout.childForceExpandHeight = false;
        vertLayout.spacing = 5;

        // "Discovered" text
        var discoveredGO = CreateChild("DiscoveredText", textContainer.transform);
        var discoveredLayout = discoveredGO.AddComponent<LayoutElement>();
        discoveredLayout.preferredHeight = 40;

        var discoveredText = discoveredGO.AddComponent<TextMeshProUGUI>();
        discoveredText.text = "Discovered";
        discoveredText.fontSize = 28;
        discoveredText.color = Color.white;
        discoveredText.alignment = TextAlignmentOptions.Center;
        discoveredText.fontStyle = FontStyles.Normal;

        // Creature name text
        var nameGO = CreateChild("CreatureNameText", textContainer.transform);
        var nameLayout = nameGO.AddComponent<LayoutElement>();
        nameLayout.preferredHeight = 60;

        var nameText = nameGO.AddComponent<TextMeshProUGUI>();
        nameText.text = "Golem!";
        nameText.fontSize = 48;
        nameText.color = nameColor;
        nameText.alignment = TextAlignmentOptions.Center;
        nameText.fontStyle = FontStyles.Bold;

        // Wire up references
#if UNITY_EDITOR
        var so = new UnityEditor.SerializedObject(notification);
        so.FindProperty("notificationPanel").objectReferenceValue = panel;
        so.FindProperty("discoveredText").objectReferenceValue = discoveredText;
        so.FindProperty("creatureNameText").objectReferenceValue = nameText;
        so.FindProperty("glowEffect").objectReferenceValue = glowImage;
        so.FindProperty("canvasGroup").objectReferenceValue = canvasGroup;
        so.ApplyModifiedProperties();

        UnityEditor.EditorUtility.SetDirty(notification);
#endif

        // Start hidden
        panel.SetActive(false);

        Debug.Log("DiscoveryNotification created! You can test it via context menu on the component.");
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
