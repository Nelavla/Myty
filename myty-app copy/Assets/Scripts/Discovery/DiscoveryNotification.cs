using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Shows a cool animated notification when a creature is discovered.
/// </summary>
public class DiscoveryNotification : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject notificationPanel;
    [SerializeField] private TMP_Text discoveredText;
    [SerializeField] private TMP_Text creatureNameText;
    [SerializeField] private Image glowEffect;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Animation Settings")]
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float fadeOutDuration = 0.5f;
    [SerializeField] private float scalePopAmount = 1.2f;
    [SerializeField] private float scalePopDuration = 0.2f;

    [Header("Text Settings")]
    [SerializeField] private string prefixText = "Discovered";
    [SerializeField] private Color nameColor = new Color(1f, 0.8f, 0.2f); // Gold

    private Coroutine _currentAnimation;

    private void Awake()
    {
        // Ensure we have a canvas group
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        // Start hidden
        if (notificationPanel != null)
            notificationPanel.SetActive(false);
    }

    /// <summary>
    /// Show the discovery notification
    /// </summary>
    public void Show(string creatureName)
    {
        // Stop any existing animation
        if (_currentAnimation != null)
            StopCoroutine(_currentAnimation);

        _currentAnimation = StartCoroutine(ShowAnimation(creatureName));
    }

    private IEnumerator ShowAnimation(string creatureName)
    {
        // Set text
        if (discoveredText != null)
            discoveredText.text = prefixText;

        if (creatureNameText != null)
        {
            creatureNameText.text = creatureName + "!";
            creatureNameText.color = nameColor;
        }

        // Show panel
        if (notificationPanel != null)
            notificationPanel.SetActive(true);

        // Reset state
        canvasGroup.alpha = 0f;
        transform.localScale = Vector3.one * 0.5f;

        // Fade in + scale up
        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeInDuration;
            float easeOut = 1f - Mathf.Pow(1f - t, 3f); // Cubic ease out

            canvasGroup.alpha = easeOut;
            transform.localScale = Vector3.one * Mathf.Lerp(0.5f, scalePopAmount, easeOut);

            yield return null;
        }

        // Scale pop back to normal
        elapsed = 0f;
        while (elapsed < scalePopDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / scalePopDuration;
            float easeOut = 1f - Mathf.Pow(1f - t, 2f);

            transform.localScale = Vector3.one * Mathf.Lerp(scalePopAmount, 1f, easeOut);

            yield return null;
        }

        canvasGroup.alpha = 1f;
        transform.localScale = Vector3.one;

        // Pulse glow effect
        if (glowEffect != null)
        {
            StartCoroutine(PulseGlow());
        }

        // Wait
        yield return new WaitForSeconds(displayDuration);

        // Fade out
        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeOutDuration;

            canvasGroup.alpha = 1f - t;
            transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.8f, t);

            yield return null;
        }

        // Hide
        if (notificationPanel != null)
            notificationPanel.SetActive(false);

        _currentAnimation = null;
    }

    private IEnumerator PulseGlow()
    {
        if (glowEffect == null) yield break;

        Color startColor = glowEffect.color;
        float pulseTime = 0.5f;

        // Pulse twice
        for (int i = 0; i < 2; i++)
        {
            // Glow up
            float elapsed = 0f;
            while (elapsed < pulseTime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / pulseTime;
                float alpha = Mathf.Sin(t * Mathf.PI) * 0.5f;
                glowEffect.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
                yield return null;
            }
        }

        glowEffect.color = new Color(startColor.r, startColor.g, startColor.b, 0f);
    }

    /// <summary>
    /// Hide the notification immediately
    /// </summary>
    public void Hide()
    {
        if (_currentAnimation != null)
        {
            StopCoroutine(_currentAnimation);
            _currentAnimation = null;
        }

        if (notificationPanel != null)
            notificationPanel.SetActive(false);
    }

#if UNITY_EDITOR
    [ContextMenu("Test Notification")]
    private void TestNotification()
    {
        Show("Golem");
    }
#endif
}
