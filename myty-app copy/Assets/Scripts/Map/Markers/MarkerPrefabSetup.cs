using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Helper to create marker prefab structure.
/// Attach to an empty GameObject, run in Play mode, then save as prefab.
/// </summary>
public class MarkerPrefabSetup : MonoBehaviour
{
    [ContextMenu("Create Marker Structure")]
    public void CreateMarkerStructure()
    {
        // Clear children
        foreach (Transform child in transform)
        {
            if (Application.isPlaying)
                Destroy(child.gameObject);
            else
                DestroyImmediate(child.gameObject);
        }

        // Setup root
        var rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
            rectTransform = gameObject.AddComponent<RectTransform>();

        rectTransform.sizeDelta = new Vector2(40, 40);
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0f); // Bottom center - marker points to exact GPS position

        // Add Button
        var button = GetComponent<Button>();
        if (button == null)
            button = gameObject.AddComponent<Button>();

        // Create Background
        var bgGO = new GameObject("Background");
        bgGO.transform.SetParent(transform, false);
        var bgRect = bgGO.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        var bgImage = bgGO.AddComponent<Image>();
        bgImage.color = new Color(0.8f, 0.2f, 0.3f);
        // Make it circular - you'll need to assign a circle sprite later
        bgImage.type = Image.Type.Simple;

        // Create Icon
        var iconGO = new GameObject("Icon");
        iconGO.transform.SetParent(transform, false);
        var iconRect = iconGO.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.15f, 0.15f);
        iconRect.anchorMax = new Vector2(0.85f, 0.85f);
        iconRect.sizeDelta = Vector2.zero;
        iconRect.offsetMin = Vector2.zero;
        iconRect.offsetMax = Vector2.zero;

        var iconImage = iconGO.AddComponent<Image>();
        iconImage.color = Color.white;
        iconImage.preserveAspect = true;
        iconImage.enabled = false; // Disabled by default until sprite assigned

        // Add MapMarker component
        var mapMarker = GetComponent<MapMarker>();
        if (mapMarker == null)
            mapMarker = gameObject.AddComponent<MapMarker>();

        // Wire up references via reflection (since fields are serialized)
#if UNITY_EDITOR
        var so = new UnityEditor.SerializedObject(mapMarker);
        so.FindProperty("iconImage").objectReferenceValue = iconImage;
        so.FindProperty("backgroundImage").objectReferenceValue = bgImage;
        so.ApplyModifiedProperties();
#endif

        Debug.Log("Marker structure created! Now save this as a prefab.");
    }
}
